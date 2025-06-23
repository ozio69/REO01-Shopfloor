
namespace APITester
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
            this.btnSubmit = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.txtApiUrl = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtCsvPath = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtWorkStationId = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtTableSchema = new System.Windows.Forms.TextBox();
            this.txtLog = new System.Windows.Forms.ListBox();
            this.btnParse = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnSubmit
            // 
            this.btnSubmit.Location = new System.Drawing.Point(401, 167);
            this.btnSubmit.Name = "btnSubmit";
            this.btnSubmit.Size = new System.Drawing.Size(75, 23);
            this.btnSubmit.TabIndex = 0;
            this.btnSubmit.Text = "Submit";
            this.btnSubmit.UseVisualStyleBackColor = true;
            this.btnSubmit.Click += new System.EventHandler(this.btnSubmit_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(49, 51);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(52, 12);
            this.label1.TabIndex = 1;
            this.label1.Text = "API URL:";
            // 
            // txtApiUrl
            // 
            this.txtApiUrl.Location = new System.Drawing.Point(107, 48);
            this.txtApiUrl.Name = "txtApiUrl";
            this.txtApiUrl.Size = new System.Drawing.Size(598, 22);
            this.txtApiUrl.TabIndex = 2;
            this.txtApiUrl.Text = "http://192.168.20.24:8800/api/importOCV";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(49, 97);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 12);
            this.label2.TabIndex = 3;
            this.label2.Text = "CSV Path:";
            // 
            // txtCsvPath
            // 
            this.txtCsvPath.Location = new System.Drawing.Point(107, 94);
            this.txtCsvPath.Name = "txtCsvPath";
            this.txtCsvPath.Size = new System.Drawing.Size(598, 22);
            this.txtCsvPath.TabIndex = 4;
            this.txtCsvPath.Text = "E:\\docs\\etica\\FIA01\\FIA01_設備IO資料\\BC243038数据.xlsx";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(49, 148);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(82, 12);
            this.label3.TabIndex = 5;
            this.label3.Text = "WorkStation ID:";
            // 
            // txtWorkStationId
            // 
            this.txtWorkStationId.Location = new System.Drawing.Point(51, 169);
            this.txtWorkStationId.Name = "txtWorkStationId";
            this.txtWorkStationId.Size = new System.Drawing.Size(80, 22);
            this.txtWorkStationId.TabIndex = 6;
            this.txtWorkStationId.Text = "1";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(167, 148);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 12);
            this.label4.TabIndex = 7;
            this.label4.Text = "TableSchema:";
            // 
            // txtTableSchema
            // 
            this.txtTableSchema.Location = new System.Drawing.Point(169, 169);
            this.txtTableSchema.Name = "txtTableSchema";
            this.txtTableSchema.Size = new System.Drawing.Size(80, 22);
            this.txtTableSchema.TabIndex = 8;
            this.txtTableSchema.Text = "1";
            // 
            // txtLog
            // 
            this.txtLog.FormattingEnabled = true;
            this.txtLog.ItemHeight = 12;
            this.txtLog.Location = new System.Drawing.Point(51, 208);
            this.txtLog.Name = "txtLog";
            this.txtLog.Size = new System.Drawing.Size(654, 220);
            this.txtLog.TabIndex = 9;
            // 
            // btnParse
            // 
            this.btnParse.Location = new System.Drawing.Point(287, 167);
            this.btnParse.Name = "btnParse";
            this.btnParse.Size = new System.Drawing.Size(75, 23);
            this.btnParse.TabIndex = 10;
            this.btnParse.Text = "Parse";
            this.btnParse.UseVisualStyleBackColor = true;
            this.btnParse.Click += new System.EventHandler(this.btnParse_Click);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(507, 167);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(75, 23);
            this.button1.TabIndex = 11;
            this.button1.Text = "OCV Test";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1056, 444);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.btnParse);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.txtTableSchema);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.txtWorkStationId);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.txtCsvPath);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.txtApiUrl);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.btnSubmit);
            this.Name = "Form1";
            this.Text = "FIA01_API_Tester";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnSubmit;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtApiUrl;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtCsvPath;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtWorkStationId;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtTableSchema;
        private System.Windows.Forms.ListBox txtLog;
        private System.Windows.Forms.Button btnParse;
        private System.Windows.Forms.Button button1;
    }
}

