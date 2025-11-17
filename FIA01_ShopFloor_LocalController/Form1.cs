using FIA01_ShopFloor_LocalController.Models;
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

namespace FIA01_ShopFloor_LocalController
{
    public partial class Form1 : Form
    {
        private PCBATestWorkStation pcbStation;
        private CellTestWorkStation cellStation;
        private UltraSonicWorkStation usStation;
        private LabelPasteWorkStation labpstStation;
        private LabelCheckWorkStation labchkStation;
        private FinalTestWorkStation ftStation;
        private GP12WorkStation gp12Station;        
        private ProductionStatusChecker productionStatusChecker;
        private CartonWeighingWorkStation cartonWeighingStation;
        private ProductWeighingWorkStation productWeighingStation;
        private ConnectorInspectWorkStation connectorInspectStation;
        private PalletWorkStation palletStation;
        private NGWorkStation ngStation;
        private string weighingWorkStationConfigUrl;
        private int heartBeat;

        public Form1()
        {
            this.InitializeComponent();

            // 讀取 config.ini 文件中的配置
            var config = ReadConfig("config.ini");

            this.pcbStation = new PCBATestWorkStation(config["PCBATestWorkStationUrl"]);
            this.cellStation = new CellTestWorkStation(config["CellTestWorkStationUrl"]);
            this.usStation = new UltraSonicWorkStation(int.Parse(config["UltraSonicWorkStationPort"]));
            this.labpstStation = new LabelPasteWorkStation(int.Parse(config["LabelPasteWorkStationPort"]));
            this.labchkStation = new LabelCheckWorkStation(int.Parse(config["LabelCheckWorkStationPort"]));
            this.ftStation = new FinalTestWorkStation(int.Parse(config["FinalTestWorkStationPort"]));
            this.gp12Station = new GP12WorkStation(config["GP12WorkStationUrl"]);
            this.ngStation = new NGWorkStation(config["NGWorkStationUrl"]);
            this.palletStation = new PalletWorkStation(config["PalletWorkStationUrl"]);
            this.cartonWeighingStation = new CartonWeighingWorkStation(config["CartonWeighingWorkStationUrl"]);
            this.productWeighingStation = new ProductWeighingWorkStation(config["ProductWeighingWorkStationUrl"]);
            this.connectorInspectStation = new ConnectorInspectWorkStation(config["ConnectorInspectStationUrl"]);
            this.productionStatusChecker = new ProductionStatusChecker("database\\local.db");
            this.txtSetWorkOrder.Text = config["WorkOrder"];
            this.txtShowWorkOrder.Text = config["WorkOrder"];
            this.virtualKeyboard1.TargetControl = this.txtSetWorkOrder;
            this.txtSetWorkOrder.SelectionStart = this.txtSetWorkOrder.Text.Length;
            this.weighingWorkStationConfigUrl = config["CartonWeighingWorkStationConfigUrl"];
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
            Logger.Syslog("Starting PCBATestWorkStation...");
            this.pcbStation.Start();
            Logger.Syslog("Starting CellTestStation...");
            this.cellStation.Start();
            Logger.Syslog("Starting UltraSonicWorkStation...");
            this.usStation.Start();
            Logger.Syslog("Starting LabelPasteWorkStation...");
            this.labpstStation.Start();
            Logger.Syslog("Starting LabelCheckWorkStation...");
            this.labchkStation.Start();
            Logger.Syslog("Starting FinalTestWorkStation...");
            this.ftStation.Start();
            Logger.Syslog("Starting GP12WorkStation...");
            this.gp12Station.Start();
            Logger.Syslog("Starting NGWorkStation...");
            this.ngStation.Start();
            Logger.Syslog("Starting PalletWorkStation...");
            this.palletStation.Start();
            Logger.Syslog("Starting CartonWeighingWorkStation...");
            this.cartonWeighingStation.Start();
            Logger.Syslog("Starting ProductWeighingWorkStation...");
            this.productWeighingStation.Start();
            Logger.Syslog("Starting ConnectorInspectWorkStation...");
            this.connectorInspectStation.Start();
            Logger.Syslog("All Workstation started.");
            this.button2.Enabled = true;
            this.button1.Enabled = false;
        }

