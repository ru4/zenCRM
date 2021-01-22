namespace zenCRM
{
    partial class FingerPrintCheck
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FingerPrintCheck));
            this.label1 = new System.Windows.Forms.Label();
            this.picFPImg = new System.Windows.Forms.PictureBox();
            this.clientListItem1 = new zenCRM.Controls.ClientListItem();
            this.statusBar = new zenCRM.Controls.StatusBar();
            this.lblDeviceStatus = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picFPImg)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label1.Location = new System.Drawing.Point(117, 81);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(215, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "قم بمسح اصبعك على الجهاز!";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // picFPImg
            // 
            this.picFPImg.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.picFPImg.BackColor = System.Drawing.Color.Transparent;
            this.picFPImg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFPImg.Image = ((System.Drawing.Image)(resources.GetObject("picFPImg.Image")));
            this.picFPImg.Location = new System.Drawing.Point(164, 119);
            this.picFPImg.Name = "picFPImg";
            this.picFPImg.Size = new System.Drawing.Size(125, 129);
            this.picFPImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFPImg.TabIndex = 780;
            this.picFPImg.TabStop = false;
            // 
            // clientListItem1
            // 
            this.clientListItem1.Anchor = System.Windows.Forms.AnchorStyles.Bottom;
            this.clientListItem1.BackColor = System.Drawing.Color.White;
            this.clientListItem1.ClientAddress = "";
            this.clientListItem1.ClinetName = "";
            this.clientListItem1.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.clientListItem1.Location = new System.Drawing.Point(25, 281);
            this.clientListItem1.Name = "clientListItem1";
            this.clientListItem1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.clientListItem1.Size = new System.Drawing.Size(400, 72);
            this.clientListItem1.TabIndex = 781;
            // 
            // statusBar
            // 
            this.statusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusBar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusBar.Location = new System.Drawing.Point(0, 378);
            this.statusBar.Message = "اشعارات";
            this.statusBar.MessageType = false;
            this.statusBar.Name = "statusBar";
            this.statusBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusBar.Size = new System.Drawing.Size(450, 37);
            this.statusBar.StatusBarBackColor = System.Drawing.SystemColors.Control;
            this.statusBar.StatusBarForeColor = System.Drawing.SystemColors.ControlText;
            this.statusBar.TabIndex = 782;
            // 
            // lblDeviceStatus
            // 
            this.lblDeviceStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.lblDeviceStatus.AutoEllipsis = true;
            this.lblDeviceStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDeviceStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(204)))), ((int)(((byte)(240)))));
            this.lblDeviceStatus.Location = new System.Drawing.Point(12, 19);
            this.lblDeviceStatus.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.lblDeviceStatus.Name = "lblDeviceStatus";
            this.lblDeviceStatus.Padding = new System.Windows.Forms.Padding(0, 4, 5, 0);
            this.lblDeviceStatus.Size = new System.Drawing.Size(298, 36);
            this.lblDeviceStatus.TabIndex = 783;
            this.lblDeviceStatus.Text = "غير متصل";
            // 
            // FingerPrintCheck
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(450, 415);
            this.Controls.Add(this.lblDeviceStatus);
            this.Controls.Add(this.statusBar);
            this.Controls.Add(this.clientListItem1);
            this.Controls.Add(this.picFPImg);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.Name = "FingerPrintCheck";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "البحث بالبصمة";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FingerPrintCheck_FormClosing);
            this.Load += new System.EventHandler(this.FingerPrintCheck_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picFPImg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.PictureBox picFPImg;
        private Controls.ClientListItem clientListItem1;
        private Controls.StatusBar statusBar;
        private System.Windows.Forms.Label lblDeviceStatus;
    }
}