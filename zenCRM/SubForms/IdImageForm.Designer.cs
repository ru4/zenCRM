namespace zenCRM
{
    partial class IdImageForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.imageList1 = new System.Windows.Forms.ImageList(this.components);
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.buttonBrowse = new System.Windows.Forms.Button();
            this.buttonScan = new System.Windows.Forms.Button();
            this.statusBar = new zenCRM.Controls.StatusBar();
            this.flowLayoutPanel3 = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.cIdNo = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cIdType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.cIdDateIssue = new System.Windows.Forms.MaskedTextBox();
            this.cIdDateExp = new System.Windows.Forms.MaskedTextBox();
            this.flowLayoutPanel2.SuspendLayout();
            this.flowLayoutPanel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // imageList1
            // 
            this.imageList1.ColorDepth = System.Windows.Forms.ColorDepth.Depth8Bit;
            this.imageList1.ImageSize = new System.Drawing.Size(16, 16);
            this.imageList1.TransparentColor = System.Drawing.Color.Transparent;
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.flowLayoutPanel2.Controls.Add(this.buttonBrowse);
            this.flowLayoutPanel2.Controls.Add(this.buttonScan);
            this.flowLayoutPanel2.Controls.Add(this.statusBar);
            this.flowLayoutPanel2.Location = new System.Drawing.Point(0, 378);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(427, 72);
            this.flowLayoutPanel2.TabIndex = 2;
            // 
            // buttonBrowse
            // 
            this.buttonBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(239)))));
            this.buttonBrowse.FlatAppearance.BorderSize = 0;
            this.buttonBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonBrowse.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.buttonBrowse.ForeColor = System.Drawing.Color.White;
            this.buttonBrowse.Location = new System.Drawing.Point(321, 3);
            this.buttonBrowse.Name = "buttonBrowse";
            this.buttonBrowse.Size = new System.Drawing.Size(103, 28);
            this.buttonBrowse.TabIndex = 6;
            this.buttonBrowse.Text = "رفع صورة";
            this.buttonBrowse.UseVisualStyleBackColor = false;
            this.buttonBrowse.Click += new System.EventHandler(this.ButtonBrowse_Click);
            // 
            // buttonScan
            // 
            this.buttonScan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(239)))));
            this.buttonScan.FlatAppearance.BorderSize = 0;
            this.buttonScan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.buttonScan.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.buttonScan.ForeColor = System.Drawing.Color.White;
            this.buttonScan.Location = new System.Drawing.Point(212, 3);
            this.buttonScan.Name = "buttonScan";
            this.buttonScan.Size = new System.Drawing.Size(103, 28);
            this.buttonScan.TabIndex = 5;
            this.buttonScan.Text = "تصوير ضوئي";
            this.buttonScan.UseVisualStyleBackColor = false;
            this.buttonScan.Click += new System.EventHandler(this.buttonScan_Click);
            // 
            // statusBar
            // 
            this.statusBar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusBar.Location = new System.Drawing.Point(10, 34);
            this.statusBar.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.statusBar.Message = "اشعارات";
            this.statusBar.MessageType = false;
            this.statusBar.Name = "statusBar";
            this.statusBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusBar.Size = new System.Drawing.Size(414, 37);
            this.statusBar.StatusBarBackColor = System.Drawing.SystemColors.Control;
            this.statusBar.StatusBarForeColor = System.Drawing.SystemColors.ControlText;
            this.statusBar.TabIndex = 11;
            // 
            // flowLayoutPanel3
            // 
            this.flowLayoutPanel3.Controls.Add(this.label1);
            this.flowLayoutPanel3.Controls.Add(this.cIdNo);
            this.flowLayoutPanel3.Controls.Add(this.label2);
            this.flowLayoutPanel3.Controls.Add(this.cIdType);
            this.flowLayoutPanel3.Controls.Add(this.label3);
            this.flowLayoutPanel3.Controls.Add(this.cIdDateIssue);
            this.flowLayoutPanel3.Controls.Add(this.label4);
            this.flowLayoutPanel3.Controls.Add(this.cIdDateExp);
            this.flowLayoutPanel3.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel3.Name = "flowLayoutPanel3";
            this.flowLayoutPanel3.Padding = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.flowLayoutPanel3.Size = new System.Drawing.Size(427, 294);
            this.flowLayoutPanel3.TabIndex = 3;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(355, 10);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 19);
            this.label1.TabIndex = 17;
            this.label1.Text = "رقم الهوية";
            // 
            // cIdNo
            // 
            this.cIdNo.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cIdNo.Location = new System.Drawing.Point(10, 32);
            this.cIdNo.Margin = new System.Windows.Forms.Padding(5, 3, 3, 3);
            this.cIdNo.Name = "cIdNo";
            this.cIdNo.Size = new System.Drawing.Size(412, 34);
            this.cIdNo.TabIndex = 18;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(355, 72);
            this.label2.Margin = new System.Windows.Forms.Padding(3, 3, 3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 19);
            this.label2.TabIndex = 19;
            this.label2.Text = "نوع الهوية";
            // 
            // cIdType
            // 
            this.cIdType.BackColor = System.Drawing.Color.White;
            this.cIdType.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cIdType.FormattingEnabled = true;
            this.cIdType.Location = new System.Drawing.Point(10, 94);
            this.cIdType.Margin = new System.Windows.Forms.Padding(5, 3, 0, 3);
            this.cIdType.Name = "cIdType";
            this.cIdType.Size = new System.Drawing.Size(412, 36);
            this.cIdType.TabIndex = 20;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(338, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 19);
            this.label3.TabIndex = 21;
            this.label3.Text = "تاريخ الإصدار";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(342, 192);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(82, 19);
            this.label4.TabIndex = 23;
            this.label4.Text = "تاريخ الإنتهاء";
            // 
            // cIdDateIssue
            // 
            this.cIdDateIssue.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cIdDateIssue.Location = new System.Drawing.Point(10, 155);
            this.cIdDateIssue.Margin = new System.Windows.Forms.Padding(5, 3, 0, 3);
            this.cIdDateIssue.Mask = "00/00/0000";
            this.cIdDateIssue.Name = "cIdDateIssue";
            this.cIdDateIssue.Size = new System.Drawing.Size(412, 34);
            this.cIdDateIssue.TabIndex = 25;
            this.cIdDateIssue.ValidatingType = typeof(System.DateTime);
            // 
            // cIdDateExp
            // 
            this.cIdDateExp.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.cIdDateExp.Location = new System.Drawing.Point(10, 214);
            this.cIdDateExp.Margin = new System.Windows.Forms.Padding(5, 3, 0, 3);
            this.cIdDateExp.Mask = "00/00/0000";
            this.cIdDateExp.Name = "cIdDateExp";
            this.cIdDateExp.Size = new System.Drawing.Size(412, 34);
            this.cIdDateExp.TabIndex = 26;
            this.cIdDateExp.ValidatingType = typeof(System.DateTime);
            // 
            // IdImageForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(424, 450);
            this.Controls.Add(this.flowLayoutPanel3);
            this.Controls.Add(this.flowLayoutPanel2);
            this.Name = "IdImageForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إضافة هوية";
            this.flowLayoutPanel2.ResumeLayout(false);
            this.flowLayoutPanel3.ResumeLayout(false);
            this.flowLayoutPanel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ImageList imageList1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.Button buttonBrowse;
        private System.Windows.Forms.Button buttonScan;
        private Controls.StatusBar statusBar;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox cIdNo;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cIdType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.MaskedTextBox cIdDateIssue;
        private System.Windows.Forms.MaskedTextBox cIdDateExp;
    }
}