        private void update_ui_Tick(object sender, EventArgs e)
        {
            // 建立工作站與對應 PictureBox(黃紅綠燈號) 的對應列表
            var stationMap = new List<(WorkStation Station, PictureBox PictureBox)>
            {
                (this.pcbStation, this.pbWSPCBA),
                (this.cellStation, this.pbWSCell),
                (this.usStation, this.pbWSUltrasonic),
                (this.labpstStation , this.pbWSPastelabel),
                (this.labchkStation , this.pbWSLabelcheck),
                (this.ftStation , this.pbWSFinaltest),
                (this.gp12Station , this.pbWSGP12),
                (this.ngStation , this.pbWSNg),
                (this.palletStation , this.pbWSPallet),
                (this.cartonWeighingStation , this.pbWSCartonWeighing),
                (this.productWeighingStation , this.pbWSProductWeighing),
                (this.connectorInspectStation , this.pbWSConnectorInspect),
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

        private void button2_Click(object sender, EventArgs e)
        {
            Logger.Syslog("Stopping PCBATestWorkStation...");
            this.pcbStation.Stop();
            Logger.Syslog("Stopping CellTestWorkStation...");
            this.cellStation.Stop();
            Logger.Syslog("Stopping UltraSonicWorkStation...");
            this.usStation.Stop();
            Logger.Syslog("Stopping LabelPasteWorkStation...");
            this.labpstStation.Stop();
            Logger.Syslog("Stopping LabelCheckWorkStation...");
            this.labchkStation.Stop();
            Logger.Syslog("Stopping FinalTestWorkStation...");
            this.ftStation.Stop();
            Logger.Syslog("Stopping GP12WorkStation...");
            this.gp12Station.Stop();
            Logger.Syslog("Stopping NGWorkStation...");
            this.ngStation.Stop();
            Logger.Syslog("Stopping PalletWorkStation...");
            this.palletStation.Stop();
            Logger.Syslog("Stopping CartonWeighingWorkStation...");
            this.cartonWeighingStation.Stop();
            Logger.Syslog("Stopping ProductWeighingWorkStation...");
            this.productWeighingStation.Stop();
            Logger.Syslog("Stopping ConnectorInspectWorkStation...");
            this.connectorInspectStation.Stop();
            Logger.Syslog("All Workstation stopped.");
            this.button1.Enabled = true;
            this.button2.Enabled = false;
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
            this.lblOkCountWS1.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.pcbStation)}";
            this.lblNgCountWS1.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.pcbStation)}";
            this.lblYieldCountWS1.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.pcbStation).ToString("P2")}";
            this.lblOkCountWS2.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.cellStation)}";
            this.lblNgCountWS2.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.cellStation)}";
            this.lblYieldCountWS2.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.cellStation).ToString("P2")}";
            this.lblOkCountWS4.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.usStation)}";
            this.lblNgCountWS4.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.usStation)}";
            this.lblYieldCountWS4.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.usStation).ToString("P2")}";
            this.lblOkCountWS5.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.labpstStation)}";
            this.lblNgCountWS5.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.labpstStation)}";
            this.lblYieldCountWS5.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.labpstStation).ToString("P2")}";
            this.lblOkCountWS6.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.labchkStation)}";
            this.lblNgCountWS6.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.labchkStation)}";
            this.lblYieldCountWS6.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.labchkStation).ToString("P2")}";
            this.lblOkCountWS7.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.ftStation)}";
            this.lblNgCountWS7.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.ftStation)}";
            this.lblYieldCountWS7.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.ftStation).ToString("P2")}";
            this.lblOkCountWS9.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.gp12Station)}";
            this.lblNgCountWS9.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.gp12Station)}";
            this.lblYieldCountWS9.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.gp12Station).ToString("P2")}";
            this.lblOkCountWS10.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.cartonWeighingStation)}";
            this.lblNgCountWS10.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.cartonWeighingStation)}";
            this.lblYieldCountWS10.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.cartonWeighingStation).ToString("P2")}";
            this.lblOkCountWS11.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.productWeighingStation)}";
            this.lblNgCountWS11.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.productWeighingStation)}";
            this.lblYieldCountWS11.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.productWeighingStation).ToString("P2")}";
            this.lblOkCountWS12.Text = $"{this.productionStatusChecker.GetWorkStationCountOk(this.connectorInspectStation)}";
            this.lblNgCountWS12.Text = $"{this.productionStatusChecker.GetWorkStationCountNg(this.connectorInspectStation)}";
            this.lblYieldCountWS12.Text = $"{this.productionStatusChecker.GetWorkStationYield(this.connectorInspectStation).ToString("P2")}";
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
            string apiUrl = "http://192.168.28.37:8800/api/heartbeat";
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
