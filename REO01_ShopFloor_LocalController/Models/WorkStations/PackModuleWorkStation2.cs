using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace REO01_ShopFloor_LocalController.Models
{
    internal class PackModuleWorkStation2 : CSVWorkStation
    {
        public PackModuleWorkStation2(string csvDirectory)
            : base(csvDirectory, "database\\local.db", "PackModule2")
        {
        }

        /// <summary>
        /// 取得指定日期的 CSV 檔名：
        /// 1) 優先：LastWriteTime.Date == date.Date，取同日最新者
        /// 2) 次要：檔名包含 yyyy-MM-dd / yyyyMMdd / yyMMdd（新檔名例如 260124）
        /// </summary>
        public override string GetCSVFileName(DateTime date)
        {
            var allCsv = Directory.Exists(this.csvDirectory)
                ? Directory.GetFiles(this.csvDirectory, "*.csv", SearchOption.TopDirectoryOnly)
                : Array.Empty<string>();

            if (allCsv.Length == 0) return string.Empty;

            DateTime targetDate = date.Date;

            var sameDayFiles = allCsv
                .Select(p => new FileInfo(p))
                .Where(fi => fi.LastWriteTime.Date == targetDate)
                .OrderBy(fi => fi.LastWriteTime)
                .ToList();

            if (sameDayFiles.Count > 0)
                return sameDayFiles.Last().Name;

            string pat1 = date.ToString("yyyy-MM-dd");
            string pat2 = date.ToString("yyyyMMdd");
            string pat3 = date.ToString("yyMMdd");   // 新格式支援：260124

            var nameMatch = allCsv
                .Where(p =>
                {
                    var fn = Path.GetFileName(p);
                    return fn.Contains(pat1) || fn.Contains(pat2) || fn.Contains(pat3);
                })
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
                if (line.StartsWith("WorkOrder=", StringComparison.OrdinalIgnoreCase))
                    return line.Substring("WorkOrder=".Length).Trim();
            }
            return string.Empty;
        }

        /// <summary>
        /// 解析 CSV：以第一列表頭做為 key，逐列寫入 PayLoad。
        /// 需要欄位：Time、Pack（其餘 Module 欄位依表頭自動帶入）
        /// </summary>
        public override List<string> ParseCSV(string filePath, int startLine)
        {
            var jsonList = new List<string>();

            if (!File.Exists(filePath))
            {
                Logger.Syslog($"[{this.DatabasePrefix}] File not found: {filePath}");
                return jsonList;
            }

            string workOrder = GetWorkOrderFromConfig();
            DateTime? fileDate = TryGetDateFromFileName(filePath);

            try
            {
                using (var sr = new StreamReader(filePath, Encoding.UTF8, true))
                {
                    // 讀 header（第一個非空白行）
                    string headerLine = null;
                    int lineIndex = 0;

                    while (!sr.EndOfStream)
                    {
                        headerLine = sr.ReadLine();
                        if (!string.IsNullOrWhiteSpace(headerLine))
                            break;
                        lineIndex++;
                    }

                    if (string.IsNullOrWhiteSpace(headerLine))
                    {
                        Logger.Syslog($"[{this.DatabasePrefix}] {filePath} is empty.");
                        return jsonList;
                    }

                    var rawHeaders = SplitCsvLine(headerLine);
                    if (rawHeaders.Length == 0)
                    {
                        Logger.Syslog($"[{this.DatabasePrefix}] {filePath} header is invalid.");
                        return jsonList;
                    }

                    // Header key 正規化（例：Module ...14 -> Module 14）
                    var headers = rawHeaders.Select(NormalizeHeaderKey).ToArray();

                    // header 行算一行
                    lineIndex++;

                    // 若外部給 startLine，視為「檔案行號」（含 header），因此需跳到 >= startLine
                    int dataStartLine = Math.Max(1, startLine);

                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        if (line == null) break;

                        if (lineIndex < dataStartLine)
                        {
                            lineIndex++;
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(line))
                        {
                            lineIndex++;
                            continue;
                        }

                        var values = SplitCsvLine(line);

                        // 用表頭寫入 payload
                        var payload = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                        for (int i = 0; i < headers.Length; i++)
                        {
                            string key = headers[i];
                            if (string.IsNullOrEmpty(key)) continue;

                            string value = (i < values.Length) ? (values[i] ?? string.Empty).Trim() : string.Empty;
                            payload[key] = value;
                        }

                        // WorkOrder（維持原本第 6 站行為）
                        payload["WorkOrder"] = workOrder ?? string.Empty;

                        string rawTime = payload.ContainsKey("Time") ? payload["Time"] : string.Empty;

                        string testTime = BuildTestTime(fileDate, rawTime);
                        if (!string.IsNullOrEmpty(testTime))
                            payload["TestTime"] = testTime;

                        // 移除 Time，避免重複欄位
                        if (payload.ContainsKey("Time"))
                            payload.Remove("Time");


                        var jsonPayload = new
                        {
                            WorkStationID = "106",
                            TableSchema = "PackModule_result",
                            CryptoKey = "null",
                            PayLoad = payload
                        };

                        jsonList.Add(JsonConvert.SerializeObject(jsonPayload, Formatting.Indented));
                        lineIndex++;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Syslog($"[{this.DatabasePrefix}] ParseCSV failed: {ex.Message}");
                return jsonList;
            }

            return jsonList;
        }

        private static string NormalizeHeaderKey(string raw)
        {
            if (raw == null) return string.Empty;

            string s = raw.Trim();

            // 常見：Module ...14 / Module...14 / Module ... 14 -> Module 14
            s = Regex.Replace(s, @"\s*\.{3,}\s*", " ");

            // 多重空白壓縮
            s = Regex.Replace(s, @"\s+", " ");

            return s;
        }

        private static DateTime? TryGetDateFromFileName(string filePath)
        {
            string name = Path.GetFileNameWithoutExtension(filePath) ?? string.Empty;

            // 取最後一段 6 碼 (yyMMdd)，例如 260124
            MatchCollection matches = Regex.Matches(name, @"(?<!\d)(\d{6})(?!\d)");
            if (matches.Count > 0)
            {
                string yymmdd = matches[matches.Count - 1].Groups[1].Value;
                if (DateTime.TryParseExact(yymmdd, "yyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                    return dt.Date;
            }

            // 備援：yyyyMMdd
            matches = Regex.Matches(name, @"(?<!\d)(\d{8})(?!\d)");
            if (matches.Count > 0)
            {
                string yyyymmdd = matches[matches.Count - 1].Groups[1].Value;
                if (DateTime.TryParseExact(yyyymmdd, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                    return dt.Date;
            }

            return null;
        }

        /// <summary>
        /// 將 rawTime 正規化為 yyyy-MM-dd HH:mm:ss
        /// - 若 rawTime 已含日期：直接 TryParse/ParseExact
        /// - 若 rawTime 只有 HH:mm[:ss]：用 fileDate 組合
        /// </summary>
        private static string BuildTestTime(DateTime? fileDate, string rawTime)
        {
            rawTime = (rawTime ?? string.Empty).Trim();
            if (rawTime.Length == 0) return string.Empty;

            // rawTime 已含日期（包含 / 或 -）
            if (rawTime.IndexOf('/') >= 0 || rawTime.IndexOf('-') >= 0)
            {
                if (TryNormalizeFullTimestamp(rawTime, out string normalized))
                    return normalized;

                return string.Empty;
            }

            // rawTime 只有時間：需要 fileDate
            if (!fileDate.HasValue) return string.Empty;

            // 支援 H:m, HH:mm, H:m:s, HH:mm:ss
            string[] timeFormats = { "H:m", "HH:mm", "H:m:s", "HH:mm:ss" };
            if (DateTime.TryParseExact(rawTime, timeFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime t))
            {
                DateTime combined = new DateTime(fileDate.Value.Year, fileDate.Value.Month, fileDate.Value.Day, t.Hour, t.Minute, t.Second);
                return combined.ToString("yyyy-MM-dd HH:mm:ss");
            }

            // 後備 Parse
            if (DateTime.TryParse(rawTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out t))
            {
                DateTime combined = new DateTime(fileDate.Value.Year, fileDate.Value.Month, fileDate.Value.Day, t.Hour, t.Minute, t.Second);
                return combined.ToString("yyyy-MM-dd HH:mm:ss");
            }

            return string.Empty;
        }

        private static bool TryNormalizeFullTimestamp(string raw, out string normalized)
        {
            normalized = string.Empty;
            if (string.IsNullOrWhiteSpace(raw)) return false;

            raw = raw.Trim();

            string[] formats =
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

            if (DateTime.TryParseExact(raw, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
            {
                normalized = dt.ToString("yyyy-MM-dd HH:mm:ss");
                return true;
            }

            if (DateTime.TryParse(raw, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                normalized = dt.ToString("yyyy-MM-dd HH:mm:ss");
                return true;
            }

            return false;
        }

        /// <summary>
        /// CSV 分割：支援雙引號包覆欄位、欄位內逗號、以及 "" 轉義。
        /// </summary>
        private static string[] SplitCsvLine(string line)
        {
            if (line == null) return Array.Empty<string>();

            List<string> result = new List<string>();
            StringBuilder sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                    continue;
                }

                if (c == ',' && !inQuotes)
                {
                    result.Add(sb.ToString().Trim());
                    sb.Clear();
                    continue;
                }

                sb.Append(c);
            }

            result.Add(sb.ToString().Trim());
            return result.ToArray();
        }
    }
}
