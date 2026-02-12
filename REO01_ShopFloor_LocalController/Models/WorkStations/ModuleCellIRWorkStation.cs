using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace REO01_ShopFloor_LocalController.Models
{
    internal class ModuleCellIRWorkStation : CSVWorkStation
    {
        public ModuleCellIRWorkStation(string csvDirectory)
            : base(csvDirectory, "database\\local.db", "ModuleCellIR")
        {
        }

        /// <summary>
        /// 新格式：*ModuleCellVR*yyMMdd*.csv
        /// 例如：REO01_3-ModuleCellVR-260124.csv
        /// </summary>
        public override string GetCSVFileName(DateTime date)
        {
            string pattern = $"*ModuleCellVR*{date:yyMMdd}*.csv";
            string[] files = Directory.GetFiles(this.csvDirectory, pattern);

            if (files.Length > 0)
                return Path.GetFileName(files[0]);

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

            DateTime? fileDate = TryGetDateFromFileName(filePath);

            try
            {
                // UTF8 with BOM
                using (StreamReader sr = new StreamReader(filePath, Encoding.UTF8, true))
                {
                    string headerLine = sr.ReadLine();
                    if (headerLine == null)
                    {
                        Logger.Syslog($"[{this.DatabasePrefix}] {filePath} is empty.");
                        return jsonList;
                    }

                    string[] headers = SplitCsvLine(headerLine);
                    if (headers == null || headers.Length == 0)
                    {
                        Logger.Syslog($"[{this.DatabasePrefix}] {filePath} header is invalid.");
                        return jsonList;
                    }

                    int lineIndex = 1; // 已讀 header

                    string line;
                    while ((line = sr.ReadLine()) != null)
                    {
                        // startLine 相容：以檔案實際行號計算（含 header）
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

                        string[] values = SplitCsvLine(line);

                        // 遇到重複 header 或無效列略過
                        if (IsHeaderRow(values))
                        {
                            lineIndex++;
                            continue;
                        }

                        // 至少要有 Time + Module SN
                        if (values == null || values.Length < 2)
                        {
                            Logger.Syslog($"[{this.DatabasePrefix}] Invalid row (fields<2) at line {lineIndex}");
                            lineIndex++;
                            continue;
                        }

                        TestData testData = new TestData();

                        string rawTime = string.Empty;

                        for (int j = 0; j < headers.Length; j++)
                        {
                            string key = (headers[j] ?? string.Empty).Trim();
                            if (key.Length == 0)
                                continue;

                            string value = (j < values.Length) ? (values[j] ?? string.Empty).Trim() : string.Empty;

                            // Time 不寫入 PayLoad，只拿來組 TestTime
                            if (key.Equals("Time", StringComparison.OrdinalIgnoreCase))
                            {
                                rawTime = value;
                                continue;
                            }

                            testData.SetProperty(key, value);
                        }

                        string testTime = BuildTestTime(fileDate, rawTime);
                        if (!string.IsNullOrWhiteSpace(testTime))
                        {
                            testData.SetProperty("TestTime", testTime);
                        }

                        var jsonPayload = new
                        {
                            WorkStationID = "3",
                            TableSchema = "ModuleCellVR_result",
                            CryptoKey = "null",
                            PayLoad = testData.GetAllProperties(),
                        };

                        string jsonString = JsonConvert.SerializeObject(jsonPayload, Formatting.Indented);
                        jsonList.Add(jsonString);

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

            // Time,Module SN,...
            return f0.Equals("Time", StringComparison.OrdinalIgnoreCase) &&
                   (f1.Equals("Module SN", StringComparison.OrdinalIgnoreCase) ||
                    f1.Equals("ModuleSN", StringComparison.OrdinalIgnoreCase));
        }

        private static DateTime? TryGetDateFromFileName(string filePath)
        {
            string name = Path.GetFileNameWithoutExtension(filePath) ?? string.Empty;

            // 取最後一段 6 碼 (yyMMdd)，例如 260124
            MatchCollection matches = Regex.Matches(name, @"(?<!\d)(\d{6})(?!\d)");
            if (matches.Count > 0)
            {
                string yymmdd = matches[matches.Count - 1].Groups[1].Value;
                DateTime dt;
                if (DateTime.TryParseExact(yymmdd, "yyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                    return dt.Date;
            }

            // 備援：yyyyMMdd
            matches = Regex.Matches(name, @"(?<!\d)(\d{8})(?!\d)");
            if (matches.Count > 0)
            {
                string yyyymmdd = matches[matches.Count - 1].Groups[1].Value;
                DateTime dt;
                if (DateTime.TryParseExact(yyyymmdd, "yyyyMMdd", CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
                    return dt.Date;
            }

            return null;
        }

        private static string BuildTestTime(DateTime? fileDate, string rawTime)
        {
            rawTime = (rawTime ?? string.Empty).Trim();
            if (!fileDate.HasValue || rawTime.Length == 0)
                return string.Empty;

            DateTime t;
            if (DateTime.TryParseExact(rawTime, "HH:mm:ss", CultureInfo.InvariantCulture, DateTimeStyles.None, out t))
            {
                DateTime combined = new DateTime(
                    fileDate.Value.Year, fileDate.Value.Month, fileDate.Value.Day,
                    t.Hour, t.Minute, t.Second);

                return combined.ToString("yyyy-MM-dd HH:mm:ss");
            }

            if (DateTime.TryParse(rawTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out t))
            {
                DateTime combined = new DateTime(
                    fileDate.Value.Year, fileDate.Value.Month, fileDate.Value.Day,
                    t.Hour, t.Minute, t.Second);

                return combined.ToString("yyyy-MM-dd HH:mm:ss");
            }

            return string.Empty;
        }

        private static string TryGetValue(TestData testData, string key)
        {
            if (testData == null || string.IsNullOrEmpty(key))
                return string.Empty;

            var dict = testData.GetAllProperties();
            object v;
            if (dict != null && dict.TryGetValue(key, out v))
                return (v != null) ? v.ToString() : string.Empty;

            return string.Empty;
        }

        /// <summary>
        /// CSV 分割：支援雙引號包覆欄位、欄位內逗號、以及 "" 轉義。
        /// </summary>
        private static string[] SplitCsvLine(string line)
        {
            if (line == null) return new string[0];

            List<string> result = new List<string>();
            StringBuilder sb = new StringBuilder();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    // 引號內 "" 轉義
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
