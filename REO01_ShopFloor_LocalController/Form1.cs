using REO01_ShopFloor_LocalController.Models;
using MaterialSkin;
using MaterialSkin.Controls;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace REO01_ShopFloor_LocalController
{
    public partial class Form1 : Form
    {
        private CellTestWorkStation cellStation;
        private ModuleCellWorkStation modulecellStation;
        private ModuleCellWorkStation2 modulecellStation2;
        private ModuleCellIRWorkStation modulecellirStation;
        private ModulePcbaWorkStation modulePcbaStation;
        private PcbaCellIRWorkStation pcbacellirStation;
        private PackModuleWorkStation packmoduleStation;
        private PackModuleWorkStation2 packmoduleStation2;
        private NGWorkStation ngStation;
        private ProductionStatusChecker productionStatusChecker;
        private string weighingWorkStationConfigUrl;
        private int heartBeat;

        public Form1()
        {
            this.InitializeComponent();

            // 讀取 config.ini 文件中的配置
            var config = ReadConfig("config.ini");

            this.cellStation = new CellTestWorkStation(config["CellTestWorkStationUrl"]);
            this.modulecellStation = new ModuleCellWorkStation(config["ModuleCellWorkStationUrl"]);
            this.modulecellStation2 = new ModuleCellWorkStation2(config["ModuleCellWorkStation2Url"]);
            this.modulecellirStation = new ModuleCellIRWorkStation(config["ModuleCellIRWorkStationUrl"]);
            this.modulePcbaStation = new ModulePcbaWorkStation(config["ModulePcbaWorkStationUrl"]);            
            this.pcbacellirStation = new PcbaCellIRWorkStation(config["PcbaCellIRWorkStationUrl"]);
            this.packmoduleStation = new PackModuleWorkStation(config["PackModuleWorkStationUrl"]);
            this.packmoduleStation2 = new PackModuleWorkStation2(config["PackModuleWorkStation2Url"]);

            this.ngStation = new NGWorkStation(config["NGWorkStationUrl"]);
            this.productionStatusChecker = new ProductionStatusChecker("database\\local.db");
            this.txtSetWorkOrder.Text = config["WorkOrder"];
            this.txtShowWorkOrder.Text = config["WorkOrder"];
            this.virtualKeyboard1.TargetControl = this.txtSetWorkOrder;
            this.txtSetWorkOrder.SelectionStart = this.txtSetWorkOrder.Text.Length;
            Logger.LogMessage += this.Logger_LogMessage;
        }

        private Dictionary<string, string> ReadConfig(string filePath)
        {
            var config = new Dictionary<string, string>();
            foreach (var line in File.ReadAllLines(filePath))
            {
                if (line.Contains('='))
                {
                    var parts = line.Split(new[] { '=' }, 2);
                    config[parts[0].Trim()] = parts[1].Trim();
                }
            }
            return config;
        }

        private void Logger_LogMessage(string message)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action<string>(this.Logger_LogMessage), message);
            }
            else
            {
                // 如果內容超過3000行，清掉再加入新的
                if (this.listboxLog.Items.Count > 3000)
                {
                    this.listboxLog.Items.Clear();
                }
                this.listboxLog.Items.Add(message);
                // 選取最後一個項目，使畫面自動捲到底
                this.listboxLog.SelectedIndex = this.listboxLog.Items.Count - 1;
                // 如果不想保留選取，馬上清掉
                this.listboxLog.SelectedIndex = -1;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Logger.Syslog("Starting CellTestStation...");
            this.cellStation.Start();
            Logger.Syslog("Starting ModuleCellWorkStation...");
            this.modulecellStation.Start();            
            Logger.Syslog("Starting ModuleCellWorkStation2...");
            this.modulecellStation2.Start();            

            Logger.Syslog("Starting ModuleCellIRWorkStation...");
            this.modulecellirStation.Start();            
            Logger.Syslog("Starting ModulePcbaWorkStation...");
            this.modulePcbaStation.Start();
            Logger.Syslog("Starting PcbaCellIRWorkStation...");
            this.pcbacellirStation.Start();

            Logger.Syslog("Starting PackModuleWorkStation...");
            this.packmoduleStation.Start();
            Logger.Syslog("Starting PackModuleWorkStation2...");
            this.packmoduleStation2.Start();

            Logger.Syslog("Starting NGWorkStation...");
            this.ngStation.Start();
            Logger.Syslog("All Workstation started.");
            this.button2.Enabled = true;
            this.button1.Enabled = false;
        }

        private void update_ui_Tick(object sender, EventArgs e)
        {
            // 建立工作站與對應 PictureBox(黃紅綠燈號) 的對應列表
            var stationMap = new List<(WorkStation Station, PictureBox PictureBox)>
            {
                (this.cellStation, this.pbWSCell),
                (this.modulecellStation, this.pbWSModuleCell),
                (this.modulecellStation2, this.pbWSModuleCell2),
                (this.modulecellirStation , this.pbWSModuleCellIR),
                (this.modulePcbaStation , this.pbWSModulePcba),
                (this.pcbacellirStation , this.pbWSPcbaCellIR),
                (this.packmoduleStation , this.pbWSPackModule),
                (this.packmoduleStation2 , this.pbWSPackModule2),
                (this.ngStation , this.pbWSNg),
            };

            // 共用邏輯處理
            foreach (var (station, pictureBox) in stationMap)
            {
                pictureBox.BackgroundImage = this.GetStatusImage(station);
            }

            // 更新工況的Ui顯示
            this.lblCountWIP.Text = $"{this.productionStatusChecker.WIP}";
            this.lblCountOK.Text = $"{this.productionStatusChecker.OKCount}";
            this.lblCountNG.Text = $"{this.productionStatusChecker.NGCount}";

            // 更新當前日期和時間
            this.lblDatetime.Text = DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss");

            // 更新心跳計數器
            this.lblHeartBeat.Text = $"HearBeat: {this.heartBeat}";
        }

        private Image GetStatusImage(WorkStation station)
        {
            if (station.IsRunning)
            {
                return station.IsError
                    ? Properties.Resources.red_light_filled_128x128
                    : Properties.Resources.green_light_filled_128x128;
            }
            else
            {
                return Properties.Resources.yellow_light_filled_128x128;
            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            Logger.Syslog("Stopping CellTestWorkStation...");
            this.cellStation.Stop();
            Logger.Syslog("Stopping ModuleCellWorkStation...");
            this.modulecellStation.Stop();            
            Logger.Syslog("Stopping ModuleCellWorkStation2...");
            this.modulecellStation2.Stop();            

            Logger.Syslog("Stopping ModuleCellIRWorkStation...");
            this.modulecellirStation.Stop();                       
            Logger.Syslog("Stopping ModulePcbaWorkStation...");
            this.modulePcbaStation.Stop();
            Logger.Syslog("Stopping PcbaCellIRWorkStation...");
            this.pcbacellirStation.Stop();

            Logger.Syslog("Stopping PackModuleWorkStation...");
            this.packmoduleStation.Stop();
            Logger.Syslog("Stopping PackModuleWorkStation2...");
            this.packmoduleStation2.Stop(); 

            Logger.Syslog("Stopping NGWorkStation...");
            this.ngStation.Stop();
            Logger.Syslog("All Workstation stopped.");

            // 停止後立即禁止按下開始，並在背景等待15秒後才允許再次啟動
            this.button1.Enabled = false;
            this.button2.Enabled = false;

            // 非阻塞等待 15 秒（不顯示提示視窗）
            await Task.Delay(TimeSpan.FromSeconds(15));

            // 等待結束後若表單仍存在則允許按開始
            if (!this.IsDisposed && !this.Disposing)
            {
                this.button1.Enabled = true;
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.hbWorker.RunWorkerAsync();
        }

        private void update_production_status_Tick(object sender, EventArgs e)
        {
            // 更新 WIP
            this.productionStatusChecker.UpdateWIP();
            // 更新 OK 數量
            this.productionStatusChecker.UpdateOK();
            // 更新 NG 數量
            this.productionStatusChecker.UpdateNG();
            // 更新工況的Ui顯示            
            this.lblOkCountWS1.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.cellStation)}";
            this.lblNgCountWS1.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.cellStation)}";
            this.lblYieldCountWS1.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.cellStation).ToString("P2")}";
            this.lblOkCountWS2.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.modulecellStation)}";
            this.lblNgCountWS2.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.modulecellStation)}";
            this.lblYieldCountWS2.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.modulecellStation).ToString("P2")}";
            this.lblOkCountWS3.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.modulecellirStation)}";
            this.lblNgCountWS3.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.modulecellirStation)}";
            this.lblYieldCountWS3.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.modulecellirStation).ToString("P2")}";
            this.lblOkCountWS4.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.modulePcbaStation)}";
            this.lblNgCountWS4.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.modulePcbaStation)}";
            this.lblYieldCountWS4.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.modulePcbaStation).ToString("P2")}";
            this.lblOkCountWS5.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.pcbacellirStation)}";
            this.lblNgCountWS5.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.pcbacellirStation)}";
            this.lblYieldCountWS5.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.pcbacellirStation).ToString("P2")}";
            this.lblOkCountWS6.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.packmoduleStation)}";
            this.lblNgCountWS6.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.packmoduleStation)}";
            this.lblYieldCountWS6.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.packmoduleStation).ToString("P2")}";

            this.lblOkCountWS102.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.modulecellStation2)}";
            this.lblNgCountWS102.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.modulecellStation2)}";
            this.lblYieldCountWS102.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.modulecellStation2).ToString("P2")}";
            this.lblOkCountWS106.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.packmoduleStation2)}";
            this.lblNgCountWS106.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.packmoduleStation2)}";
            this.lblYieldCountWS106.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.packmoduleStation2).ToString("P2")}";
        }

        private void btnSetWorkOrder_Click(object sender, EventArgs e)
        {
            // 更新工單
            this.txtShowWorkOrder.Text = this.txtSetWorkOrder.Text;

            // 寫入 config.ini 文件中的 WorkOrder 欄位
            WriteConfig("config.ini", "WorkOrder", this.txtSetWorkOrder.Text);

            // 更新秤重台的工單
            UpdateWoNum(this.weighingWorkStationConfigUrl, this.txtSetWorkOrder.Text);
        }

        public static void UpdateWoNum(string filePath, string newWoNum)
        {
            try
            {
                filePath += "\\_setup.ini";
                // 讀取所有行
                var lines = File.ReadAllLines(filePath).ToList();

                for (int i = 0; i < lines.Count; i++)
                {
                    if (lines[i].StartsWith("WoNum="))
                    {
                        lines[i] = $"WoNum={newWoNum}";
                        break; // 找到就換掉，然後跳出
                    }
                }

                // 寫回檔案（覆蓋）
                File.WriteAllLines(filePath, lines);

                Logger.Syslog($"工號已更新成功: {newWoNum}");
            }
            catch (Exception ex)
            {
                Logger.Syslog("更新工號時發生錯誤: " + ex.Message);
            }
        }


        private void WriteConfig(string filePath, string key, string value)
        {
            var lines = File.ReadAllLines(filePath);
            for (int i = 0; i < lines.Length; i++)
            {
                if (lines[i].StartsWith(key + "="))
                {
                    lines[i] = key + "=" + value;
                    break;
                }
            }
            File.WriteAllLines(filePath, lines);
        }

        private void txtSetWorkOrder_TextChanged(object sender, EventArgs e)
        {
            if (!this.txtSetWorkOrder.Text.StartsWith("5125-"))
            {
                this.txtSetWorkOrder.Text = "5125-";
            }
        }

        private void hbWorker_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
        {
            string apiUrl = "http://10.10.32.106:8800/api/heartbeat";
            this.heartBeat = 0;
            while (true)
            {
                Thread.Sleep(1000);
                // 發送心跳
                this.SendHeartbeat(apiUrl);
            }
        }

        private void SendHeartbeat(string apiUrl) 
        {
            var payload = new
            {
                heartbeat = this.heartBeat,
            };

            string json = Newtonsoft.Json.JsonConvert.SerializeObject(payload);

            try
            {
                using (var client = new System.Net.Http.HttpClient())
                {
                    var content = new System.Net.Http.StringContent(json, Encoding.UTF8, "application/json");
                    var response = client.PostAsync(apiUrl, content).Result;
                    if (response.IsSuccessStatusCode)
                    {
                        // Logger.Syslog("Heartbeat sent successfully.");
                        this.heartBeat++;
                        this.heartBeat %= 256;
                    }
                    else
                    {
                        // Logger.Syslog($"Heartbeat failed: {response.StatusCode}");
                    }
                }
            }
            catch (Exception ex)
            {
                // Logger.Syslog("Heartbeat error: " + ex.Message);
            }
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {

        }
    }
}
