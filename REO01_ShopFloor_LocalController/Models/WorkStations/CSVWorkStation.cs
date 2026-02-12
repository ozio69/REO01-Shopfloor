using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace REO01_ShopFloor_LocalController.Models
{
    internal abstract class CSVWorkStation : WorkStation
    {
        public readonly string csvDirectory;
        public List<string> jsonList = new List<string>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CSVWorkStation"/> class.
        /// </summary>
        /// <param name="csvDirectory">Input csv file path.</param>
        public CSVWorkStation(string csvDirectory, string databasePath, string databasePrefix)
        {
            this.csvDirectory = csvDirectory;
            this.DatabasePath = databasePath;
            this.DatabasePrefix = databasePrefix;
            this.InitializeDatabase();
        }

        public override bool Acquire()
        {
            this.jsonList.Clear();

            // return false to trigger error code.
            if (!Directory.Exists(this.csvDirectory))
            {
                return false;
            }

            try
            {
                DateTime today = DateTime.UtcNow.Date;
                var lastAcqInfo = this.GetLastAcquiredInfo();
                DateTime lastAcqDate = lastAcqInfo.HasValue ? DateTime.Parse(lastAcqInfo.Value.Date) : today;
                while (lastAcqDate <= today)
                {
                    string csvFilePath = Path.Combine(this.csvDirectory, this.GetCSVFileName(lastAcqDate));
                    if (!File.Exists(csvFilePath))
                    {
                        Logger.Syslog($"[{this.DatabasePrefix}] No file found for {lastAcqDate:yyyy-MM-dd}, skipping...");
                        lastAcqDate = lastAcqDate.AddDays(1);
                        Thread.Sleep(100);
                        continue;
                    }

                    string fileHash = this.ComputeFileHash(csvFilePath);
                    int startLine = 0;

                    if (lastAcqInfo.HasValue && lastAcqInfo.Value.Date == lastAcqDate.ToString("yyyy-MM-dd"))
                    {
                        if (lastAcqInfo.Value.Hash == fileHash)
                        {
                            // file not update, do nothing and sleep 500ms then next loop
                            if (lastAcqDate == today)
                            {
                                Thread.Sleep(500);
                                lastAcqDate = lastAcqDate.AddDays(1);
                                break;
                            }
                            else
                            {
                                lastAcqDate = lastAcqDate.AddDays(1);
                                continue;
                            }
                        }
                        else
                        {
                            startLine = lastAcqInfo.Value.LastLine + 1;
                            Logger.Syslog($"[{this.DatabasePrefix}] File changed for {lastAcqDate:yyyy-MM-dd}, Resuming from line {startLine} for {lastAcqDate:yyyy-MM-dd}...");
                        }
                    }

                    var new_data = this.ParseCSV(csvFilePath, startLine);
                    this.jsonList.AddRange(new_data);

                    if (this.jsonList.Count > 0)
                    {
                        Logger.Syslog($"[{this.DatabasePrefix}] Acquired {new_data.Count} new records for {lastAcqDate:yyyy-MM-dd}.");
                        this.UpdateAcquisitionMeta(lastAcqDate.ToString("yyyy-MM-dd"), fileHash, startLine + new_data.Count - 1);
                    }

                    lastAcqDate = lastAcqDate.AddDays(1);
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Syslog($"[{this.DatabasePrefix}] Error acquiring data: {ex.Message}");
                return false;
            }
        }

        public override bool Storage()
        {
            // Logger.Syslog($"[{this.databasePrefix}] Storing test data into SQLite database...");
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={this.DatabasePath};Version=3;"))
                {
                    conn.Open();

                    // 設定 SQLite 為 WAL 模式，提高並發性
                    using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA journal_mode=WAL;", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA busy_timeout = 5000;", conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    using (SQLiteTransaction transaction = conn.BeginTransaction())
                    {
                        using (SQLiteCommand cmd = conn.CreateCommand())
                        {
                            cmd.CommandText = $"INSERT INTO {this.DatabasePrefix}Data (Timestamp, JsonData) VALUES (@Timestamp, @JsonData);";
                            foreach (var jsonString in this.jsonList)
                            {
                                cmd.Parameters.Clear();
                                cmd.Parameters.AddWithValue("@Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"));
                                cmd.Parameters.AddWithValue("@JsonData", jsonString);
                                cmd.ExecuteNonQuery();
                            }
                        }

                        transaction.Commit();
                    }
                }

                if (this.jsonList.Count > 0)
                {
                    Logger.Syslog($"[{this.DatabasePrefix}] Successfully stored {this.jsonList.Count} records into SQLite.");
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Syslog($"[{this.DatabasePrefix}] Error storing data: {ex.Message}");
                return false;
            }
        }

        public override bool Push()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={this.DatabasePath};Version=3;"))
                {
                    conn.Open();

                    // 取得所有 Uploaded 為 0 的紀錄
                    string selectQuery = $"SELECT Id, JsonData FROM {this.DatabasePrefix}Data WHERE Uploaded = 0;";
                    List<(int Id, string JsonData)> records = new    List<(int, string)>();

                    using (SQLiteCommand selectCmd = new SQLiteCommand(selectQuery, conn))
                    {
                        using (SQLiteDataReader reader = selectCmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32(0);
                                string jsonData = reader.GetString(1);
                                records.Add((id, jsonData));
                            }
                        }
                    }

                    if (records.Count == 0)
                    {
                        Logger.Syslog($"[{this.DatabasePrefix}] No records to push. Waiting...");
                        Thread.Sleep(10000);
                        return true;
                    }

                    // 使用 HttpClient 發送資料到 API
                    string apiUrl = "http://10.10.32.106:8800/api/import"; //REO01
                    // string apiUrl = "http://192.168.20.24:8800/api/import";

                    foreach (var record in records)
                    {
                        try
                        {
                            var response = this.PostJson(apiUrl, record.JsonData);
                            if (response.StatusCode == HttpStatusCode.OK || response.StatusCode == HttpStatusCode.Created)
                            {
                                // API 回應成功後，更新該筆資料的 Uploaded 欄位為 1
                                string updateQuery = $"UPDATE {this.DatabasePrefix}Data SET Uploaded = 1 WHERE Id = @Id;";
                                using (SQLiteCommand updateCmd = new SQLiteCommand(updateQuery, conn))
                                {
                                    updateCmd.Parameters.AddWithValue("@Id", record.Id);
                                    updateCmd.ExecuteNonQuery();
                                }
                                Logger.Syslog($"[{this.DatabasePrefix}] Successfully pushed record with Id {record.Id}.");
                            }
                            else if(response.StatusCode == HttpStatusCode.Conflict)
                            {
                                // API 回應成功後，更新該筆資料的 Uploaded 欄位為 2(意思是遠端資料已經有了 是重複推送)
                                string updateQuery = $"UPDATE {this.DatabasePrefix}Data SET Uploaded = 2 WHERE Id = @Id;";
                                using (SQLiteCommand updateCmd = new SQLiteCommand(updateQuery, conn))
                                {
                                    updateCmd.Parameters.AddWithValue("@Id", record.Id);
                                    updateCmd.ExecuteNonQuery();
                                }
                                Logger.Syslog($"[{this.DatabasePrefix}] Successfully pushed record with Id {record.Id}.");
                            }
                            else if (response.StatusCode == HttpStatusCode.BadRequest)
                            {
                                // API 回應成功後，更新該筆資料的 Uploaded 欄位為 87(意思是格式錯誤)
                                string updateQuery = $"UPDATE {this.DatabasePrefix}Data SET Uploaded = 87 WHERE Id = @Id;";
                                using (SQLiteCommand updateCmd = new SQLiteCommand(updateQuery, conn))
                                {
                                    updateCmd.Parameters.AddWithValue("@Id", record.Id);
                                    updateCmd.ExecuteNonQuery();
                                }
                                Logger.Syslog($"[{this.DatabasePrefix}] Successfully pushed record with Id {record.Id}.");
                            }
                            else if (response.StatusCode == HttpStatusCode.NotAcceptable)
                            {
                                // API 回應成功後，更新該筆資料的 Uploaded 欄位為 88(意思是這是OK/NG Sample 伺服器不存)
                                string updateQuery = $"UPDATE {this.DatabasePrefix}Data SET Uploaded = 88 WHERE Id = @Id;";
                                using (SQLiteCommand updateCmd = new SQLiteCommand(updateQuery, conn))
                                {
                                    updateCmd.Parameters.AddWithValue("@Id", record.Id);
                                    updateCmd.ExecuteNonQuery();
                                }
                                Logger.Syslog($"[{this.DatabasePrefix}] Successfully pushed record with Id {record.Id}.");
                            }
                            else
                            {
                                Logger.Syslog($"[{this.DatabasePrefix}] Failed to push record with Id {record.Id}. API response: {response.StatusCode}.");
                            }
                        }
                        catch (WebException webEx)
                        {
                            // 若網路呼叫失敗，記錄錯誤訊息，保留該筆資料等待下次重試
                            Logger.Syslog($"[{this.DatabasePrefix}] Exception when pushing record with Id {record.Id}: {webEx.Message}");
                        }
                        Thread.Sleep(10);
                    }
                }

                return true;
            }
            catch (Exception ex)
            {
                Logger.Syslog($"[{this.DatabasePrefix}] Error pushing data: {ex.Message}, {ex.StackTrace}");
                return false;
            }
        }

        public override bool Starting()
        {
            return true;
        }

        public override bool Closing()
        {
            return true;
        }

        /// <summary>
        /// 取得指定日期的 CSV 檔案名稱。
        /// </summary>
        /// <param name="date">指定的日期。</param>
        /// <returns>CSV 檔案名稱。</returns>
        public abstract string GetCSVFileName(DateTime date);


        public virtual List<string> ParseCSV(string filePath, int startLine)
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

        private void InitializeDatabase()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={this.DatabasePath};Version=3;"))
                {
                    conn.Open();
                    string createMetaTableQuery = $@"
                    CREATE TABLE IF NOT EXISTS {this.DatabasePrefix}Meta (
                        Date TEXT PRIMARY KEY,
                        FileHash TEXT NOT NULL,
                        LastLine INTEGER NOT NULL
                    );";
                    using (SQLiteCommand cmd = new SQLiteCommand(createMetaTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    string createDataTableQuery = $@"
                    CREATE TABLE IF NOT EXISTS {this.DatabasePrefix}Data (
                        Id INTEGER PRIMARY KEY AUTOINCREMENT,
                        Timestamp TEXT NOT NULL,
                        JsonData TEXT NOT NULL,
                        Uploaded INTEGER NULL DEFAULT 0
                    );";
                    using (SQLiteCommand cmd = new SQLiteCommand(createDataTableQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // 為 Timestamp 欄位添加索引
                    string createIndexQuery = $@"
                    CREATE INDEX IF NOT EXISTS idx_{this.DatabasePrefix}Data_Timestamp
                    ON {this.DatabasePrefix}Data (Timestamp);";
                    using (SQLiteCommand cmd = new SQLiteCommand(createIndexQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }

                    // 為 Uploaded 欄位添加索引
                    string createUploadedIndexQuery = $@"
                    CREATE INDEX IF NOT EXISTS idx_{this.DatabasePrefix}Data_Uploaded
                    ON {this.DatabasePrefix}Data (Uploaded);";
                    using (SQLiteCommand cmd = new SQLiteCommand(createUploadedIndexQuery, conn))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                Logger.Syslog($"[{this.DatabasePrefix}] SQLite database initialized with {this.DatabasePrefix}Meta and {this.DatabasePrefix}Data tables.");
            }
            catch (Exception ex)
            {
                Logger.Syslog($"[{this.DatabasePrefix}] Error initializing database: {ex.Message}");
            }
        }

        public (string Date, string Hash, int LastLine)? GetLastAcquiredInfo()
        {
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={this.DatabasePath};Version=3;"))
            {
                conn.Open();
                string query = $"SELECT Date, FileHash, LastLine FROM {this.DatabasePrefix}Meta ORDER BY Date DESC LIMIT 1;";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return (
                                reader.GetString(0),
                                reader.GetString(1),
                                reader.GetInt32(2)
                            );
                        }
                        else
                        {
                            // 資料表為空，回傳預設值
                            return ("2026-01-20", "0", 0);
                        }
                    }
                }
            }
            return null;
        }

        public void UpdateAcquisitionMeta(string date, string fileHash, int lastLine)
        {
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={this.DatabasePath};Version=3;"))
            {
                conn.Open();

                // 設定 SQLite 為 WAL 模式，提高並發性
                using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA journal_mode=WAL;", conn))
                {
                    cmd.ExecuteNonQuery();
                }

                using (SQLiteCommand cmd = new SQLiteCommand("PRAGMA busy_timeout = 5000;", conn))
                {
                    cmd.ExecuteNonQuery();
                }

                string query = $@"
                    INSERT INTO {this.DatabasePrefix}Meta (Date, FileHash, LastLine)
                    VALUES (@Date, @FileHash, @LastLine)
                    ON CONFLICT(Date) DO UPDATE 
                    SET FileHash = excluded.FileHash, LastLine = excluded.LastLine;
                ";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Date", date);
                    cmd.Parameters.AddWithValue("@FileHash", fileHash);
                    cmd.Parameters.AddWithValue("@LastLine", lastLine);
                    cmd.ExecuteNonQuery();
                }
            }
        }
    }
}
