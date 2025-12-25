namespace StockServer
{
    partial class ServerForm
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
            this.lbClients = new System.Windows.Forms.ListBox();
            this.txtLog = new System.Windows.Forms.TextBox();
            this.txtBroadcast = new System.Windows.Forms.TextBox();
            this.btnBroadcast = new System.Windows.Forms.Button();
            this.lblClients = new System.Windows.Forms.Label();
            this.lblLog = new System.Windows.Forms.Label();
            this.grpBroadcast = new System.Windows.Forms.GroupBox();
            this.btnStart = new System.Windows.Forms.Button();
            this.grpBroadcast.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbClients
            // 
            this.lbClients.FormattingEnabled = true;
            this.lbClients.ItemHeight = 20;
            this.lbClients.Location = new System.Drawing.Point(15, 80);
            this.lbClients.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.lbClients.Name = "lbClients";
            this.lbClients.Size = new System.Drawing.Size(256, 324);
            this.lbClients.TabIndex = 0;
            // 
            // txtLog
            // 
            this.txtLog.Location = new System.Drawing.Point(296, 36);
            this.txtLog.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(439, 368);
            this.txtLog.TabIndex = 1;
            // 
            // txtBroadcast
            // 
            this.txtBroadcast.Location = new System.Drawing.Point(8, 29);
            this.txtBroadcast.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtBroadcast.Name = "txtBroadcast";
            this.txtBroadcast.Size = new System.Drawing.Size(565, 26);
            this.txtBroadcast.TabIndex = 0;
            // 
            // btnBroadcast
            // 
            this.btnBroadcast.Location = new System.Drawing.Point(581, 28);
            this.btnBroadcast.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnBroadcast.Name = "btnBroadcast";
            this.btnBroadcast.Size = new System.Drawing.Size(131, 33);
            this.btnBroadcast.TabIndex = 1;
            this.btnBroadcast.Text = "Gửi thông báo";
            this.btnBroadcast.UseVisualStyleBackColor = true;
            this.btnBroadcast.Click += new System.EventHandler(this.btnBroadcast_Click);
            // 
            // lblClients
            // 
            this.lblClients.AutoSize = true;
            this.lblClients.Location = new System.Drawing.Point(15, 56);
            this.lblClients.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblClients.Name = "lblClients";
            this.lblClients.Size = new System.Drawing.Size(143, 20);
            this.lblClients.TabIndex = 3;
            this.lblClients.Text = "Connected Clients:";
            // 
            // lblLog
            // 
            this.lblLog.AutoSize = true;
            this.lblLog.Location = new System.Drawing.Point(296, 12);
            this.lblLog.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblLog.Name = "lblLog";
            this.lblLog.Size = new System.Drawing.Size(97, 20);
            this.lblLog.TabIndex = 4;
            this.lblLog.Text = "System Log:";
            // 
            // grpBroadcast
            // 
            this.grpBroadcast.Controls.Add(this.btnBroadcast);
            this.grpBroadcast.Controls.Add(this.txtBroadcast);
            this.grpBroadcast.Location = new System.Drawing.Point(15, 413);
            this.grpBroadcast.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBroadcast.Name = "grpBroadcast";
            this.grpBroadcast.Padding = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.grpBroadcast.Size = new System.Drawing.Size(720, 80);
            this.grpBroadcast.TabIndex = 2;
            this.grpBroadcast.TabStop = false;
            this.grpBroadcast.Text = "Broadcast Message";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(15, 16);
            this.btnStart.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(129, 31);
            this.btnStart.TabIndex = 5;
            this.btnStart.Text = "Start Server";
            this.btnStart.UseVisualStyleBackColor = true;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // ServerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(751, 508);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblLog);
            this.Controls.Add(this.lblClients);
            this.Controls.Add(this.grpBroadcast);
            this.Controls.Add(this.txtLog);
            this.Controls.Add(this.lbClients);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "ServerForm";
            this.Text = "Server Gateway";
            this.grpBroadcast.ResumeLayout(false);
            this.grpBroadcast.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ListBox lbClients;
        private System.Windows.Forms.TextBox txtLog;
        private System.Windows.Forms.GroupBox grpBroadcast;
        private System.Windows.Forms.TextBox txtBroadcast;
        private System.Windows.Forms.Button btnBroadcast;
        private System.Windows.Forms.Label lblClients;
        private System.Windows.Forms.Label lblLog;
        private System.Windows.Forms.Button btnStart;
    }
}