using Newtonsoft.Json;
using OfficeOpenXml;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace APITester
{
    public partial class Form1 : Form
    {
        List<string> jsonList = new List<string>();
        public Form1()
        {
            InitializeComponent();
        }

        private void btnParse_Click(object sender, EventArgs e)
        {
            //清空JSON List
            this.jsonList.Clear();
            // CSV 檔案路徑
            string filePath = txtCsvPath.Text;

            // 讀取 CSV 的所有行
            string[] lines = File.ReadAllLines(filePath);

            // 確保檔案非空
            if (lines.Length == 0)
            {
                Console.WriteLine("CSV 檔案為空！");
                return;
            }

            // 取得標題行
            string[] headers = lines[0].Split(',');

            // 處理每一列，從第二行開始（跳過標題）
            for (int i = 1; i < lines.Length; i++)
            {
                string[] values = lines[i].Split(',');
                TestData testData = new TestData();

                for (int j = 0; j < headers.Length; j++)
                {
                    string value = j < values.Length ? values[j].TrimEnd('\t') : string.Empty; // 去除結尾的 \t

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

                // 包裝成 JSON 格式
                var jsonPayload = new
                {
                    WorkStationID = "1",
                    TableSchema = "pcba_result",
                    CryptoKey = "null",
                    PayLoad = testData.GetAllProperties()
                };

                string jsonString = JsonConvert.SerializeObject(jsonPayload, Formatting.Indented);
                this.jsonList.Add(jsonString);
            }

            // 輸出每一筆 JSON
            foreach (var json in this.jsonList)
            {
                Console.WriteLine(json);
            }

            // 將所有 JSON 寫入檔案（每行一筆）
            File.WriteAllLines("output.json", this.jsonList);
        }

        private async void btnSubmit_Click(object sender, EventArgs e)
        {
            // 發送 POST 請求
            foreach (string json in this.jsonList)
            {
                await PostJsonAsync(txtApiUrl.Text, json);
            }
        }

        /// <summary>
        /// 將 JSON 發送到指定的 URL
        /// </summary>
        /// <param name="url">目標 URL</param>
        /// <param name="json">要發送的 JSON 字串</param>
        /// <returns>非同步任務</returns>
        private async Task PostJsonAsync(string url, string json)
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    // 設定內容為 JSON
                    StringContent content = new StringContent(json, Encoding.UTF8, "application/json");

                    // 發送 POST 請求
                    HttpResponseMessage response = await client.PostAsync(url, content);

                    // 確保請求成功
                    if (response.IsSuccessStatusCode)
                    {
                        Console.WriteLine($"成功發送 JSON 到 {url}");
                    }
                    else
                    {
                        Console.WriteLine($"發送失敗！狀態碼: {response.StatusCode}, 訊息: {await response.Content.ReadAsStringAsync()}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"發送過程中出錯：{ex.Message}");
                }
            }
        }

        private async void button1_Click(object sender, EventArgs e)
        {
            string filePath = txtCsvPath.Text; // Excel 檔案路徑
            string apiUrl = txtApiUrl.Text; // API 端點

            var ocvData = ReadExcelData(filePath);
            await UploadToServer(apiUrl, ocvData);
        }

        static List<Dictionary<string, object>> ReadExcelData(string filePath)
        {
            List<Dictionary<string, object>> records = new List<Dictionary<string, object>>();

            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;
            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                ExcelWorksheet worksheet = package.Workbook.Worksheets[0];
                int rowCount = worksheet.Dimension.Rows;

                for (int row = 2; row <= rowCount; row++) // 跳過標題行
                {
                    string batteryCode = worksheet.Cells[row, 1].Text;
                    if (string.IsNullOrWhiteSpace(batteryCode)) continue; // 忽略空行

                    double ocv3, ir3;
                    DateTime ocv3t = DateTime.Now;
                    bool ocv3Valid = double.TryParse(worksheet.Cells[row, 2].Text, out ocv3);
                    bool ir3Valid = double.TryParse(worksheet.Cells[row, 3].Text, out ir3);
                    bool dateValid = false;

                    object dateCellValue = worksheet.Cells[row, 4].Value;
                    if (dateCellValue is double numericDate)
                    {
                        ocv3t = DateTime.FromOADate(numericDate);
                        dateValid = true;
                    }
                    else if (dateCellValue is string dateString)
                    {
                        try
                        {
                            ocv3t = DateTime.Parse(dateString, new CultureInfo("zh-TW"));
                            dateValid = true;
                        }
                        catch
                        {
                            dateValid = false;
                        }
                    }
                    else
                    {
                        dateValid = false;
                    }

                    if (!ocv3Valid || !ir3Valid || !dateValid)
                    {
                        Console.WriteLine($"Skipping row {row}: Invalid data format. Date Value: {dateCellValue}");
                        continue;
                    }

                    var record = new Dictionary<string, object>
                    {
                        { "sn", batteryCode },
                        { "ocv", ocv3 },
                        { "ir", ir3 },
                        { "ocvt", ocv3t.ToString("yyyy-MM-dd HH:mm:ss") }
                    };
                    records.Add(record);
                }
            }

            return records;
        }

        static async Task UploadToServer(string apiUrl, List<Dictionary<string, object>> data)
        {
            using (HttpClient client = new HttpClient())
            {
                foreach (var record in data)
                {
                    var json = JsonConvert.SerializeObject(record);
                    var content = new StringContent(json, Encoding.UTF8, "application/json");
                    Console.WriteLine(json);
                    HttpResponseMessage response = await client.PostAsync(apiUrl, content);

                    if (response.IsSuccessStatusCode)
                    {
                        string responseBody = await response.Content.ReadAsStringAsync();
                        var responseJson = JsonConvert.DeserializeObject<Dictionary<string, object>>(responseBody);

                        if (responseJson != null && responseJson.ContainsKey("result") && responseJson["result"].ToString() == "ok")
                        {
                            Console.WriteLine($"Record {record["sn"]} uploaded successfully.");
                        }
                        else
                        {
                            Console.WriteLine($"Failed to upload record {record["sn"]}: Invalid server response.");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Failed to upload record {record["sn"]}: {response.StatusCode}");
                    }
                }
            }
        }
    }


    public class TestData
    {
        // 動態儲存屬性
        private readonly Dictionary<string, string> _properties = new Dictionary<string, string>();

        // 動態設定屬性
        public void SetProperty(string propertyName, string value)
        {
            if (propertyName == "Barcode")
            {
                propertyName = "SerialNumber";
            }
            if (_properties.ContainsKey(propertyName))
            {
                _properties[propertyName] = value;
            }
            else
            {
                _properties.Add(propertyName, value);
            }
        }

        // 動態取得屬性
        public string GetProperty(string propertyName)
        {
            return _properties.ContainsKey(propertyName) ? _properties[propertyName] : null;
        }

        // 獲取所有屬性
        public Dictionary<string, string> GetAllProperties()
        {
            return _properties;
        }

        // 覆寫 ToString 方法
        public override string ToString()
        {
            var formatted = string.Join(", ", _properties.Select(kvp => $"{kvp.Key}: {kvp.Value}"));
            return $"TestData {{ {formatted} }}";
        }
    }
}
