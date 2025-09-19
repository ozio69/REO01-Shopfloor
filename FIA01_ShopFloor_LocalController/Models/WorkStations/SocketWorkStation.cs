using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Net.Http;
using System.Text.Json;

namespace FIA01_ShopFloor_LocalController.Models
{
    internal abstract class SocketWorkStation : WorkStation
    {
        private Socket serverSocket;
        private Thread listenThread;
        private readonly List<string> jsonList = new List<string>();
        private int bindPort;

        /// <summary>
        /// Initializes a new instance of the <see cref="SocketWorkStation"/> class.
        /// </summary>
        /// <param name="bindPort">Input port number.</param>
        public SocketWorkStation(int bindPort, string databasePath, string databasePrefix)
        {
            this.bindPort = bindPort;
            this.DatabasePath = databasePath;
            this.DatabasePrefix = databasePrefix;
            this.InitializeDatabase();
        }
        public override bool Starting()
        {
            this.StartSocketServer();
            return true;
        }

        public override bool Acquire()
        {
            return true;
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
                            lock (this.jsonList)
                            {
                                foreach (var jsonString in this.jsonList)
                                {
                                    cmd.Parameters.Clear();
                                    cmd.Parameters.AddWithValue("@Timestamp", DateTime.UtcNow.ToString("yyyy-MM-dd HH:mm:ss"));
                                    cmd.Parameters.AddWithValue("@JsonData", jsonString);
                                    cmd.ExecuteNonQuery();
                                }

                                this.jsonList.Clear(); // 清空已存儲的 JSON
                            }
                        }

                        transaction.Commit();
                    }
                }

                if (this.jsonList.Count > 0)
                {
                    Logger.Syslog($"[{this.DatabasePrefix}] Successfully stored records into SQLite.");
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
                    List<(int Id, string JsonData)> records = new List<(int, string)>();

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
                    string apiUrl = "http://192.168.28.37:8800/api/import";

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
                            else if (response.StatusCode == HttpStatusCode.Conflict)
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

        /// <summary>
        /// 確保Socket伺服器在關閉前被正確關閉
        /// </summary>
        public override bool Closing()
        {
            this.serverSocket?.Close();
            this.listenThread?.Abort();
            return true;
        }

        // 啟動 Socket 伺服器
        private void StartSocketServer()
        {
            this.listenThread = new Thread(() =>
            {
                try
                {
                    // 設定伺服器端點（IP 和 Port）
                    IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, this.bindPort);
                    this.serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                    // 綁定和開始監聽
                    this.serverSocket.Bind(endPoint);
                    this.serverSocket.Listen(10); // 同時監聽最多 10 個連線

                    Logger.Syslog($"[{this.DatabasePrefix}] 伺服器已啟動，等待連線... PORT: {endPoint}");

                    while (true)
                    {
                        // 接收客戶端連線
                        Socket clientSocket = this.serverSocket.Accept();
                        Thread clientThread = new Thread(() => this.HandleClient(clientSocket));
                        clientThread.Start();
                    }
                }
                catch (Exception ex)
                {
                    Logger.Syslog($"[{this.DatabasePrefix}] 錯誤: {ex.Message}");
                }
            });
            this.listenThread.IsBackground = true;
            this.listenThread.Start();
        }

        public abstract string FormatUploadJson(string receivedText);

        private string VerificatePcbaTestResult(string pcba_sn)
        {
            bool result = false;
            string url = $"http://192.168.28.37:8800/api/PCBAs/sn?pcbasn={pcba_sn}";

            using (HttpClient client = new HttpClient())
            {
                client.Timeout = TimeSpan.FromSeconds(3);

                try
                {
                    HttpResponseMessage response = client.GetAsync(url).Result; // 同步呼叫
                    response.EnsureSuccessStatusCode();

                    string responseBody = response.Content.ReadAsStringAsync().Result; // 同步取回
                                                                                       // 解析 JSON
                    using (JsonDocument doc = JsonDocument.Parse(responseBody))
                    {
                        result = doc.RootElement.GetProperty("result").GetBoolean();
                    }
                }
                catch (AggregateException ae)
                {
                    return "APIERROR";
                }
            }
            return result ? "PCBA" : "UNTESTED";
        }

        // 處理客戶端連線
        private void HandleClient(Socket clientSocket)
        {
            try
            {
                byte[] buffer = new byte[1024];
                int receivedLength = clientSocket.Receive(buffer);
                string receivedText = Encoding.UTF8.GetString(buffer, 0, receivedLength);
                Logger.Syslog($"[{this.DatabasePrefix}] 接收到的請求: {receivedText}");

                // 解析客戶端請求
                var request = JsonConvert.DeserializeObject<Dictionary<string, string>>(receivedText);
                if (request != null)
                {
                    if (request.ContainsKey("QuerySN"))
                    {
                        string sn = request["QuerySN"];
                        string result = this.DetermineSNType(sn);
                        var response = new { QuerySN = sn, Result = result };
                        string jsonResponse = JsonConvert.SerializeObject(response);
                        Logger.Syslog($"[{this.DatabasePrefix}] 回覆查詢: {jsonResponse}");
                        byte[] responseData = Encoding.UTF8.GetBytes(jsonResponse);
                        clientSocket.Send(responseData);
                    }
                    else
                    {
                        var response = new { Result = "OK" };
                        string jsonResponse = JsonConvert.SerializeObject(response);
                        Logger.Syslog($"[{this.DatabasePrefix}] 回覆機台: {jsonResponse}");
                        lock (this.jsonList)
                        {
                            this.jsonList.Add(FormatUploadJson(receivedText));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Syslog($"[{this.DatabasePrefix}] 處理客戶端請求時發生錯誤: {ex.Message}");
                var response = new { Result = "INVALID" };
                string jsonResponse = JsonConvert.SerializeObject(response);
                Logger.Syslog($"[{this.DatabasePrefix}] 回覆機台: {jsonResponse}");
            }
            finally
            {
                clientSocket.Close();
            }
        }

        private string DetermineSNType(string sn)
        {
            if (sn.StartsWith("BC"))
            {
                return "CELL";
            }
            if (sn.StartsWith("2"))
            {
                return this.VerificatePcbaTestResult(sn);
            }
            return "INVALID";
        }

        private void InitializeDatabase()
        {
            try
            {
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={this.DatabasePath};Version=3;"))
                {
                    conn.Open();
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
    }
}
