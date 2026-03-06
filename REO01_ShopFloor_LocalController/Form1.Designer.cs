
namespace REO01_ShopFloor_LocalController
{
    partial class Form1
    {
        /// <summary>
        /// 設計工具所需的變數。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清除任何使用中的資源。
        /// </summary>
        /// <param name="disposing">如果應該處置受控資源則為 true，否則為 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 設計工具產生的程式碼

        /// <summary>
        /// 此為設計工具支援所需的方法 - 請勿使用程式碼編輯器修改
        /// 這個方法的內容。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.update_ui = new System.Windows.Forms.Timer(this.components);
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPage1 = new System.Windows.Forms.TabPage();
            this.materialCard12 = new MaterialSkin.Controls.MaterialCard();
            this.pbWSPackModule = new System.Windows.Forms.PictureBox();
            this.lblWSPallet = new System.Windows.Forms.Label();
            this.materialCard11 = new MaterialSkin.Controls.MaterialCard();
            this.pbWSNg = new System.Windows.Forms.PictureBox();
            this.lblWSNg = new System.Windows.Forms.Label();
            this.materialCard10 = new MaterialSkin.Controls.MaterialCard();
            this.pbWSPcbaCellIR = new System.Windows.Forms.PictureBox();
            this.lblWSConnectorInspect = new System.Windows.Forms.Label();
            this.materialCard9 = new MaterialSkin.Controls.MaterialCard();
            this.pbWSModulePcba = new System.Windows.Forms.PictureBox();
            this.label37 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtShowWorkOrder = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblCountWIP = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lblCountNG = new System.Windows.Forms.Label();
            this.lblCountOK = new System.Windows.Forms.Label();
            this.materialCard7 = new MaterialSkin.Controls.MaterialCard();
            this.pbWSModuleCellIR = new System.Windows.Forms.PictureBox();
            this.lblWSGP12 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.materialCard2 = new MaterialSkin.Controls.MaterialCard();
            this.pbWSCell = new System.Windows.Forms.PictureBox();
            this.lblWSCell = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.materialCard1 = new MaterialSkin.Controls.MaterialCard();
            this.pbWSModuleCell = new System.Windows.Forms.PictureBox();
            this.lblWSPCBA = new System.Windows.Forms.Label();
            this.listboxLog = new System.Windows.Forms.ListBox();
            this.tabPage3 = new System.Windows.Forms.TabPage();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.lblYieldCountWS1 = new System.Windows.Forms.Label();
            this.lblYieldCountWS2 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.lblOkCountWS1 = new System.Windows.Forms.Label();
            this.lblOkCountWS2 = new System.Windows.Forms.Label();
            this.lblNgCountWS1 = new System.Windows.Forms.Label();
            this.lblNgCountWS2 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.lblOkCountWS9 = new System.Windows.Forms.Label();
            this.lblNgCountWS9 = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.lblOkCountWS11 = new System.Windows.Forms.Label();
            this.lblNgCountWS11 = new System.Windows.Forms.Label();
            this.lblYieldCountWS9 = new System.Windows.Forms.Label();
            this.lblYieldCountWS11 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.lblOkCountWS12 = new System.Windows.Forms.Label();
            this.lblNgCountWS12 = new System.Windows.Forms.Label();
            this.lblYieldCountWS12 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.lblOkCountWS10 = new System.Windows.Forms.Label();
            this.lblNgCountWS10 = new System.Windows.Forms.Label();
            this.lblYieldCountWS10 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.tabPage2 = new System.Windows.Forms.TabPage();
            this.virtualKeyboard1 = new REO01_ShopFloor_LocalController.VirtualKeyboard();
            this.btnSetWorkOrder = new System.Windows.Forms.Button();
            this.lblWorkOderNum = new System.Windows.Forms.Label();
            this.txtSetWorkOrder = new System.Windows.Forms.TextBox();
            this.update_production_status = new System.Windows.Forms.Timer(this.components);
            this.lblDatetime = new System.Windows.Forms.Label();
            this.hbWorker = new System.ComponentModel.BackgroundWorker();
            this.lblHeartBeat = new System.Windows.Forms.Label();
            this.tabControl1.SuspendLayout();
            this.tabPage1.SuspendLayout();
            this.materialCard12.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSPackModule)).BeginInit();
            this.materialCard11.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSNg)).BeginInit();
            this.materialCard10.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSPcbaCellIR)).BeginInit();
            this.materialCard9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSModulePcba)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.materialCard7.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSModuleCellIR)).BeginInit();
            this.materialCard2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSCell)).BeginInit();
            this.materialCard1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSModuleCell)).BeginInit();
            this.tabPage3.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tabPage2.SuspendLayout();
            this.SuspendLayout();
            // 
            // update_ui
            // 
            this.update_ui.Enabled = true;
            this.update_ui.Interval = 1000;
            this.update_ui.Tick += new System.EventHandler(this.update_ui_Tick);
            // 
            // tabControl1
            // 
            this.tabControl1.Controls.Add(this.tabPage1);
            this.tabControl1.Controls.Add(this.tabPage3);
            this.tabControl1.Controls.Add(this.tabPage2);
            this.tabControl1.Font = new System.Drawing.Font("微軟正黑體", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.tabControl1.Location = new System.Drawing.Point(12, 28);
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.SelectedIndex = 0;
            this.tabControl1.Size = new System.Drawing.Size(1071, 800);
            this.tabControl1.TabIndex = 9;
            // 
            // tabPage1
            // 
            this.tabPage1.Controls.Add(this.materialCard12);
            this.tabPage1.Controls.Add(this.materialCard11);
            this.tabPage1.Controls.Add(this.materialCard10);
            this.tabPage1.Controls.Add(this.materialCard9);
            this.tabPage1.Controls.Add(this.groupBox1);
            this.tabPage1.Controls.Add(this.materialCard7);
            this.tabPage1.Controls.Add(this.button1);
            this.tabPage1.Controls.Add(this.materialCard2);
            this.tabPage1.Controls.Add(this.button2);
            this.tabPage1.Controls.Add(this.materialCard1);
            this.tabPage1.Controls.Add(this.listboxLog);
            this.tabPage1.Location = new System.Drawing.Point(4, 40);
            this.tabPage1.Name = "tabPage1";
            this.tabPage1.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage1.Size = new System.Drawing.Size(1063, 756);
            this.tabPage1.TabIndex = 0;
            this.tabPage1.Text = "系統概覽";
            this.tabPage1.UseVisualStyleBackColor = true;
            this.tabPage1.Click += new System.EventHandler(this.tabPage1_Click);
            // 
            // materialCard12
            // 
            this.materialCard12.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard12.Controls.Add(this.pbWSPackModule);
            this.materialCard12.Controls.Add(this.lblWSPallet);
            this.materialCard12.Depth = 0;
            this.materialCard12.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard12.Location = new System.Drawing.Point(887, 524);
            this.materialCard12.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard12.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard12.Name = "materialCard12";
            this.materialCard12.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard12.Size = new System.Drawing.Size(169, 75);
            this.materialCard12.TabIndex = 9;
            // 
            // pbWSPackModule
            // 
            this.pbWSPackModule.BackgroundImage = global::REO01_ShopFloor_LocalController.Properties.Resources.yellow_light_filled_128x128;
            this.pbWSPackModule.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbWSPackModule.Location = new System.Drawing.Point(121, 13);
            this.pbWSPackModule.Name = "pbWSPackModule";
            this.pbWSPackModule.Size = new System.Drawing.Size(35, 48);
            this.pbWSPackModule.TabIndex = 5;
            this.pbWSPackModule.TabStop = false;
            // 
            // lblWSPallet
            // 
            this.lblWSPallet.AutoSize = true;
            this.lblWSPallet.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblWSPallet.Location = new System.Drawing.Point(5, 23);
            this.lblWSPallet.Name = "lblWSPallet";
            this.lblWSPallet.Size = new System.Drawing.Size(110, 26);
            this.lblWSPallet.TabIndex = 6;
            this.lblWSPallet.Text = "PACK組裝";
            // 
            // materialCard11
            // 
            this.materialCard11.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard11.Controls.Add(this.pbWSNg);
            this.materialCard11.Controls.Add(this.lblWSNg);
            this.materialCard11.Depth = 0;
            this.materialCard11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard11.Location = new System.Drawing.Point(887, 623);
            this.materialCard11.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard11.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard11.Name = "materialCard11";
            this.materialCard11.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard11.Size = new System.Drawing.Size(169, 75);
            this.materialCard11.TabIndex = 9;
            // 
            // pbWSNg
            // 
            this.pbWSNg.BackgroundImage = global::REO01_ShopFloor_LocalController.Properties.Resources.yellow_light_filled_128x128;
            this.pbWSNg.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbWSNg.Location = new System.Drawing.Point(121, 13);
            this.pbWSNg.Name = "pbWSNg";
            this.pbWSNg.Size = new System.Drawing.Size(35, 48);
            this.pbWSNg.TabIndex = 5;
            this.pbWSNg.TabStop = false;
            // 
            // lblWSNg
            // 
            this.lblWSNg.AutoSize = true;
            this.lblWSNg.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblWSNg.Location = new System.Drawing.Point(5, 23);
            this.lblWSNg.Name = "lblWSNg";
            this.lblWSNg.Size = new System.Drawing.Size(92, 26);
            this.lblWSNg.TabIndex = 6;
            this.lblWSNg.Text = "NG 記錄";
            // 
            // materialCard10
            // 
            this.materialCard10.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard10.Controls.Add(this.pbWSPcbaCellIR);
            this.materialCard10.Controls.Add(this.lblWSConnectorInspect);
            this.materialCard10.Depth = 0;
            this.materialCard10.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard10.Location = new System.Drawing.Point(887, 425);
            this.materialCard10.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard10.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard10.Name = "materialCard10";
            this.materialCard10.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard10.Size = new System.Drawing.Size(169, 75);
            this.materialCard10.TabIndex = 15;
            // 
            // pbWSPcbaCellIR
            // 
            this.pbWSPcbaCellIR.BackgroundImage = global::REO01_ShopFloor_LocalController.Properties.Resources.yellow_light_filled_128x128;
            this.pbWSPcbaCellIR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbWSPcbaCellIR.Location = new System.Drawing.Point(121, 13);
            this.pbWSPcbaCellIR.Name = "pbWSPcbaCellIR";
            this.pbWSPcbaCellIR.Size = new System.Drawing.Size(35, 48);
            this.pbWSPcbaCellIR.TabIndex = 5;
            this.pbWSPcbaCellIR.TabStop = false;
            // 
            // lblWSConnectorInspect
            // 
            this.lblWSConnectorInspect.AutoSize = true;
            this.lblWSConnectorInspect.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblWSConnectorInspect.Location = new System.Drawing.Point(5, 23);
            this.lblWSConnectorInspect.Name = "lblWSConnectorInspect";
            this.lblWSConnectorInspect.Size = new System.Drawing.Size(110, 26);
            this.lblWSConnectorInspect.TabIndex = 6;
            this.lblWSConnectorInspect.Text = "PCBA焊後";
            // 
            // materialCard9
            // 
            this.materialCard9.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard9.Controls.Add(this.pbWSModulePcba);
            this.materialCard9.Controls.Add(this.label37);
            this.materialCard9.Depth = 0;
            this.materialCard9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard9.Location = new System.Drawing.Point(887, 326);
            this.materialCard9.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard9.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard9.Name = "materialCard9";
            this.materialCard9.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard9.Size = new System.Drawing.Size(169, 75);
            this.materialCard9.TabIndex = 16;
            // 
            // pbWSModulePcba
            // 
            this.pbWSModulePcba.BackgroundImage = global::REO01_ShopFloor_LocalController.Properties.Resources.yellow_light_filled_128x128;
            this.pbWSModulePcba.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbWSModulePcba.Location = new System.Drawing.Point(121, 13);
            this.pbWSModulePcba.Name = "pbWSModulePcba";
            this.pbWSModulePcba.Size = new System.Drawing.Size(35, 48);
            this.pbWSModulePcba.TabIndex = 5;
            this.pbWSModulePcba.TabStop = false;
            // 
            // label37
            // 
            this.label37.AutoSize = true;
            this.label37.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label37.Location = new System.Drawing.Point(5, 23);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(117, 26);
            this.label37.TabIndex = 6;
            this.label37.Text = "大小板綁定";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtShowWorkOrder);
            this.groupBox1.Controls.Add(this.label6);
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.Location = new System.Drawing.Point(17, 91);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(853, 242);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "生產狀況";
            // 
            // txtShowWorkOrder
            // 
            this.txtShowWorkOrder.Location = new System.Drawing.Point(143, 53);
            this.txtShowWorkOrder.Name = "txtShowWorkOrder";
            this.txtShowWorkOrder.ReadOnly = true;
            this.txtShowWorkOrder.Size = new System.Drawing.Size(318, 39);
            this.txtShowWorkOrder.TabIndex = 17;
            this.txtShowWorkOrder.Text = "WorkOrder";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(27, 56);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(110, 31);
            this.label6.TabIndex = 16;
            this.label6.Text = "工單號碼";
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 10F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 40F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.label1, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.label2, 0, 1);
            this.tableLayoutPanel1.Controls.Add(this.label3, 1, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblCountWIP, 1, 1);
            this.tableLayoutPanel1.Controls.Add(this.label5, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.label4, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.lblCountNG, 2, 1);
            this.tableLayoutPanel1.Controls.Add(this.lblCountOK, 3, 1);
            this.tableLayoutPanel1.Location = new System.Drawing.Point(6, 119);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 2;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(826, 100);
            this.tableLayoutPanel1.TabIndex = 14;
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(11, 9);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(62, 31);
            this.label1.TabIndex = 0;
            this.label1.Text = "項目";
            // 
            // label2
            // 
            this.label2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(11, 59);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(62, 31);
            this.label2.TabIndex = 1;
            this.label2.Text = "總數";
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(143, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(210, 31);
            this.label3.TabIndex = 2;
            this.label3.Text = "Work In Progress";
            // 
            // lblCountWIP
            // 
            this.lblCountWIP.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCountWIP.AutoSize = true;
            this.lblCountWIP.Location = new System.Drawing.Point(234, 59);
            this.lblCountWIP.Name = "lblCountWIP";
            this.lblCountWIP.Size = new System.Drawing.Size(28, 31);
            this.lblCountWIP.TabIndex = 5;
            this.lblCountWIP.Text = "0";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(423, 9);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(185, 31);
            this.label5.TabIndex = 4;
            this.label5.Text = "Estimated Loss";
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(625, 9);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(193, 31);
            this.label4.TabIndex = 3;
            this.label4.Text = "Finished Goods";
            // 
            // lblCountNG
            // 
            this.lblCountNG.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCountNG.AutoSize = true;
            this.lblCountNG.Location = new System.Drawing.Point(501, 59);
            this.lblCountNG.Name = "lblCountNG";
            this.lblCountNG.Size = new System.Drawing.Size(28, 31);
            this.lblCountNG.TabIndex = 7;
            this.lblCountNG.Text = "0";
            // 
            // lblCountOK
            // 
            this.lblCountOK.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblCountOK.AutoSize = true;
            this.lblCountOK.Location = new System.Drawing.Point(708, 59);
            this.lblCountOK.Name = "lblCountOK";
            this.lblCountOK.Size = new System.Drawing.Size(28, 31);
            this.lblCountOK.TabIndex = 6;
            this.lblCountOK.Text = "0";
            // 
            // materialCard7
            // 
            this.materialCard7.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard7.Controls.Add(this.pbWSModuleCellIR);
            this.materialCard7.Controls.Add(this.lblWSGP12);
            this.materialCard7.Depth = 0;
            this.materialCard7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard7.Location = new System.Drawing.Point(887, 227);
            this.materialCard7.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard7.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard7.Name = "materialCard7";
            this.materialCard7.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard7.Size = new System.Drawing.Size(169, 75);
            this.materialCard7.TabIndex = 13;
            // 
            // pbWSModuleCellIR
            // 
            this.pbWSModuleCellIR.BackgroundImage = global::REO01_ShopFloor_LocalController.Properties.Resources.yellow_light_filled_128x128;
            this.pbWSModuleCellIR.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbWSModuleCellIR.Location = new System.Drawing.Point(121, 13);
            this.pbWSModuleCellIR.Name = "pbWSModuleCellIR";
            this.pbWSModuleCellIR.Size = new System.Drawing.Size(35, 48);
            this.pbWSModuleCellIR.TabIndex = 5;
            this.pbWSModuleCellIR.TabStop = false;
            // 
            // lblWSGP12
            // 
            this.lblWSGP12.AutoSize = true;
            this.lblWSGP12.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblWSGP12.Location = new System.Drawing.Point(5, 23);
            this.lblWSGP12.Name = "lblWSGP12";
            this.lblWSGP12.Size = new System.Drawing.Size(96, 26);
            this.lblWSGP12.TabIndex = 6;
            this.lblWSGP12.Text = "鋁排焊後";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("微軟正黑體", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button1.Location = new System.Drawing.Point(38, 29);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(102, 36);
            this.button1.TabIndex = 0;
            this.button1.Text = "開始生產";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // materialCard2
            // 
            this.materialCard2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard2.Controls.Add(this.pbWSCell);
            this.materialCard2.Controls.Add(this.lblWSCell);
            this.materialCard2.Depth = 0;
            this.materialCard2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard2.Location = new System.Drawing.Point(887, 29);
            this.materialCard2.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard2.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard2.Name = "materialCard2";
            this.materialCard2.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard2.Size = new System.Drawing.Size(169, 75);
            this.materialCard2.TabIndex = 8;
            // 
            // pbWSCell
            // 
            this.pbWSCell.BackgroundImage = global::REO01_ShopFloor_LocalController.Properties.Resources.yellow_light_filled_128x128;
            this.pbWSCell.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbWSCell.Location = new System.Drawing.Point(121, 13);
            this.pbWSCell.Name = "pbWSCell";
            this.pbWSCell.Size = new System.Drawing.Size(35, 48);
            this.pbWSCell.TabIndex = 5;
            this.pbWSCell.TabStop = false;
            // 
            // lblWSCell
            // 
            this.lblWSCell.AutoSize = true;
            this.lblWSCell.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblWSCell.Location = new System.Drawing.Point(5, 23);
            this.lblWSCell.Name = "lblWSCell";
            this.lblWSCell.Size = new System.Drawing.Size(92, 26);
            this.lblWSCell.TabIndex = 6;
            this.lblWSCell.Text = "Cell分選";
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("微軟正黑體", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.button2.Location = new System.Drawing.Point(160, 29);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(102, 36);
            this.button2.TabIndex = 2;
            this.button2.Text = "停止生產";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // materialCard1
            // 
            this.materialCard1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.materialCard1.Controls.Add(this.pbWSModuleCell);
            this.materialCard1.Controls.Add(this.lblWSPCBA);
            this.materialCard1.Depth = 0;
            this.materialCard1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(222)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(0)))));
            this.materialCard1.Location = new System.Drawing.Point(887, 128);
            this.materialCard1.Margin = new System.Windows.Forms.Padding(14);
            this.materialCard1.MouseState = MaterialSkin.MouseState.HOVER;
            this.materialCard1.Name = "materialCard1";
            this.materialCard1.Padding = new System.Windows.Forms.Padding(14);
            this.materialCard1.Size = new System.Drawing.Size(169, 75);
            this.materialCard1.TabIndex = 7;
            // 
            // pbWSModuleCell
            // 
            this.pbWSModuleCell.BackgroundImage = global::REO01_ShopFloor_LocalController.Properties.Resources.yellow_light_filled_128x128;
            this.pbWSModuleCell.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.pbWSModuleCell.Location = new System.Drawing.Point(121, 13);
            this.pbWSModuleCell.Name = "pbWSModuleCell";
            this.pbWSModuleCell.Size = new System.Drawing.Size(35, 48);
            this.pbWSModuleCell.TabIndex = 5;
            this.pbWSModuleCell.TabStop = false;
            // 
            // lblWSPCBA
            // 
            this.lblWSPCBA.AutoSize = true;
            this.lblWSPCBA.Font = new System.Drawing.Font("微軟正黑體", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblWSPCBA.Location = new System.Drawing.Point(5, 23);
            this.lblWSPCBA.Name = "lblWSPCBA";
            this.lblWSPCBA.Size = new System.Drawing.Size(98, 26);
            this.lblWSPCBA.TabIndex = 6;
            this.lblWSPCBA.Text = "M/C綁定";
            // 
            // listboxLog
            // 
            this.listboxLog.Font = new System.Drawing.Font("微軟正黑體", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.listboxLog.FormattingEnabled = true;
            this.listboxLog.ItemHeight = 15;
            this.listboxLog.Location = new System.Drawing.Point(17, 339);
            this.listboxLog.Name = "listboxLog";
            this.listboxLog.ScrollAlwaysVisible = true;
            this.listboxLog.Size = new System.Drawing.Size(853, 364);
            this.listboxLog.TabIndex = 4;
            this.listboxLog.TabStop = false;
            // 
            // tabPage3
            // 
            this.tabPage3.Controls.Add(this.tableLayoutPanel2);
            this.tabPage3.Location = new System.Drawing.Point(4, 40);
            this.tabPage3.Name = "tabPage3";
            this.tabPage3.Size = new System.Drawing.Size(1063, 756);
            this.tabPage3.TabIndex = 2;
            this.tabPage3.Text = "各工站良率";
            this.tabPage3.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.CellBorderStyle = System.Windows.Forms.TableLayoutPanelCellBorderStyle.Single;
            this.tableLayoutPanel2.ColumnCount = 5;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 41.32713F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.64726F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 16.76368F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Controls.Add(this.label16, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.label15, 0, 2);
            this.tableLayoutPanel2.Controls.Add(this.label14, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.label11, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.lblYieldCountWS1, 4, 1);
            this.tableLayoutPanel2.Controls.Add(this.lblYieldCountWS2, 4, 2);
            this.tableLayoutPanel2.Controls.Add(this.label7, 4, 0);
            this.tableLayoutPanel2.Controls.Add(this.label9, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.label12, 2, 0);
            this.tableLayoutPanel2.Controls.Add(this.label13, 3, 0);
            this.tableLayoutPanel2.Controls.Add(this.label17, 0, 4);
            this.tableLayoutPanel2.Controls.Add(this.label18, 0, 5);
            this.tableLayoutPanel2.Controls.Add(this.label19, 0, 6);
            this.tableLayoutPanel2.Controls.Add(this.label20, 0, 7);
            this.tableLayoutPanel2.Controls.Add(this.label8, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.label10, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.lblOkCountWS1, 2, 2);
            this.tableLayoutPanel2.Controls.Add(this.lblOkCountWS2, 2, 1);
            this.tableLayoutPanel2.Controls.Add(this.lblNgCountWS1, 3, 2);
            this.tableLayoutPanel2.Controls.Add(this.lblNgCountWS2, 3, 1);
            this.tableLayoutPanel2.Controls.Add(this.label33, 1, 3);
            this.tableLayoutPanel2.Controls.Add(this.lblOkCountWS9, 2, 3);
            this.tableLayoutPanel2.Controls.Add(this.lblNgCountWS9, 3, 3);
            this.tableLayoutPanel2.Controls.Add(this.label35, 1, 4);
            this.tableLayoutPanel2.Controls.Add(this.lblOkCountWS11, 2, 4);
            this.tableLayoutPanel2.Controls.Add(this.lblNgCountWS11, 3, 4);
            this.tableLayoutPanel2.Controls.Add(this.lblYieldCountWS9, 4, 3);
            this.tableLayoutPanel2.Controls.Add(this.lblYieldCountWS11, 4, 4);
            this.tableLayoutPanel2.Controls.Add(this.label39, 1, 5);
            this.tableLayoutPanel2.Controls.Add(this.lblOkCountWS12, 2, 5);
            this.tableLayoutPanel2.Controls.Add(this.lblNgCountWS12, 3, 5);
            this.tableLayoutPanel2.Controls.Add(this.lblYieldCountWS12, 4, 5);
            this.tableLayoutPanel2.Controls.Add(this.label36, 1, 6);
            this.tableLayoutPanel2.Controls.Add(this.lblOkCountWS10, 2, 6);
            this.tableLayoutPanel2.Controls.Add(this.lblNgCountWS10, 3, 6);
            this.tableLayoutPanel2.Controls.Add(this.lblYieldCountWS10, 4, 6);
            this.tableLayoutPanel2.Controls.Add(this.label23, 0, 8);
            this.tableLayoutPanel2.Controls.Add(this.label24, 0, 10);
            this.tableLayoutPanel2.Controls.Add(this.label21, 0, 9);
            this.tableLayoutPanel2.Controls.Add(this.label22, 0, 11);
            this.tableLayoutPanel2.Controls.Add(this.label38, 0, 12);
            this.tableLayoutPanel2.Location = new System.Drawing.Point(15, 27);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 13;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle());
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(961, 420);
            this.tableLayoutPanel2.TabIndex = 15;
            // 
            // label16
            // 
            this.label16.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(37, 97);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(28, 31);
            this.label16.TabIndex = 17;
            this.label16.Text = "3";
            // 
            // label15
            // 
            this.label15.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(37, 65);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(28, 31);
            this.label15.TabIndex = 16;
            this.label15.Text = "2";
            // 
            // label14
            // 
            this.label14.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label14.AutoSize = true;
            this.label14.Location = new System.Drawing.Point(37, 33);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(28, 31);
            this.label14.TabIndex = 15;
            this.label14.Text = "1";
            // 
            // label11
            // 
            this.label11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label11.AutoSize = true;
            this.label11.Location = new System.Drawing.Point(7, 1);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(88, 31);
            this.label11.TabIndex = 14;
            this.label11.Text = "工站ID";
            // 
            // lblYieldCountWS1
            // 
            this.lblYieldCountWS1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblYieldCountWS1.AutoSize = true;
            this.lblYieldCountWS1.Location = new System.Drawing.Point(810, 33);
            this.lblYieldCountWS1.Name = "lblYieldCountWS1";
            this.lblYieldCountWS1.Size = new System.Drawing.Size(84, 31);
            this.lblYieldCountWS1.TabIndex = 13;
            this.lblYieldCountWS1.Text = "0.00%";
            // 
            // lblYieldCountWS2
            // 
            this.lblYieldCountWS2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblYieldCountWS2.AutoSize = true;
            this.lblYieldCountWS2.Location = new System.Drawing.Point(810, 65);
            this.lblYieldCountWS2.Name = "lblYieldCountWS2";
            this.lblYieldCountWS2.Size = new System.Drawing.Size(84, 31);
            this.lblYieldCountWS2.TabIndex = 9;
            this.lblYieldCountWS2.Text = "0.00%";
            // 
            // label7
            // 
            this.label7.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(802, 1);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(100, 31);
            this.label7.TabIndex = 8;
            this.label7.Text = "良率(%)";
            // 
            // label9
            // 
            this.label9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(224, 1);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(110, 31);
            this.label9.TabIndex = 0;
            this.label9.Text = "工站名稱";
            // 
            // label12
            // 
            this.label12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label12.AutoSize = true;
            this.label12.ForeColor = System.Drawing.Color.LimeGreen;
            this.label12.Location = new System.Drawing.Point(503, 1);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(50, 31);
            this.label12.TabIndex = 3;
            this.label12.Text = "OK";
            // 
            // label13
            // 
            this.label13.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label13.AutoSize = true;
            this.label13.ForeColor = System.Drawing.Color.Red;
            this.label13.Location = new System.Drawing.Point(645, 1);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(52, 31);
            this.label13.TabIndex = 4;
            this.label13.Text = "NG";
            // 
            // label17
            // 
            this.label17.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(37, 129);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(28, 31);
            this.label17.TabIndex = 18;
            this.label17.Text = "4";
            // 
            // label18
            // 
            this.label18.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label18.AutoSize = true;
            this.label18.Location = new System.Drawing.Point(37, 161);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(28, 31);
            this.label18.TabIndex = 19;
            this.label18.Text = "5";
            // 
            // label19
            // 
            this.label19.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label19.AutoSize = true;
            this.label19.Location = new System.Drawing.Point(37, 193);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(28, 31);
            this.label19.TabIndex = 20;
            this.label19.Text = "6";
            // 
            // label20
            // 
            this.label20.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label20.AutoSize = true;
            this.label20.Location = new System.Drawing.Point(37, 225);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(28, 31);
            this.label20.TabIndex = 21;
            this.label20.Text = "7";
            // 
            // label8
            // 
            this.label8.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(222, 65);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(113, 31);
            this.label8.TabIndex = 10;
            this.label8.Text = "M/C綁定";
            // 
            // label10
            // 
            this.label10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(226, 33);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(106, 31);
            this.label10.TabIndex = 1;
            this.label10.Text = "Cell分選";
            // 
            // lblOkCountWS1
            // 
            this.lblOkCountWS1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblOkCountWS1.AutoSize = true;
            this.lblOkCountWS1.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblOkCountWS1.Location = new System.Drawing.Point(514, 65);
            this.lblOkCountWS1.Name = "lblOkCountWS1";
            this.lblOkCountWS1.Size = new System.Drawing.Size(28, 31);
            this.lblOkCountWS1.TabIndex = 11;
            this.lblOkCountWS1.Text = "0";
            // 
            // lblOkCountWS2
            // 
            this.lblOkCountWS2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblOkCountWS2.AutoSize = true;
            this.lblOkCountWS2.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblOkCountWS2.Location = new System.Drawing.Point(514, 33);
            this.lblOkCountWS2.Name = "lblOkCountWS2";
            this.lblOkCountWS2.Size = new System.Drawing.Size(28, 31);
            this.lblOkCountWS2.TabIndex = 6;
            this.lblOkCountWS2.Text = "0";
            // 
            // lblNgCountWS1
            // 
            this.lblNgCountWS1.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblNgCountWS1.AutoSize = true;
            this.lblNgCountWS1.ForeColor = System.Drawing.Color.Red;
            this.lblNgCountWS1.Location = new System.Drawing.Point(657, 65);
            this.lblNgCountWS1.Name = "lblNgCountWS1";
            this.lblNgCountWS1.Size = new System.Drawing.Size(28, 31);
            this.lblNgCountWS1.TabIndex = 12;
            this.lblNgCountWS1.Text = "0";
            // 
            // lblNgCountWS2
            // 
            this.lblNgCountWS2.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblNgCountWS2.AutoSize = true;
            this.lblNgCountWS2.ForeColor = System.Drawing.Color.Red;
            this.lblNgCountWS2.Location = new System.Drawing.Point(657, 33);
            this.lblNgCountWS2.Name = "lblNgCountWS2";
            this.lblNgCountWS2.Size = new System.Drawing.Size(28, 31);
            this.lblNgCountWS2.TabIndex = 7;
            this.lblNgCountWS2.Text = "0";
            // 
            // label33
            // 
            this.label33.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label33.AutoSize = true;
            this.label33.Location = new System.Drawing.Point(224, 97);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(110, 31);
            this.label33.TabIndex = 34;
            this.label33.Text = "鋁排焊後";
            // 
            // lblOkCountWS9
            // 
            this.lblOkCountWS9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblOkCountWS9.AutoSize = true;
            this.lblOkCountWS9.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblOkCountWS9.Location = new System.Drawing.Point(514, 97);
            this.lblOkCountWS9.Name = "lblOkCountWS9";
            this.lblOkCountWS9.Size = new System.Drawing.Size(28, 31);
            this.lblOkCountWS9.TabIndex = 50;
            this.lblOkCountWS9.Text = "0";
            // 
            // lblNgCountWS9
            // 
            this.lblNgCountWS9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblNgCountWS9.AutoSize = true;
            this.lblNgCountWS9.ForeColor = System.Drawing.Color.Red;
            this.lblNgCountWS9.Location = new System.Drawing.Point(657, 97);
            this.lblNgCountWS9.Name = "lblNgCountWS9";
            this.lblNgCountWS9.Size = new System.Drawing.Size(28, 31);
            this.lblNgCountWS9.TabIndex = 51;
            this.lblNgCountWS9.Text = "0";
            // 
            // label35
            // 
            this.label35.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label35.AutoSize = true;
            this.label35.Location = new System.Drawing.Point(212, 129);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(134, 31);
            this.label35.TabIndex = 36;
            this.label35.Text = "大小板綁定";
            // 
            // lblOkCountWS11
            // 
            this.lblOkCountWS11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblOkCountWS11.AutoSize = true;
            this.lblOkCountWS11.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblOkCountWS11.Location = new System.Drawing.Point(514, 129);
            this.lblOkCountWS11.Name = "lblOkCountWS11";
            this.lblOkCountWS11.Size = new System.Drawing.Size(28, 31);
            this.lblOkCountWS11.TabIndex = 53;
            this.lblOkCountWS11.Text = "0";
            // 
            // lblNgCountWS11
            // 
            this.lblNgCountWS11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblNgCountWS11.AutoSize = true;
            this.lblNgCountWS11.ForeColor = System.Drawing.Color.Red;
            this.lblNgCountWS11.Location = new System.Drawing.Point(657, 129);
            this.lblNgCountWS11.Name = "lblNgCountWS11";
            this.lblNgCountWS11.Size = new System.Drawing.Size(28, 31);
            this.lblNgCountWS11.TabIndex = 54;
            this.lblNgCountWS11.Text = "0";
            // 
            // lblYieldCountWS9
            // 
            this.lblYieldCountWS9.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblYieldCountWS9.AutoSize = true;
            this.lblYieldCountWS9.Location = new System.Drawing.Point(810, 97);
            this.lblYieldCountWS9.Name = "lblYieldCountWS9";
            this.lblYieldCountWS9.Size = new System.Drawing.Size(84, 31);
            this.lblYieldCountWS9.TabIndex = 52;
            this.lblYieldCountWS9.Text = "0.00%";
            // 
            // lblYieldCountWS11
            // 
            this.lblYieldCountWS11.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblYieldCountWS11.AutoSize = true;
            this.lblYieldCountWS11.Location = new System.Drawing.Point(810, 129);
            this.lblYieldCountWS11.Name = "lblYieldCountWS11";
            this.lblYieldCountWS11.Size = new System.Drawing.Size(84, 31);
            this.lblYieldCountWS11.TabIndex = 55;
            this.lblYieldCountWS11.Text = "0.00%";
            // 
            // label39
            // 
            this.label39.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label39.AutoSize = true;
            this.label39.Location = new System.Drawing.Point(216, 161);
            this.label39.Name = "label39";
            this.label39.Size = new System.Drawing.Size(125, 31);
            this.label39.TabIndex = 66;
            this.label39.Text = "PCBA焊後";
            // 
            // lblOkCountWS12
            // 
            this.lblOkCountWS12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblOkCountWS12.AutoSize = true;
            this.lblOkCountWS12.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblOkCountWS12.Location = new System.Drawing.Point(514, 161);
            this.lblOkCountWS12.Name = "lblOkCountWS12";
            this.lblOkCountWS12.Size = new System.Drawing.Size(28, 31);
            this.lblOkCountWS12.TabIndex = 67;
            this.lblOkCountWS12.Text = "0";
            // 
            // lblNgCountWS12
            // 
            this.lblNgCountWS12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblNgCountWS12.AutoSize = true;
            this.lblNgCountWS12.ForeColor = System.Drawing.Color.Red;
            this.lblNgCountWS12.Location = new System.Drawing.Point(657, 161);
            this.lblNgCountWS12.Name = "lblNgCountWS12";
            this.lblNgCountWS12.Size = new System.Drawing.Size(28, 31);
            this.lblNgCountWS12.TabIndex = 68;
            this.lblNgCountWS12.Text = "0";
            // 
            // lblYieldCountWS12
            // 
            this.lblYieldCountWS12.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblYieldCountWS12.AutoSize = true;
            this.lblYieldCountWS12.Location = new System.Drawing.Point(810, 161);
            this.lblYieldCountWS12.Name = "lblYieldCountWS12";
            this.lblYieldCountWS12.Size = new System.Drawing.Size(84, 31);
            this.lblYieldCountWS12.TabIndex = 69;
            this.lblYieldCountWS12.Text = "0.00%";
            // 
            // label36
            // 
            this.label36.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label36.AutoSize = true;
            this.label36.Location = new System.Drawing.Point(216, 193);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(126, 31);
            this.label36.TabIndex = 37;
            this.label36.Text = "PACK組裝";
            // 
            // lblOkCountWS10
            // 
            this.lblOkCountWS10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblOkCountWS10.AutoSize = true;
            this.lblOkCountWS10.ForeColor = System.Drawing.Color.LimeGreen;
            this.lblOkCountWS10.Location = new System.Drawing.Point(514, 193);
            this.lblOkCountWS10.Name = "lblOkCountWS10";
            this.lblOkCountWS10.Size = new System.Drawing.Size(28, 31);
            this.lblOkCountWS10.TabIndex = 59;
            this.lblOkCountWS10.Text = "0";
            // 
            // lblNgCountWS10
            // 
            this.lblNgCountWS10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblNgCountWS10.AutoSize = true;
            this.lblNgCountWS10.ForeColor = System.Drawing.Color.Red;
            this.lblNgCountWS10.Location = new System.Drawing.Point(657, 193);
            this.lblNgCountWS10.Name = "lblNgCountWS10";
            this.lblNgCountWS10.Size = new System.Drawing.Size(28, 31);
            this.lblNgCountWS10.TabIndex = 60;
            this.lblNgCountWS10.Text = "0";
            // 
            // lblYieldCountWS10
            // 
            this.lblYieldCountWS10.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.lblYieldCountWS10.AutoSize = true;
            this.lblYieldCountWS10.Location = new System.Drawing.Point(810, 193);
            this.lblYieldCountWS10.Name = "lblYieldCountWS10";
            this.lblYieldCountWS10.Size = new System.Drawing.Size(84, 31);
            this.lblYieldCountWS10.TabIndex = 61;
            this.lblYieldCountWS10.Text = "0.00%";
            // 
            // label23
            // 
            this.label23.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label23.AutoSize = true;
            this.label23.Location = new System.Drawing.Point(37, 257);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(28, 31);
            this.label23.TabIndex = 24;
            this.label23.Text = "8";
            // 
            // label24
            // 
            this.label24.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label24.AutoSize = true;
            this.label24.Location = new System.Drawing.Point(30, 321);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(42, 31);
            this.label24.TabIndex = 25;
            this.label24.Text = "10";
            // 
            // label21
            // 
            this.label21.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label21.AutoSize = true;
            this.label21.Location = new System.Drawing.Point(37, 289);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(28, 31);
            this.label21.TabIndex = 22;
            this.label21.Text = "9";
            // 
            // label22
            // 
            this.label22.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label22.AutoSize = true;
            this.label22.Location = new System.Drawing.Point(30, 353);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(42, 31);
            this.label22.TabIndex = 23;
            this.label22.Text = "11";
            // 
            // label38
            // 
            this.label38.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.label38.AutoSize = true;
            this.label38.Location = new System.Drawing.Point(30, 386);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(42, 31);
            this.label38.TabIndex = 65;
            this.label38.Text = "12";
            // 
            // tabPage2
            // 
            this.tabPage2.Controls.Add(this.virtualKeyboard1);
            this.tabPage2.Controls.Add(this.btnSetWorkOrder);
            this.tabPage2.Controls.Add(this.lblWorkOderNum);
            this.tabPage2.Controls.Add(this.txtSetWorkOrder);
            this.tabPage2.Location = new System.Drawing.Point(4, 40);
            this.tabPage2.Name = "tabPage2";
            this.tabPage2.Padding = new System.Windows.Forms.Padding(3);
            this.tabPage2.Size = new System.Drawing.Size(1063, 756);
            this.tabPage2.TabIndex = 1;
            this.tabPage2.Text = "系統設定";
            this.tabPage2.UseVisualStyleBackColor = true;
            // 
            // virtualKeyboard1
            // 
            this.virtualKeyboard1.Location = new System.Drawing.Point(41, 98);
            this.virtualKeyboard1.Margin = new System.Windows.Forms.Padding(8);
            this.virtualKeyboard1.Name = "virtualKeyboard1";
            this.virtualKeyboard1.Size = new System.Drawing.Size(1183, 365);
            this.virtualKeyboard1.TabIndex = 3;
            this.virtualKeyboard1.TargetControl = null;
            // 
            // btnSetWorkOrder
            // 
            this.btnSetWorkOrder.Location = new System.Drawing.Point(665, 33);
            this.btnSetWorkOrder.Name = "btnSetWorkOrder";
            this.btnSetWorkOrder.Size = new System.Drawing.Size(102, 40);
            this.btnSetWorkOrder.TabIndex = 2;
            this.btnSetWorkOrder.Text = "更新";
            this.btnSetWorkOrder.UseVisualStyleBackColor = true;
            this.btnSetWorkOrder.Click += new System.EventHandler(this.btnSetWorkOrder_Click);
            // 
            // lblWorkOderNum
            // 
            this.lblWorkOderNum.AutoSize = true;
            this.lblWorkOderNum.Location = new System.Drawing.Point(35, 36);
            this.lblWorkOderNum.Name = "lblWorkOderNum";
            this.lblWorkOderNum.Size = new System.Drawing.Size(110, 31);
            this.lblWorkOderNum.TabIndex = 1;
            this.lblWorkOderNum.Text = "工單號碼";
            // 
            // txtSetWorkOrder
            // 
            this.txtSetWorkOrder.Location = new System.Drawing.Point(151, 33);
            this.txtSetWorkOrder.Name = "txtSetWorkOrder";
            this.txtSetWorkOrder.Size = new System.Drawing.Size(491, 39);
            this.txtSetWorkOrder.TabIndex = 0;
            this.txtSetWorkOrder.Text = "WorkOrder";
            this.txtSetWorkOrder.TextChanged += new System.EventHandler(this.txtSetWorkOrder_TextChanged);
            // 
            // update_production_status
            // 
            this.update_production_status.Enabled = true;
            this.update_production_status.Interval = 5000;
            this.update_production_status.Tick += new System.EventHandler(this.update_production_status_Tick);
            // 
            // lblDatetime
            // 
            this.lblDatetime.AutoSize = true;
            this.lblDatetime.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblDatetime.Location = new System.Drawing.Point(13, 835);
            this.lblDatetime.Name = "lblDatetime";
            this.lblDatetime.Size = new System.Drawing.Size(81, 17);
            this.lblDatetime.TabIndex = 17;
            this.lblDatetime.Text = "lblDatetime";
            // 
            // hbWorker
            // 
            this.hbWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(this.hbWorker_DoWork);
            // 
            // lblHeartBeat
            // 
            this.lblHeartBeat.AutoSize = true;
            this.lblHeartBeat.Font = new System.Drawing.Font("微軟正黑體", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.lblHeartBeat.Location = new System.Drawing.Point(1150, 835);
            this.lblHeartBeat.Name = "lblHeartBeat";
            this.lblHeartBeat.Size = new System.Drawing.Size(83, 17);
            this.lblHeartBeat.TabIndex = 18;
            this.lblHeartBeat.Text = "HeartBeat: 0";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1110, 861);
            this.Controls.Add(this.lblHeartBeat);
            this.Controls.Add(this.lblDatetime);
            this.Controls.Add(this.tabControl1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "RMO01 ShopFloor LocalController V1.1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControl1.ResumeLayout(false);
            this.tabPage1.ResumeLayout(false);
            this.materialCard12.ResumeLayout(false);
            this.materialCard12.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSPackModule)).EndInit();
            this.materialCard11.ResumeLayout(false);
            this.materialCard11.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSNg)).EndInit();
            this.materialCard10.ResumeLayout(false);
            this.materialCard10.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSPcbaCellIR)).EndInit();
            this.materialCard9.ResumeLayout(false);
            this.materialCard9.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSModulePcba)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.tableLayoutPanel1.PerformLayout();
            this.materialCard7.ResumeLayout(false);
            this.materialCard7.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSModuleCellIR)).EndInit();
            this.materialCard2.ResumeLayout(false);
            this.materialCard2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSCell)).EndInit();
            this.materialCard1.ResumeLayout(false);
            this.materialCard1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pbWSModuleCell)).EndInit();
            this.tabPage3.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel2.PerformLayout();
            this.tabPage2.ResumeLayout(false);
            this.tabPage2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Timer update_ui;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.Label lblWorkOderNum;
        private System.Windows.Forms.TextBox txtSetWorkOrder;
        private System.Windows.Forms.Button btnSetWorkOrder;
        private System.Windows.Forms.Timer update_production_status;
        private System.Windows.Forms.Label lblDatetime;
        private System.Windows.Forms.TabPage tabPage3;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label lblOkCountWS2;
        private System.Windows.Forms.Label lblNgCountWS2;
        private System.Windows.Forms.Label lblYieldCountWS2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lblYieldCountWS1;
        private System.Windows.Forms.Label lblNgCountWS1;
        private System.Windows.Forms.Label lblOkCountWS1;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label lblYieldCountWS10;
        private System.Windows.Forms.Label lblNgCountWS10;
        private System.Windows.Forms.Label lblOkCountWS10;
        private System.Windows.Forms.Label lblYieldCountWS11;
        private System.Windows.Forms.Label lblNgCountWS11;
        private System.Windows.Forms.Label lblOkCountWS11;
        private System.Windows.Forms.Label lblYieldCountWS9;
        private System.Windows.Forms.Label lblNgCountWS9;
        private System.Windows.Forms.Label lblOkCountWS9;
        private VirtualKeyboard virtualKeyboard1;
        private System.ComponentModel.BackgroundWorker hbWorker;
        private System.Windows.Forms.Label lblHeartBeat;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Label lblYieldCountWS12;
        private System.Windows.Forms.Label lblNgCountWS12;
        private System.Windows.Forms.Label lblOkCountWS12;
        private System.Windows.Forms.TabPage tabPage1;
        private MaterialSkin.Controls.MaterialCard materialCard12;
        private System.Windows.Forms.PictureBox pbWSPackModule;
        private System.Windows.Forms.Label lblWSPallet;
        private MaterialSkin.Controls.MaterialCard materialCard11;
        private System.Windows.Forms.PictureBox pbWSNg;
        private System.Windows.Forms.Label lblWSNg;
        private MaterialSkin.Controls.MaterialCard materialCard10;
        private System.Windows.Forms.PictureBox pbWSPcbaCellIR;
        private System.Windows.Forms.Label lblWSConnectorInspect;
        private MaterialSkin.Controls.MaterialCard materialCard9;
        private System.Windows.Forms.PictureBox pbWSModulePcba;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtShowWorkOrder;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label lblCountWIP;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label lblCountNG;
        private System.Windows.Forms.Label lblCountOK;
        private MaterialSkin.Controls.MaterialCard materialCard7;
        private System.Windows.Forms.PictureBox pbWSModuleCellIR;
        private System.Windows.Forms.Label lblWSGP12;
        private System.Windows.Forms.Button button1;
        private MaterialSkin.Controls.MaterialCard materialCard2;
        private System.Windows.Forms.PictureBox pbWSCell;
        private System.Windows.Forms.Label lblWSCell;
        private System.Windows.Forms.Button button2;
        private MaterialSkin.Controls.MaterialCard materialCard1;
        private System.Windows.Forms.PictureBox pbWSModuleCell;
        private System.Windows.Forms.Label lblWSPCBA;
        private System.Windows.Forms.ListBox listboxLog;
    }
}

