using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace REO01_ShopFloor_LocalController.Models
{
    internal class CellTestWorkStation : CSVWorkStation
    {
        public CellTestWorkStation(string csvDirectory)
            : base(csvDirectory, "database\\local.db", "CellTest")
        {
        }

        /// <summary>
        /// 新格式：*yyMMdd.csv  (例如 REO01_1-Cell-260121.csv)
        /// </summary>
        public override string GetCSVFileName(DateTime date)
        {
            string csvPattern = $"*{date:yyMMdd}.csv";
            string[] csvFiles = Directory.GetFiles(this.csvDirectory, csvPattern);

            if (csvFiles.Length > 0)
                return Path.GetFileName(csvFiles[0]);

            return string.Empty;
        }

        /// <summary>
        /// 從 config.ini 取得工單號碼 (WorkOrder=xxxx).
        /// </summary>
        private string GetWorkOrderFromConfig()
        {
            const string configPath = "config.ini";
            if (!File.Exists(configPath))
                return string.Empty;

            foreach (var line in File.ReadAllLines(configPath))
            {
                if (line.StartsWith("WorkOrder=", StringComparison.OrdinalIgnoreCase))
                    return line.Substring("WorkOrder=".Length).Trim();
            }
            return string.Empty;
        }

        public override List<string> ParseCSV(string filePath, int startLine)
        {
            List<string> jsonList = new List<string>();

            if (!File.Exists(filePath))
            {
                Logger.Syslog($"[{this.DatabasePrefix}] File not found: {filePath}");
                return jsonList;
            }

            // 只讀一次，避免每行重複 IO
            string workOrder = GetWorkOrderFromConfig();

            // 檔名推日期（例：260121 -> 2026-01-21）
            DateTime? fileDate = TryGetDateFromFileName(filePath);

            try
            {
                using (var sr = new StreamReader(filePath, Encoding.UTF8, true))
                {
                    int lineIndex = 0;
                    string line;

                    while ((line = sr.ReadLine()) != null)
                    {
                        // startLine 相容：跳過前 N 行
                        if (lineIndex < startLine)
                        {
                            lineIndex++;
                            continue;
                        }

                        if (string.IsNullOrWhiteSpace(line))
                        {
                            lineIndex++;
                            continue;
                        }

                        // CSV 解析（支援引號）
                        string[] fields = SplitCsvLine(line);

                        // 標題列略過：Time,S/N,Voltage,IR(mohm)
                        if (IsHeaderRow(fields))
                        {
                            lineIndex++;
                            continue;
                        }

                        // 新格式必須至少 4 欄：Time, S/N, Voltage, IR(mohm)
                        if (fields.Length < 4)
                        {
                            Logger.Syslog($"[{this.DatabasePrefix}] Invalid row (fields<4) at line {lineIndex}");
                            lineIndex++;
                            continue;
                        }

                        string json = BuildJsonFromNewFormat(fields, fileDate, workOrder);
                        if (!string.IsNullOrEmpty(json))
                            jsonList.Add(json);

                        lineIndex++;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Syslog($"[{this.DatabasePrefix}] ParseCSV failed: {ex.Message}");
                return jsonList;
            }

            if (jsonList.Count == 0)
            {
                Logger.Syslog($"[{this.DatabasePrefix}] No valid data rows parsed: {filePath}");
            }

            return jsonList;
        }

        private static bool IsHeaderRow(string[] fields)
        {
            if (fields == null || fields.Length < 2) return false;

            string f0 = (fields[0] ?? string.Empty).Trim();
            string f1 = (fields[1] ?? string.Empty).Trim();

            return f0.Equals("Time", StringComparison.OrdinalIgnoreCase) &&
                   (f1.Equals("S/N", StringComparison.OrdinalIgnoreCase) ||
                    f1.Equals("SN", StringComparison.OrdinalIgnoreCase) ||
                    f1.Equals("S\\N", StringComparison.OrdinalIgnoreCase)); // 兼容某些奇怪轉義
        }

        private string BuildJsonFromNewFormat(string[] fields, DateTime? fileDate, string workOrder)
        {
            // 欄位：0=Time, 1=S/N, 2=Voltage, 3=IR(mohm)
            string time = SafeGet(fields, 0);
            string sn = SafeGet(fields, 1);
            string voltageRaw = SafeGet(fields, 2);
            string irMohmRaw = SafeGet(fields, 3);

            if (string.IsNullOrWhiteSpace(sn))
                return null;

            // 組 TestTime：檔名日期 + Time => yyyy-MM-dd HH:mm:ss
            string testTime = BuildTestTime(fileDate, time);
                        
            string voltage = NormalizeNumberString(voltageRaw);

            string irMohm = NormalizeNumberString(irMohmRaw);
            
            var payload = new Dictionary<string, string>
            {                
                { "SN", sn },
                { "Voltage", voltage },
                { "IR_mohm", irMohm },
                { "TestTime", testTime },
                { "WorkOrder", workOrder ?? string.Empty },
            };

            var jsonPayload = new
            {
                WorkStationID = "1",
                TableSchema = "Cell_result",
                CryptoKey = "null",
                PayLoad = payload,
            };

            return JsonConvert.SerializeObject(jsonPayload, Formatting.Indented);
        }

        private static string SafeGet(string[] fields, int idx)
        {
            if (fields == null) return string.Empty;
            if (idx < 0 || idx >= fields.Length) return string.Empty;
            return (fields[idx] ?? string.Empty).Trim();
        }

        private static DateTime? TryGetDateFromFileName(string filePath)
        {
            string name = Path.GetFileNameWithoutExtension(filePath) ?? string.Empty;

            // 找出連續 6 碼日期（yyMMdd），例如 260121；取最後一段避免誤判
            MatchCollection matches = Regex.Matches(name, @"(?<!\d)(\d{6})(?!\d)");
            if (matches.Count > 0)
            {
                string yymmdd = matches[matches.Count - 1].Groups[1].Value;
                if (DateTime.TryParseExact(yymmdd, "yyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                    return dt.Date;
            }

            // 若有 yyyyMMdd 也嘗試
            matches = Regex.Matches(name, @"(?<!\d)(\d{8})(?!\d)");
            if (matches.Count > 0)
            {
                string yyyymmdd = matches[matches.Count - 1].Groups[1].Value;
                if (DateTime.TryParseExact(yyyymmdd, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime dt))
                    return dt.Date;
            }

            return null;
        }

        private static string BuildTestTime(DateTime? fileDate, string rawTime)
        {
            rawTime = (rawTime ?? string.Empty).Trim();

            if (fileDate.HasValue && !string.IsNullOrWhiteSpace(rawTime))
            {
                if (DateTime.TryParseExact(rawTime, "HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime t))
                {
                    DateTime combined = new DateTime(
                        fileDate.Value.Year, fileDate.Value.Month, fileDate.Value.Day,
                        t.Hour, t.Minute, t.Second);

                    return combined.ToString("yyyy-MM-dd HH:mm:ss");
                }

                if (DateTime.TryParse(rawTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime t2))
                {
                    DateTime combined = new DateTime(
                        fileDate.Value.Year, fileDate.Value.Month, fileDate.Value.Day,
                        t2.Hour, t2.Minute, t2.Second);

                    return combined.ToString("yyyy-MM-dd HH:mm:ss");
                }
            }

            return rawTime;
        }

        private static string NormalizeNumberString(string raw)
        {
            raw = (raw ?? string.Empty).Trim();
            if (raw.Length == 0) return string.Empty;

            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out double v))
                return v.ToString("0.###", CultureInfo.InvariantCulture);

            if (double.TryParse(raw, NumberStyles.Float, CultureInfo.CurrentCulture, out v))
                return v.ToString("0.###", CultureInfo.InvariantCulture);

            return raw;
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
                    // 若在引號內，且下一個也是引號 => 代表轉義 ""
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        sb.Append('"');
                        i++; // skip next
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
