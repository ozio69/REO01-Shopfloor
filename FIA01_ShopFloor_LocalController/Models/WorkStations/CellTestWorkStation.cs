using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using Newtonsoft.Json;

namespace FIA01_ShopFloor_LocalController.Models
{
    internal class CellTestWorkStation : CSVWorkStation
    {
        public CellTestWorkStation(string csvDirectory)
            : base(csvDirectory, "database\\local.db", "CellTest")
        {
        }

        /// <summary>
        /// 取得指定日期的 CSV 檔案名稱.
        /// </summary>
        /// <param name="date">指定的日期.</param>
        /// <returns>CSV 檔案名稱.</returns>
        public override string GetCSVFileName(DateTime date)
        {
            // 根據日期產生搜尋模式，注意月份與日期有補零，符合 ML2412050012025-04-03.txt 格式
            string pattern = $"*{date.Year}-{date.Month:D2}-{date.Day:D2}.txt";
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

        // 暫時用不到了
        public string StandardizeDate(string rawDate)
        {
            if (string.IsNullOrWhiteSpace(rawDate))
                return rawDate;

            rawDate = rawDate.Trim();

            // 利用正則表達式，從字串尾部抓取格式為「數字:數字:數字」的時間部分
            // (?<date>.+?) 使用非貪婪方式抓取日期部分，(?<time>\d{1,2}:\d{1,2}:\d{1,2}) 抓取時間部分
            Regex regex = new Regex(@"^(?<date>.+?)(?<time>\d{1,2}:\d{1,2}:\d{1,2})$");
            var match = regex.Match(rawDate);
            string datePart, timePart;
            if (match.Success)
            {
                datePart = match.Groups["date"].Value.Trim();
                timePart = match.Groups["time"].Value.Trim();
            }
            else
            {
                // 如果正則沒有命中，直接回傳原始字串（或依需求處理）
                return rawDate;
            }

            // 例如輸入 "2025/3/416:56:52"，
            // 正則會將 datePart 捕捉為 "2025/3/4" 而 timePart 為 "16:56:52"

            string combined = $"{datePart} {timePart}";

            // 定義可能的解析格式，注意日期部分可能只有一位數或兩位數
            string[] formats = new string[]
            {
                "yyyy/M/d H:m:s",
                "yyyy/MM/dd H:m:s",
                "yyyy/M/d H:mm:ss",
                "yyyy/MM/dd H:mm:ss",
                "yyyy/M/d HH:mm:ss",
                "yyyy/MM/dd HH:mm:ss",
                "yyyy/M/dd H:m:s",
                "yyyy/M/dd H:mm:ss",
                "yyyy/MM/d H:m:s",
                "yyyy/MM/d H:mm:ss",
            };

            DateTime dt;
            if (DateTime.TryParseExact(combined, formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out dt))
            {
                // 輸出格式：如 "2025-03-04 16:56:52"
                return dt.ToString("yyyy-MM-dd HH:mm:ss");
            }
            else
            {
                // 解析失敗時嘗試用一般 Parse
                try
                {
                    dt = DateTime.Parse(combined, CultureInfo.InvariantCulture);
                    return dt.ToString("yyyy-MM-dd HH:mm:ss");
                }
                catch
                {
                    return rawDate;
                }
            }
        }

        /// <summary>
        /// 從config.ini檔案中取得工單號碼.
        /// </summary>
        /// <returns>工單號</returns>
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
            List<string> jsonList = new List<string>();
            string[] lines = File.ReadAllLines(filePath);
            if (lines.Length == 0)
            {
                Logger.Syslog($"[{this.DatabasePrefix}] {filePath} is empty.");
                return jsonList;
            }

            string[] headers =
            {
                "DayNo",
                "SerialNumber",
                "CellVolt_Param_Upper",
                "CellVolt_Param_Lower",
                "CellVolt_Value",
                "CellVolt_Result",
                "CellIR_Param_Upper",
                "CellIR_Param_Lower",
                "CellIR_Value",
                "CellIR_Result",
                "OCV",
                "FactorK_Param_Upper",
                "FactorK_Value",
                "FactorK_Result",
                "Result",
                "TestTime",
            };

            // 因為Cell測試機沒有標題列，所以直接從第0行開始解析
            for (int i = startLine; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                TestData testData = new TestData();

                for (int j = 0; j < headers.Length; j++)
                {
                    string value = j < values.Length ? values[j].TrimEnd('\t') : string.Empty;

                    // 根據 header 進行單位轉換或日期格式標準化
                    switch (headers[j])
                    {
                        case "CellVolt_Param_Upper":
                        case "CellVolt_Param_Lower":
                        case "CellVolt_Value":
                        case "FactorK_Param_Upper":
                        case "FactorK_Value":
                            if (double.TryParse(value, out double voltValue))
                            {
                                value = (voltValue * 1000).ToString("F1"); // 轉換為 mV並留小數點後一位
                            }

                            break;
                    }

                    if (!string.IsNullOrEmpty(headers[j]))
                    {
                        testData.SetProperty(headers[j], value);
                    }
                }

                // 加入 WorkOrder
                testData.SetProperty("WorkOrder", this.GetWorkOrderFromConfig());

                var jsonPayload = new
                {
                    WorkStationID = "2",
                    TableSchema = "cell_result",
                    CryptoKey = "null",
                    PayLoad = testData.GetAllProperties(),
                };

                string jsonString = JsonConvert.SerializeObject(jsonPayload, Formatting.Indented);
                jsonList.Add(jsonString);
            }

            return jsonList;
        }
    }
}
