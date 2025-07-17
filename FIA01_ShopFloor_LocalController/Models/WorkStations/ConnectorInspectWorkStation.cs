using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using Newtonsoft.Json;

namespace FIA01_ShopFloor_LocalController.Models
{
    internal class ConnectorInspectWorkStation : CSVWorkStation
    {
        public ConnectorInspectWorkStation(string csvDirectory)
        : base(csvDirectory, "database\\local.db", "ConnectorInspect")
        {
        }

        /// <summary>
        /// 取得指定日期的 CSV 檔案名稱.
        /// </summary>
        /// <param name="date">指定的日期.</param>
        /// <returns>CSV 檔案名稱.</returns>
        public override string GetCSVFileName(DateTime date)
        {
            return $"{date:yyyy-MM-dd}.csv";
        }

        /// <summary>
        /// 解析 CSV 檔案並轉換為 JSON 字串列表。
        /// </summary>
        /// <param name="filePath">CSV 檔案路徑。</param>
        /// <param name="startLine">開始解析的行數。</param>
        /// <returns>JSON 字串列表。</returns>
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
                "TestingTime",
                "SN",
                "Result",
                "ImagePath",
                "Details",
            };

            for (int i = startLine; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                TestData testData = new TestData();

                // 略過標題列本身
                if (values[0] == headers[0])
                {
                    continue;
                }

                for (int j = 0; j < headers.Length; j++)
                {
                    string value = j < values.Length ? values[j] : string.Empty;
                    if (!string.IsNullOrEmpty(headers[j]))
                    {
                        testData.SetProperty(headers[j], value);
                    }
                }

                var jsonPayload = new
                {
                    WorkStationID = "12",
                    TableSchema = "connins_result",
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
