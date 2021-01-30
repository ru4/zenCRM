namespace zenCRM
{
    partial class FingerPrintForm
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FingerPrintForm));
            this.lblDeviceStatus = new System.Windows.Forms.Label();
            this.lblFingerPrintCount = new System.Windows.Forms.Label();
            this.cmbIdx = new System.Windows.Forms.ComboBox();
            this.label43 = new System.Windows.Forms.Label();
            this.btnVerify = new System.Windows.Forms.Button();
            this.btnFree = new System.Windows.Forms.Button();
            this.btnIdentify = new System.Windows.Forms.Button();
            this.fpImage3 = new System.Windows.Forms.PictureBox();
            this.fpImage2 = new System.Windows.Forms.PictureBox();
            this.fpImage1 = new System.Windows.Forms.PictureBox();
            this.picFPImg = new System.Windows.Forms.PictureBox();
            this.statusBar = new zenCRM.Controls.StatusBar();
            ((System.ComponentModel.ISupportInitialize)(this.fpImage3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpImage2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpImage1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFPImg)).BeginInit();
            this.SuspendLayout();
            // 
            // lblDeviceStatus
            // 
            this.lblDeviceStatus.AutoEllipsis = true;
            this.lblDeviceStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblDeviceStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(105)))), ((int)(((byte)(204)))), ((int)(((byte)(240)))));
            this.lblDeviceStatus.Location = new System.Drawing.Point(11, 0);
            this.lblDeviceStatus.Margin = new System.Windows.Forms.Padding(3, 10, 3, 0);
            this.lblDeviceStatus.Name = "lblDeviceStatus";
            this.lblDeviceStatus.Padding = new System.Windows.Forms.Padding(0, 4, 5, 0);
            this.lblDeviceStatus.Size = new System.Drawing.Size(298, 36);
            this.lblDeviceStatus.TabIndex = 782;
            this.lblDeviceStatus.Text = "غير متصل";
            // 
            // lblFingerPrintCount
            // 
            this.lblFingerPrintCount.AutoSize = true;
            this.lblFingerPrintCount.Font = new System.Drawing.Font("Microsoft Sans Serif", 30F);
            this.lblFingerPrintCount.Location = new System.Drawing.Point(330, 167);
            this.lblFingerPrintCount.Name = "lblFingerPrintCount";
            this.lblFingerPrintCount.Size = new System.Drawing.Size(53, 58);
            this.lblFingerPrintCount.TabIndex = 783;
            this.lblFingerPrintCount.Text = "3";
            // 
            // cmbIdx
            // 
            this.cmbIdx.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbIdx.FormattingEnabled = true;
            this.cmbIdx.Location = new System.Drawing.Point(144, 50);
            this.cmbIdx.Name = "cmbIdx";
            this.cmbIdx.Size = new System.Drawing.Size(40, 25);
            this.cmbIdx.TabIndex = 11;
            // 
            // label43
            // 
            this.label43.AutoSize = true;
            this.label43.Font = new System.Drawing.Font("Arial", 8.75F, System.Drawing.FontStyle.Bold);
            this.label43.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.label43.Location = new System.Drawing.Point(10, 52);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(94, 18);
            this.label43.TabIndex = 758;
            this.label43.Text = "الأجهزة المتوفرة:";
            // 
            // btnVerify
            // 
            this.btnVerify.BackColor = System.Drawing.Color.White;
            this.btnVerify.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnVerify.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.btnVerify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVerify.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnVerify.ForeColor = System.Drawing.Color.Black;
            this.btnVerify.Location = new System.Drawing.Point(144, 151);
            this.btnVerify.Name = "btnVerify";
            this.btnVerify.Size = new System.Drawing.Size(138, 34);
            this.btnVerify.TabIndex = 775;
            this.btnVerify.Text = "التحقق";
            this.btnVerify.UseVisualStyleBackColor = false;
            this.btnVerify.Visible = false;
            this.btnVerify.Click += new System.EventHandler(this.bnVerify_Click);
            // 
            // btnFree
            // 
            this.btnFree.BackColor = System.Drawing.Color.White;
            this.btnFree.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnFree.Enabled = false;
            this.btnFree.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.btnFree.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFree.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnFree.ForeColor = System.Drawing.Color.Black;
            this.btnFree.Location = new System.Drawing.Point(144, 191);
            this.btnFree.Name = "btnFree";
            this.btnFree.Size = new System.Drawing.Size(138, 34);
            this.btnFree.TabIndex = 786;
            this.btnFree.Text = "الغاء العملية";
            this.btnFree.UseVisualStyleBackColor = false;
            this.btnFree.Click += new System.EventHandler(this.bnFree_Click);
            // 
            // btnIdentify
            // 
            this.btnIdentify.BackColor = System.Drawing.Color.White;
            this.btnIdentify.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnIdentify.FlatAppearance.BorderColor = System.Drawing.SystemColors.ControlDark;
            this.btnIdentify.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnIdentify.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnIdentify.ForeColor = System.Drawing.Color.Black;
            this.btnIdentify.Location = new System.Drawing.Point(315, 9);
            this.btnIdentify.Name = "btnIdentify";
            this.btnIdentify.Size = new System.Drawing.Size(98, 34);
            this.btnIdentify.TabIndex = 778;
            this.btnIdentify.Text = "Identify User";
            this.btnIdentify.UseVisualStyleBackColor = false;
            this.btnIdentify.Visible = false;
            this.btnIdentify.Click += new System.EventHandler(this.bnIdentify_Click);
            // 
            // fpImage3
            // 
            this.fpImage3.Image = global::zenCRM.Properties.Resources.fp_add;
            this.fpImage3.Location = new System.Drawing.Point(283, 246);
            this.fpImage3.Name = "fpImage3";
            this.fpImage3.Size = new System.Drawing.Size(100, 79);
            this.fpImage3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.fpImage3.TabIndex = 790;
            this.fpImage3.TabStop = false;
            // 
            // fpImage2
            // 
            this.fpImage2.Image = global::zenCRM.Properties.Resources.fp_add;
            this.fpImage2.Location = new System.Drawing.Point(154, 246);
            this.fpImage2.Name = "fpImage2";
            this.fpImage2.Size = new System.Drawing.Size(100, 79);
            this.fpImage2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.fpImage2.TabIndex = 789;
            this.fpImage2.TabStop = false;
            // 
            // fpImage1
            // 
            this.fpImage1.Image = global::zenCRM.Properties.Resources.fp_add;
            this.fpImage1.Location = new System.Drawing.Point(24, 246);
            this.fpImage1.Name = "fpImage1";
            this.fpImage1.Size = new System.Drawing.Size(100, 79);
            this.fpImage1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.fpImage1.TabIndex = 788;
            this.fpImage1.TabStop = false;
            // 
            // picFPImg
            // 
            this.picFPImg.BackColor = System.Drawing.Color.Transparent;
            this.picFPImg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picFPImg.Image = ((System.Drawing.Image)(resources.GetObject("picFPImg.Image")));
            this.picFPImg.Location = new System.Drawing.Point(13, 96);
            this.picFPImg.Name = "picFPImg";
            this.picFPImg.Size = new System.Drawing.Size(125, 129);
            this.picFPImg.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picFPImg.TabIndex = 779;
            this.picFPImg.TabStop = false;
            // 
            // statusBar
            // 
            this.statusBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.statusBar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusBar.Location = new System.Drawing.Point(0, 334);
            this.statusBar.Margin = new System.Windows.Forms.Padding(3, 0, 3, 0);
            this.statusBar.Message = "اشعارات";
            this.statusBar.MessageType = false;
            this.statusBar.Name = "statusBar";
            this.statusBar.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.statusBar.Size = new System.Drawing.Size(416, 29);
            this.statusBar.StatusBarBackColor = System.Drawing.SystemColors.Control;
            this.statusBar.StatusBarForeColor = System.Drawing.SystemColors.ControlText;
            this.statusBar.TabIndex = 791;
            // 
            // FingerPrintForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(416, 363);
            this.Controls.Add(this.statusBar);
            this.Controls.Add(this.fpImage3);
            this.Controls.Add(this.fpImage2);
            this.Controls.Add(this.fpImage1);
            this.Controls.Add(this.lblFingerPrintCount);
            this.Controls.Add(this.btnFree);
            this.Controls.Add(this.cmbIdx);
            this.Controls.Add(this.label43);
            this.Controls.Add(this.btnVerify);
            this.Controls.Add(this.btnIdentify);
            this.Controls.Add(this.lblDeviceStatus);
            this.Controls.Add(this.picFPImg);
            this.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedToolWindow;
            this.MaximumSize = new System.Drawing.Size(434, 410);
            this.Name = "FingerPrintForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "إضافة بصمة";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FingerPrintForm_FormClosing);
            this.Load += new System.EventHandler(this.FingerPrintControl_Load);
            ((System.ComponentModel.ISupportInitialize)(this.fpImage3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpImage2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fpImage1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picFPImg)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Button btnVerify;
        private System.Windows.Forms.PictureBox picFPImg;
        private System.Windows.Forms.Label lblDeviceStatus;
        private System.Windows.Forms.Label lblFingerPrintCount;
        private System.Windows.Forms.Button btnFree;
        public System.Windows.Forms.ComboBox cmbIdx;
        private System.Windows.Forms.Button btnIdentify;
        private System.Windows.Forms.PictureBox fpImage1;
        private System.Windows.Forms.PictureBox fpImage2;
        private System.Windows.Forms.PictureBox fpImage3;
        private Controls.StatusBar statusBar;
    }
}
