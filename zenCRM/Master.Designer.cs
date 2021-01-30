using zenCRM.Controls;

namespace zenCRM
{
    partial class Master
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Master));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.logoutBtn = new zenCRM.Controls.FlatButton();
            this.btnClientList = new zenCRM.Controls.FlatButton();
            this.btnAddClient = new zenCRM.Controls.FlatButton();
            this.checkFingerPrintBtn = new zenCRM.Controls.FlatButton();
            this.settingsBtn = new zenCRM.Controls.FlatButton();
            this.pnlMdiBackground = new System.Windows.Forms.Panel();
            this.picMdiContact = new System.Windows.Forms.PictureBox();
            this.picMdiLogo = new System.Windows.Forms.PictureBox();
            this.tabControl1 = new JacksiroKe.MdiTabCtrl.TabControl();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.connectedLbl = new System.Windows.Forms.ToolStripStatusLabel();
            this.updateDataLbl = new System.Windows.Forms.ToolStripStatusLabel();
            this.updateDataProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.notifyIcon1 = new System.Windows.Forms.NotifyIcon(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.pnlMdiBackground.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picMdiContact)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMdiLogo)).BeginInit();
            this.statusStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(69)))));
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(5);
            this.splitContainer1.Name = "splitContainer1";
            this.splitContainer1.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            this.splitContainer1.Panel1.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.pnlMdiBackground);
            this.splitContainer1.Panel2.Controls.Add(this.tabControl1);
            this.splitContainer1.Panel2.Padding = new System.Windows.Forms.Padding(1, 0, 1, 28);
            this.splitContainer1.Panel2.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.splitContainer1.Size = new System.Drawing.Size(853, 673);
            this.splitContainer1.SplitterDistance = 92;
            this.splitContainer1.SplitterWidth = 6;
            this.splitContainer1.TabIndex = 0;
            this.splitContainer1.Paint += new System.Windows.Forms.PaintEventHandler(this.SplitContainer1_Paint);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.logoutBtn);
            this.panel1.Controls.Add(this.btnClientList);
            this.panel1.Controls.Add(this.btnAddClient);
            this.panel1.Controls.Add(this.checkFingerPrintBtn);
            this.panel1.Controls.Add(this.settingsBtn);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(853, 92);
            this.panel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::zenCRM.Properties.Resources.splash_logo_white;
            this.pictureBox1.Location = new System.Drawing.Point(17, 14);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(187, 78);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 16;
            this.pictureBox1.TabStop = false;
            // 
            // logoutBtn
            // 
            this.logoutBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.logoutBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(69)))));
            this.logoutBtn.BackgroundImage = global::zenCRM.Properties.Resources.icoLogout;
            this.logoutBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.logoutBtn.BorderThickness = 2F;
            this.logoutBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.logoutBtn.ForeColor = System.Drawing.Color.Black;
            this.logoutBtn.Location = new System.Drawing.Point(814, 10);
            this.logoutBtn.Margin = new System.Windows.Forms.Padding(5, 20, 5, 5);
            this.logoutBtn.Name = "logoutBtn";
            this.logoutBtn.OnMouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(69)))));
            this.logoutBtn.OnMouseUpBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(69)))));
            this.logoutBtn.Size = new System.Drawing.Size(22, 31);
            this.logoutBtn.TabIndex = 15;
            this.logoutBtn.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.logoutBtn.Click += new System.EventHandler(this.LogoutBtn_Click);
            // 
            // btnClientList
            // 
            this.btnClientList.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClientList.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(239)))));
            this.btnClientList.BorderThickness = 2F;
            this.btnClientList.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnClientList.ForeColor = System.Drawing.Color.White;
            this.btnClientList.Location = new System.Drawing.Point(727, 56);
            this.btnClientList.Margin = new System.Windows.Forms.Padding(10, 20, 5, 5);
            this.btnClientList.Name = "btnClientList";
            this.btnClientList.OnMouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(48)))), ((int)(((byte)(43)))));
            this.btnClientList.OnMouseUpBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(239)))));
            this.btnClientList.Size = new System.Drawing.Size(112, 31);
            this.btnClientList.TabIndex = 11;
            this.btnClientList.Text = "العملاء";
            this.btnClientList.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnClientList.Click += new System.EventHandler(this.BtnClientList_Click);
            // 
            // btnAddClient
            // 
            this.btnAddClient.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAddClient.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(239)))));
            this.btnAddClient.BorderThickness = 2F;
            this.btnAddClient.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.btnAddClient.ForeColor = System.Drawing.Color.White;
            this.btnAddClient.Location = new System.Drawing.Point(608, 56);
            this.btnAddClient.Margin = new System.Windows.Forms.Padding(5, 20, 5, 5);
            this.btnAddClient.Name = "btnAddClient";
            this.btnAddClient.OnMouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(48)))), ((int)(((byte)(43)))));
            this.btnAddClient.OnMouseUpBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(239)))));
            this.btnAddClient.Size = new System.Drawing.Size(109, 31);
            this.btnAddClient.TabIndex = 12;
            this.btnAddClient.Text = "عميل جديد";
            this.btnAddClient.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.btnAddClient.Click += new System.EventHandler(this.BtnAddClient_Click);
            // 
            // checkFingerPrintBtn
            // 
            this.checkFingerPrintBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.checkFingerPrintBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(239)))));
            this.checkFingerPrintBtn.BackgroundImage = global::zenCRM.Properties.Resources.fp_small_w;
            this.checkFingerPrintBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.checkFingerPrintBtn.BorderThickness = 2F;
            this.checkFingerPrintBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.checkFingerPrintBtn.ForeColor = System.Drawing.Color.White;
            this.checkFingerPrintBtn.Location = new System.Drawing.Point(546, 56);
            this.checkFingerPrintBtn.Margin = new System.Windows.Forms.Padding(5, 20, 5, 5);
            this.checkFingerPrintBtn.Name = "checkFingerPrintBtn";
            this.checkFingerPrintBtn.OnMouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(49)))), ((int)(((byte)(48)))), ((int)(((byte)(43)))));
            this.checkFingerPrintBtn.OnMouseUpBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(239)))));
            this.checkFingerPrintBtn.Size = new System.Drawing.Size(52, 31);
            this.checkFingerPrintBtn.TabIndex = 13;
            this.checkFingerPrintBtn.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.checkFingerPrintBtn.Click += new System.EventHandler(this.CheckFingerPrintBtn_Click);
            // 
            // settingsBtn
            // 
            this.settingsBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.settingsBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(69)))));
            this.settingsBtn.BackgroundImage = global::zenCRM.Properties.Resources.icoSettings;
            this.settingsBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Zoom;
            this.settingsBtn.BorderThickness = 2F;
            this.settingsBtn.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.settingsBtn.ForeColor = System.Drawing.Color.Black;
            this.settingsBtn.Location = new System.Drawing.Point(771, 10);
            this.settingsBtn.Margin = new System.Windows.Forms.Padding(5, 20, 5, 5);
            this.settingsBtn.Name = "settingsBtn";
            this.settingsBtn.OnMouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(69)))));
            this.settingsBtn.OnMouseUpBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(69)))));
            this.settingsBtn.Size = new System.Drawing.Size(22, 31);
            this.settingsBtn.TabIndex = 14;
            this.settingsBtn.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.settingsBtn.Click += new System.EventHandler(this.SettingsBtn_Click);
            // 
            // pnlMdiBackground
            // 
            this.pnlMdiBackground.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(232)))), ((int)(((byte)(239)))), ((int)(((byte)(255)))));
            this.pnlMdiBackground.Controls.Add(this.picMdiContact);
            this.pnlMdiBackground.Controls.Add(this.picMdiLogo);
            this.pnlMdiBackground.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMdiBackground.Location = new System.Drawing.Point(1, 0);
            this.pnlMdiBackground.Name = "pnlMdiBackground";
            this.pnlMdiBackground.Size = new System.Drawing.Size(851, 547);
            this.pnlMdiBackground.TabIndex = 2;
            // 
            // picMdiContact
            // 
            this.picMdiContact.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.picMdiContact.Image = global::zenCRM.Properties.Resources.splash_contact;
            this.picMdiContact.Location = new System.Drawing.Point(11, 494);
            this.picMdiContact.Name = "picMdiContact";
            this.picMdiContact.Size = new System.Drawing.Size(305, 42);
            this.picMdiContact.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMdiContact.TabIndex = 1;
            this.picMdiContact.TabStop = false;
            // 
            // picMdiLogo
            // 
            this.picMdiLogo.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.picMdiLogo.Image = global::zenCRM.Properties.Resources.logoLargeGrey;
            this.picMdiLogo.Location = new System.Drawing.Point(273, 189);
            this.picMdiLogo.Name = "picMdiLogo";
            this.picMdiLogo.Size = new System.Drawing.Size(286, 169);
            this.picMdiLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picMdiLogo.TabIndex = 0;
            this.picMdiLogo.TabStop = false;
            // 
            // tabControl1
            // 
            this.tabControl1.AutoScroll = true;
            this.tabControl1.BackHighColor = System.Drawing.Color.White;
            this.tabControl1.BackPanel = this.pnlMdiBackground;
            this.tabControl1.Cursor = System.Windows.Forms.Cursors.Default;
            this.tabControl1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.tabControl1.Location = new System.Drawing.Point(1, 0);
            this.tabControl1.Margin = new System.Windows.Forms.Padding(0);
            this.tabControl1.MenuRenderer = null;
            this.tabControl1.Name = "tabControl1";
            this.tabControl1.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.tabControl1.Size = new System.Drawing.Size(851, 547);
            this.tabControl1.TabBackHighColorDisabled = System.Drawing.Color.White;
            this.tabControl1.TabBackLowColor = System.Drawing.Color.White;
            this.tabControl1.TabBorderEnhanced = true;
            this.tabControl1.TabBorderEnhanceWeight = JacksiroKe.MdiTabCtrl.TabControl.Weight.Soft;
            this.tabControl1.TabCloseButtonImage = null;
            this.tabControl1.TabCloseButtonImageDisabled = null;
            this.tabControl1.TabCloseButtonImageHot = null;
            this.tabControl1.TabIndex = 1;
            this.tabControl1.TabOffset = 0;
            this.tabControl1.TabsDirection = JacksiroKe.MdiTabCtrl.TabControl.FlowDirection.RightToLeft;
            this.tabControl1.TopSeparator = false;
            // 
            // statusStrip1
            // 
            this.statusStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(52)))), ((int)(((byte)(69)))));
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.connectedLbl,
            this.updateDataLbl,
            this.updateDataProgressBar});
            this.statusStrip1.Location = new System.Drawing.Point(0, 644);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(853, 29);
            this.statusStrip1.SizingGrip = false;
            this.statusStrip1.TabIndex = 0;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // connectedLbl
            // 
            this.connectedLbl.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Left;
            this.connectedLbl.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken;
            this.connectedLbl.ForeColor = System.Drawing.Color.White;
            this.connectedLbl.Name = "connectedLbl";
            this.connectedLbl.Size = new System.Drawing.Size(86, 24);
            this.connectedLbl.Text = "متصل بالانترنت";
            // 
            // updateDataLbl
            // 
            this.updateDataLbl.ForeColor = System.Drawing.Color.White;
            this.updateDataLbl.Name = "updateDataLbl";
            this.updateDataLbl.Size = new System.Drawing.Size(78, 24);
            this.updateDataLbl.Text = "تحديث البيانات";
            // 
            // updateDataProgressBar
            // 
            this.updateDataProgressBar.Name = "updateDataProgressBar";
            this.updateDataProgressBar.Size = new System.Drawing.Size(50, 23);
            this.updateDataProgressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            // 
            // Master
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(853, 673);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.splitContainer1);
            this.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Name = "Master";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "نظام إدارة العملاء ZenCRM";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Master_FormClosing);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.pnlMdiBackground.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picMdiContact)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picMdiLogo)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel connectedLbl;
        private System.Windows.Forms.ToolStripStatusLabel updateDataLbl;
        private System.Windows.Forms.ToolStripProgressBar updateDataProgressBar;
        private JacksiroKe.MdiTabCtrl.TabControl tabControl1;
        private System.Windows.Forms.Panel panel1;
        private FlatButton btnClientList;
        private FlatButton btnAddClient;
        private FlatButton checkFingerPrintBtn;
        private FlatButton settingsBtn;
        private FlatButton logoutBtn;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.NotifyIcon notifyIcon1;
        private System.Windows.Forms.Panel pnlMdiBackground;
        private System.Windows.Forms.PictureBox picMdiLogo;
        private System.Windows.Forms.PictureBox picMdiContact;
    }
}