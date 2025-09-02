using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace FIA01_ShopFloor_LocalController.Models
{
    internal class PCBATestWorkStation : CSVWorkStation
    {
        public PCBATestWorkStation(string csvDirectory)
            : base(csvDirectory, "database\\local.db", "PCBATest")
        {
        }

        /// <summary>
        /// 取得指定日期的 CSV 檔案名稱.
        /// </summary>
        /// <param name="date">指定的日期.</param>
        /// <returns>CSV 檔案名稱.</returns>
        public override string GetCSVFileName(DateTime date)
        {
            return $"{date:yyyyMMdd}_FIA01 1S1P ID100K.csv";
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

            string[] headers = lines[0].Split(',');

            for (int i = startLine; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                TestData testData = new TestData();

                for (int j = 0; j < headers.Length; j++)
                {
                    string value = j < values.Length ? values[j].TrimEnd('\t') : string.Empty;

                    // 處理區間範圍拆分
                    if (headers[j].Contains("Param"))
                    {
                        string[] rangeParts = value.Split('~');
                        if (rangeParts.Length == 2)
                        {
                            testData.SetProperty($"{headers[j]}_Lower", rangeParts[0]);
                            testData.SetProperty($"{headers[j]}_Upper", rangeParts[1]);
                        }
                        else
                        {
                            // 無區間但有值
                            testData.SetProperty($"{headers[j]}_Lower", value);
                            testData.SetProperty($"{headers[j]}_Upper", value);
                        }
                    }
                    else
                    {
                        if (!string.IsNullOrEmpty(headers[j]))
                        {
                            testData.SetProperty(headers[j], value);
                        }
                    }
                }

                var jsonPayload = new
                {
                    WorkStationID = "1",
                    TableSchema = "pcba_result",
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
