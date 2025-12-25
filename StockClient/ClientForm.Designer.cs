namespace StockClient
{
    partial class ClientForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl = new System.Windows.Forms.TabControl();
            this.tabTrade = new System.Windows.Forms.TabPage();
            this.dgvStocks = new System.Windows.Forms.DataGridView();
            this.panelControl = new System.Windows.Forms.Panel();
            this.btnEmail = new System.Windows.Forms.Button();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.btnFetch = new System.Windows.Forms.Button();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.numSize = new System.Windows.Forms.NumericUpDown();
            this.lblSize = new System.Windows.Forms.Label();
            this.btnConnect = new System.Windows.Forms.Button();
            this.tabNoti = new System.Windows.Forms.TabPage();
            this.lbNoti = new System.Windows.Forms.ListBox();
            this.tabControl.SuspendLayout();
            this.tabTrade.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvStocks)).BeginInit();
            this.panelControl.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).BeginInit();
            this.tabNoti.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.tabTrade);
            this.tabControl.Controls.Add(this.tabNoti);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1008, 615);
            this.tabControl.TabIndex = 0;
            // 
            // tabTrade
            // 
            this.tabTrade.Controls.Add(this.dgvStocks);
            this.tabTrade.Controls.Add(this.panelControl);
            this.tabTrade.Location = new System.Drawing.Point(4, 29);
            this.tabTrade.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabTrade.Name = "tabTrade";
            this.tabTrade.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabTrade.Size = new System.Drawing.Size(1000, 582);
            this.tabTrade.TabIndex = 0;
            this.tabTrade.Text = "Thống kê giao dịch";
            this.tabTrade.UseVisualStyleBackColor = true;
            // 
            // dgvStocks
            // 
            this.dgvStocks.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvStocks.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvStocks.Location = new System.Drawing.Point(4, 111);
            this.dgvStocks.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvStocks.Name = "dgvStocks";
            this.dgvStocks.RowHeadersWidth = 62;
            this.dgvStocks.RowTemplate.Height = 25;
            this.dgvStocks.Size = new System.Drawing.Size(992, 467);
            this.dgvStocks.TabIndex = 1;
            // 
            // panelControl
            // 
            this.panelControl.Controls.Add(this.btnEmail);
            this.panelControl.Controls.Add(this.txtEmail);
            this.panelControl.Controls.Add(this.lblEmail);
            this.panelControl.Controls.Add(this.btnFetch);
            this.panelControl.Controls.Add(this.dtpDate);
            this.panelControl.Controls.Add(this.lblDate);
            this.panelControl.Controls.Add(this.numSize);
            this.panelControl.Controls.Add(this.lblSize);
            this.panelControl.Controls.Add(this.btnConnect);
            this.panelControl.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelControl.Location = new System.Drawing.Point(4, 4);
            this.panelControl.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.panelControl.Name = "panelControl";
            this.panelControl.Size = new System.Drawing.Size(992, 107);
            this.panelControl.TabIndex = 0;
            // 
            // btnEmail
            // 
            this.btnEmail.Location = new System.Drawing.Point(489, 60);
            this.btnEmail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnEmail.Name = "btnEmail";
            this.btnEmail.Size = new System.Drawing.Size(154, 31);
            this.btnEmail.TabIndex = 8;
            this.btnEmail.Text = "Xuất & Gửi Email";
            this.btnEmail.UseVisualStyleBackColor = true;
            this.btnEmail.Click += new System.EventHandler(this.btnEmail_Click);
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(211, 60);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(256, 26);
            this.txtEmail.TabIndex = 7;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(150, 65);
            this.lblEmail.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(52, 20);
            this.lblEmail.TabIndex = 6;
            this.lblEmail.Text = "Email:";
            // 
            // btnFetch
            // 
            this.btnFetch.Location = new System.Drawing.Point(643, 15);
            this.btnFetch.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnFetch.Name = "btnFetch";
            this.btnFetch.Size = new System.Drawing.Size(96, 31);
            this.btnFetch.TabIndex = 5;
            this.btnFetch.Text = "Tìm kiếm";
            this.btnFetch.UseVisualStyleBackColor = true;
            this.btnFetch.Click += new System.EventHandler(this.btnFetch_Click);
            // 
            // dtpDate
            // 
            this.dtpDate.CustomFormat = "yyyy-MM-dd";
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpDate.Location = new System.Drawing.Point(489, 15);
            this.dtpDate.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(127, 26);
            this.dtpDate.TabIndex = 4;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(437, 20);
            this.lblDate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(48, 20);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "Date:";
            // 
            // numSize
            // 
            this.numSize.Location = new System.Drawing.Point(334, 15);
            this.numSize.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.numSize.Name = "numSize";
            this.numSize.Size = new System.Drawing.Size(77, 26);
            this.numSize.TabIndex = 2;
            this.numSize.Value = new decimal(new int[] {
            10,
            0,
            0,
            0});
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Location = new System.Drawing.Point(283, 20);
            this.lblSize.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(44, 20);
            this.lblSize.TabIndex = 1;
            this.lblSize.Text = "Size:";
            // 
            // btnConnect
            // 
            this.btnConnect.Location = new System.Drawing.Point(13, 13);
            this.btnConnect.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnConnect.Name = "btnConnect";
            this.btnConnect.Size = new System.Drawing.Size(129, 53);
            this.btnConnect.TabIndex = 0;
            this.btnConnect.Text = "CONNECT";
            this.btnConnect.UseVisualStyleBackColor = true;
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);
            // 
            // tabNoti
            // 
            this.tabNoti.Controls.Add(this.lbNoti);
            this.tabNoti.Location = new System.Drawing.Point(4, 29);
            this.tabNoti.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabNoti.Name = "tabNoti";
            this.tabNoti.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.tabNoti.Size = new System.Drawing.Size(1000, 582);
            this.tabNoti.TabIndex = 1;
            this.tabNoti.Text = "Thông báo hệ thống";
            this.tabNoti.UseVisualStyleBackColor = true;
            // 
            // lbNoti
            // 
            this.lbNoti.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lbNoti.Font = new System.Drawing.Font("Consolas", 11.25F);
            this.lbNoti.FormattingEnabled = true;
            this.lbNoti.ItemHeight = 27;
            this.lbNoti.Location = new System.Drawing.Point(4, 4);
            this.lbNoti.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lbNoti.Name = "lbNoti";
            this.lbNoti.Size = new System.Drawing.Size(992, 574);
            this.lbNoti.TabIndex = 0;
            // 
            // ClientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1008, 615);
            this.Controls.Add(this.tabControl);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ClientForm";
            this.Text = "Trading Terminal";
            this.tabControl.ResumeLayout(false);
            this.tabTrade.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvStocks)).EndInit();
            this.panelControl.ResumeLayout(false);
            this.panelControl.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSize)).EndInit();
            this.tabNoti.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControl;
        private System.Windows.Forms.TabPage tabTrade;
        private System.Windows.Forms.TabPage tabNoti;
        private System.Windows.Forms.Panel panelControl;
        private System.Windows.Forms.DataGridView dgvStocks;
        private System.Windows.Forms.ListBox lbNoti;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.NumericUpDown numSize;
        private System.Windows.Forms.Label lblSize;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Button btnFetch;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Button btnEmail;
    }
}