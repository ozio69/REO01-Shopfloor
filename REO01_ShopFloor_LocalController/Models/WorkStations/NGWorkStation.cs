// NGWorkStation.cs (更新版本，支援 NgID 欄位)
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json;

namespace REO01_ShopFloor_LocalController.Models
{
    internal class NGWorkStation : CSVWorkStation
    {
        public NGWorkStation(string csvDirectory)
            : base(csvDirectory, "database\\local.db", "ng_log") { }

        public override string GetCSVFileName(DateTime date)
        {
            // 根據日期產生搜尋模式，注意月份與日期有補零，符合 ML2412050012025-04-03.txt 格式
            string pattern = $"*{date.Year}-{date.Month:D2}-{date.Day:D2}.csv";
            // 從指定目錄搜尋符合模式的檔案
            string[] files = Directory.GetFiles(this.csvDirectory, pattern);
            if (files.Length > 0)
            {
                // 假設每天只有一個檔案，取第一個並僅回傳檔名（不含完整路徑）
                return Path.GetFileName(files[0]);
            }
            else
            {
                // 若找不到檔案，可視需求回傳空字串或拋出例外
                return string.Empty;
            }
        }

        private string GetWorkOrderFromConfig()
        {
            string configPath = "config.ini";
            if (!File.Exists(configPath))
                return string.Empty;

            foreach (var line in File.ReadAllLines(configPath))
            {
                if (line.StartsWith("WorkOrder="))
                    return line.Substring("WorkOrder=".Length).Trim();
            }
            return string.Empty;
        }

        public override List<string> ParseCSV(string filePath, int startLine)
        {
            var jsonList = new List<string>();
            if (!File.Exists(filePath)) return jsonList;

            var lines = File.ReadAllLines(filePath);
            if (lines.Length <= startLine) return jsonList;

            // 解析標題
            var header = lines[0].Split(',');
            var index = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int i = 0; i < header.Length; i++)
                index[header[i].Trim()] = i;

            for (int i = (header[0].Equals("Timestamp", StringComparison.OrdinalIgnoreCase) ? 1 : 0);
                 i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                var cols = lines[i].Split(',');
                string Get(string name)
                {
                    return index.TryGetValue(name, out int pos) && pos < cols.Length ? cols[pos].Trim() : string.Empty;
                }

                var testData = new TestData();
                testData.SetProperty("NgId", Get("NgId"));
                testData.SetProperty("Timestamp", Get("Timestamp"));
                testData.SetProperty("StationId", Get("StationId"));
                testData.SetProperty("StationName", Get("StationName"));
                testData.SetProperty("PackSn", Get("PackSn"));
                testData.SetProperty("ModuleSn", Get("ModuleSn"));
                testData.SetProperty("PcbaSn", Get("PcbaSn"));
                testData.SetProperty("PcbaSns", Get("PcbaSns"));
                testData.SetProperty("CellSn", Get("CellSn"));
                testData.SetProperty("Memo", Get("Memo"));

                var wo = GetWorkOrderFromConfig();
                if (!string.IsNullOrEmpty(wo))
                    testData.SetProperty("WorkOrder", wo);

                var jsonPayload = new
                {
                    WorkStationID = "7",
                    TableSchema = "ng_log",
                    CryptoKey = "null",
                    PayLoad = testData.GetAllProperties()
                };

                jsonList.Add(JsonConvert.SerializeObject(jsonPayload, Formatting.Indented));
            }

            return jsonList;
        }
    }
}
