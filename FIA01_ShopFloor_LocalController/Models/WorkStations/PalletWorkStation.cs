using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace FIA01_ShopFloor_LocalController.Models
{
    internal class PalletWorkStation : CSVWorkStation
    {
        public PalletWorkStation(string csvDirectory)
            : base(csvDirectory, "database\\local.db", "BoxToPallet")
        {
        }

        /// <summary>
        /// 取得指定日期的 CSV 檔名：
        /// - 優先在資料夾中找出「最後修改時間」屬於該日期(Date)的 .csv 檔
        /// - 若同日有多個，取最後修改時間最新者
        /// - 仍相容檔名內含 yyyy-MM-dd 或 yyyyMMdd 的情況（僅作輔助，不做硬性限制）
        /// </summary>
        public override string GetCSVFileName(DateTime date)
        {
            var allCsv = Directory.Exists(this.csvDirectory)
                ? Directory.GetFiles(this.csvDirectory, "*.csv", SearchOption.TopDirectoryOnly)
                : Array.Empty<string>();

            if (allCsv.Length == 0) return string.Empty;

            DateTime targetDate = date.Date;

            // 先以 LastWriteTime 落在 targetDate 的檔案為主
            var sameDayFiles = allCsv
                .Select(p => new FileInfo(p))
                .Where(fi => fi.LastWriteTime.Date == targetDate)
                .OrderBy(fi => fi.LastWriteTime)
                .ToList();

            if (sameDayFiles.Count > 0)
                return sameDayFiles.Last().Name;

            // 若沒有，以檔名包含 yyyy-MM-dd 或 yyyyMMdd 嘗試比對
            string pat1 = date.ToString("yyyy-MM-dd");
            string pat2 = date.ToString("yyyyMMdd");
            var nameMatch = allCsv
                .Where(p => Path.GetFileName(p).Contains(pat1) || Path.GetFileName(p).Contains(pat2))
                .OrderBy(p => new FileInfo(p).LastWriteTime)
                .ToList();

            return nameMatch.Count > 0 ? Path.GetFileName(nameMatch.Last()) : string.Empty;
        }

        /// <summary>
        /// 從 config.ini 取得 WorkOrder
        /// </summary>
        private string GetWorkOrderFromConfig()
        {
            string configPath = "config.ini";
            if (!File.Exists(configPath)) return string.Empty;

            foreach (var line in File.ReadAllLines(configPath))
            {
                if (line.StartsWith("WorkOrder="))
                    return line.Substring("WorkOrder=".Length).Trim();
            }
            return string.Empty;
        }

        /// <summary>
        /// 正規化時間字串為 yyyy-MM-dd HH:mm:ss
        /// </summary>
        private bool NormalizeTimestamp(string raw, out string normalized)
        {
            normalized = string.Empty;
            if (string.IsNullOrWhiteSpace(raw)) return false;

            raw = raw.Trim();

            // 常見格式：2025/10/20 11:22 或 2025/10/20 11:22:33
            string[] formats = new[]
            {
                "yyyy/M/d H:m",
                "yyyy/M/d HH:mm",
                "yyyy/MM/dd H:m",
                "yyyy/MM/dd HH:mm",
                "yyyy/M/d H:m:s",
                "yyyy/M/d HH:mm:ss",
                "yyyy/MM/dd H:m:s",
                "yyyy/MM/dd HH:mm:ss",
                "yyyy-MM-dd H:m",
                "yyyy-MM-dd HH:mm",
                "yyyy-MM-dd H:m:s",
                "yyyy-MM-dd HH:mm:ss"
            };

            if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out var dt))
            {
                normalized = dt.ToString("yyyy-MM-dd HH:mm:ss");
                return true;
            }

            // 後備方案：一般 Parse
            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                normalized = dt.ToString("yyyy-MM-dd HH:mm:ss");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 解析 Pallet CSV：需要欄位 PalletSN, Timestamp, LabelSN（不分大小寫）
        /// 自動偵測表頭並依表頭比對欄位順序。
        /// </summary>
        public override List<string> ParseCSV(string filePath, int startLine)
        {
            var jsonList = new List<string>();

            if (!File.Exists(filePath))
            {
                Logger.Syslog($"[Pallet] File not found: {filePath}");
                return jsonList;
            }

            var lines = File.ReadAllLines(filePath);
            if (lines.Length == 0)
            {
                Logger.Syslog($"[Pallet] {filePath} is empty.");
                return jsonList;
            }

            // 偵測是否有表頭
            int actualStart = 0;
            var firstCols = lines[0].Split(',');
            bool hasHeader = firstCols.Any()
                             && firstCols.Any(c =>
                                    c.Trim().Equals("PalletSN", StringComparison.OrdinalIgnoreCase) ||
                                    c.Trim().Equals("Timestamp", StringComparison.OrdinalIgnoreCase) ||
                                    c.Trim().Equals("LabelSN", StringComparison.OrdinalIgnoreCase));

            if (hasHeader) actualStart = 1;
            // 若外部仍給 startLine，取較大者（避免重覆解析表頭）
            actualStart = Math.Max(actualStart, startLine);

            // 建立欄位索引（以表頭為準；若無表頭，預設前三欄依序為 PalletSN, Timestamp, LabelSN）
            int idxPallet = 0, idxTs = 1, idxLabel = 2;
            if (hasHeader)
            {
                var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                for (int i = 0; i < firstCols.Length; i++)
                {
                    string name = firstCols[i].Trim();
                    if (!map.ContainsKey(name)) map[name] = i;
                }

                if (!map.TryGetValue("PalletSN", out idxPallet)) idxPallet = 0;
                if (!map.TryGetValue("Timestamp", out idxTs)) idxTs = 1;
                if (!map.TryGetValue("LabelSN", out idxLabel)) idxLabel = 2;
            }

            string workOrder = GetWorkOrderFromConfig();

            for (int i = actualStart; i < lines.Length; i++)
            {
                var raw = lines[i];
                if (string.IsNullOrWhiteSpace(raw)) continue;

                var cols = raw.Split(',');
                // 基本欄位檢查
                if (cols.Length <= Math.Max(idxLabel, Math.Max(idxPallet, idxTs)))
                {
                    Logger.Syslog($"[Pallet] skip line {i + 1}: column count not enough -> \"{raw}\"");
                    continue;
                }

                string pallet = cols[idxPallet].Trim();
                string tsRaw = cols[idxTs].Trim();
                string label = cols[idxLabel].Trim();

                if (string.IsNullOrWhiteSpace(pallet) || string.IsNullOrWhiteSpace(label))
                {
                    Logger.Syslog($"[Pallet] skip line {i + 1}: PalletSN/LabelSN empty -> \"{raw}\"");
                    continue;
                }

                if (!NormalizeTimestamp(tsRaw, out string ts))
                {
                    Logger.Syslog($"[Pallet] skip line {i + 1}: invalid Timestamp \"{tsRaw}\"");
                    continue;
                }

                // 組裝 payload
                var payload = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
                {
                    ["PalletSN"] = pallet,
                    ["LabelSN"] = label,
                    ["Timestamp"] = ts,
                    ["WorkOrder"] = workOrder
                };

                var jsonPayload = new
                {
                    WorkStationID = "14",
                    TableSchema = "boxtopallet_result",
                    CryptoKey = "null",
                    PayLoad = payload
                };

                string jsonString = JsonConvert.SerializeObject(jsonPayload, Formatting.Indented);
                jsonList.Add(jsonString);
            }

            return jsonList;
        }
    }
}
