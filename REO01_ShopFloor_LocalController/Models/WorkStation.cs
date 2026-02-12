using System;
using System.IO;
using System.Net.Http;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace REO01_ShopFloor_LocalController.Models
{
    /// <summary>
    /// WorkStation abstract class for every test machine.
    /// </summary>
    public abstract class WorkStation
    {
        /// <summary>
        /// Gets or sets a error code value of workstation.
        /// </summary>
        private int errorCode = 0;

        /// <summary>
        /// Background thread for running workstation tasks.
        /// </summary>
        private Thread workThread;

        /// <summary>
        /// Gets a value indicating whether workstation is running.
        /// </summary>
        public bool IsRunning { get; private set; }

        /// <summary>
        /// Gets or sets a database path of workstation.
        /// </summary>
        public string DatabasePath { get; set; }

        /// <summary>
        /// Gets or sets a datasheet prefix of workstation.
        /// </summary>
        public string DatabasePrefix { get; set; }

        /// <summary>
        /// Gets a value indicating whether workstation is occurring errors.
        /// </summary>
        public bool IsError
        {
            get
            {
                return this.errorCode != 0;
            }
        }

        /// <summary>
        /// Running data acquire process, may use samba/socket/serial.
        /// </summary>
        /// <returns>true if Success. otherwise false.</returns>
        public abstract bool Acquire();

        /// <summary>
        /// Storage data to local database.
        /// </summary>
        /// <returns>true if Success. otherwise false.</returns>
        public abstract bool Storage();

        /// <summary>
        /// Push data to backend throught API.
        /// </summary>
        /// <returns>true if Success. otherwise false.</returns>
        public abstract bool Push();

        /// <summary>
        /// Do something before workstation closing.
        /// </summary>
        /// <returns>true if Success. otherwise false.</returns>
        public abstract bool Closing();

        /// <summary>
        /// Do something before workstation start.
        /// </summary>
        /// <returns>true if Success. otherwise false.</returns>
        public abstract bool Starting();

        /// <summary>
        /// Start this workstation in new thread.
        /// </summary>
        public void Start()
        {
            if (this.IsRunning)
            {
                return; // avoid dumplicated
            }

            this.IsRunning = true;

            this.workThread = new Thread(() =>
            {
                this.Starting();
                while (this.IsRunning)
                {
                    bool acquireSuccess = this.Acquire();
                    bool storageSuccess = this.Storage();
                    bool pushSuccess = this.Push();

                    if (!acquireSuccess)
                    {
                        this.errorCode |= 1;
                    }

                    if (!storageSuccess)
                    {
                        this.errorCode |= 1 << 1;
                    }

                    if (!pushSuccess)
                    {
                        this.errorCode |= 1 << 2;
                    }

                    if (acquireSuccess && storageSuccess && pushSuccess)
                    {
                        this.errorCode = 0; // reset error code only when all works done successfully
                    }

                    Thread.Sleep(1000);
                }
            })
            {
                IsBackground = true, // set as background thread
            };

            this.workThread.Start();
        }

        /// <summary>
        /// Stop this workstation.
        /// </summary>
        public void Stop()
        {
            this.IsRunning = false;
            this.Closing();
            if (this.workThread != null && this.workThread.IsAlive)
            {
                // this.workThread.Join(); // wait for thread to exit safely
                this.workThread = null;
            }
        }

        /// <summary>
        /// Get Hash value from file.
        /// </summary>
        /// <param name= "filePath">input file path</param>
        /// <returns>hash value</returns>
        public string ComputeFileHash(string filePath)
        {
            using (FileStream stream = File.OpenRead(filePath))
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", string.Empty).ToLower();
            }
        }

        /// <summary>
        /// 將 JSON 發送到指定的 URL 並回傳回應
        /// </summary>
        /// <param name="url">目標 URL</param>
        /// <param name="json">要發送的 JSON 字串</param>
        /// <returns>HTTP 回應</returns>
        public HttpResponseMessage PostJson(string url, string json)
        {
            using (HttpClient client = new HttpClient())
            {
                // 設定內容為 JSON
                StringContent content = new StringContent(json, Encoding.UTF8, "application/json");
                // 同步呼叫 PostAsync，並取得回應
                HttpResponseMessage response = client.PostAsync(url, content).GetAwaiter().GetResult();
                return response;
            }
        }
    }
}
