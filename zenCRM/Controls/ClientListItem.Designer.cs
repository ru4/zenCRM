namespace zenCRM.Controls
{
    partial class ClientListItem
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
            this.cNameLbl = new System.Windows.Forms.Label();
            this.cAddressLbl = new System.Windows.Forms.Label();
            this.picArrow = new System.Windows.Forms.PictureBox();
            this.cPhoto = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.picArrow)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cPhoto)).BeginInit();
            this.SuspendLayout();
            // 
            // cNameLbl
            // 
            this.cNameLbl.BackColor = System.Drawing.Color.Transparent;
            this.cNameLbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.cNameLbl.Location = new System.Drawing.Point(4, 10);
            this.cNameLbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cNameLbl.Name = "cNameLbl";
            this.cNameLbl.Size = new System.Drawing.Size(263, 22);
            this.cNameLbl.TabIndex = 1;
            this.cNameLbl.Text = "اسم العميل";
            this.cNameLbl.Click += new System.EventHandler(this.ClientListItem_Click);
            this.cNameLbl.MouseEnter += new System.EventHandler(this.ClientListItem_MouseEnter);
            this.cNameLbl.MouseLeave += new System.EventHandler(this.ClientListItem_MouseLeave);
            // 
            // cAddressLbl
            // 
            this.cAddressLbl.BackColor = System.Drawing.Color.Transparent;
            this.cAddressLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cAddressLbl.ForeColor = System.Drawing.Color.Gray;
            this.cAddressLbl.Location = new System.Drawing.Point(4, 30);
            this.cAddressLbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.cAddressLbl.Name = "cAddressLbl";
            this.cAddressLbl.Size = new System.Drawing.Size(263, 15);
            this.cAddressLbl.TabIndex = 2;
            this.cAddressLbl.Text = "عنوان العميل";
            this.cAddressLbl.Click += new System.EventHandler(this.ClientListItem_Click);
            this.cAddressLbl.MouseEnter += new System.EventHandler(this.ClientListItem_MouseEnter);
            this.cAddressLbl.MouseLeave += new System.EventHandler(this.ClientListItem_MouseLeave);
            // 
            // picArrow
            // 
            this.picArrow.BackColor = System.Drawing.Color.Transparent;
            this.picArrow.Image = global::zenCRM.Properties.Resources.iconArrow;
            this.picArrow.Location = new System.Drawing.Point(29, 20);
            this.picArrow.Name = "picArrow";
            this.picArrow.Size = new System.Drawing.Size(30, 20);
            this.picArrow.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.picArrow.TabIndex = 4;
            this.picArrow.TabStop = false;
            this.picArrow.Click += new System.EventHandler(this.ClientListItem_Click);
            this.picArrow.MouseEnter += new System.EventHandler(this.ClientListItem_MouseEnter);
            // 
            // cPhoto
            // 
            this.cPhoto.Image = global::zenCRM.Properties.Resources.default_user_image;
            this.cPhoto.Location = new System.Drawing.Point(270, 10);
            this.cPhoto.Margin = new System.Windows.Forms.Padding(2);
            this.cPhoto.Name = "cPhoto";
            this.cPhoto.Size = new System.Drawing.Size(40, 40);
            this.cPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.cPhoto.TabIndex = 3;
            this.cPhoto.TabStop = false;
            this.cPhoto.Click += new System.EventHandler(this.ClientListItem_Click);
            this.cPhoto.MouseEnter += new System.EventHandler(this.ClientListItem_MouseEnter);
            // 
            // ClientListItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.picArrow);
            this.Controls.Add(this.cPhoto);
            this.Controls.Add(this.cAddressLbl);
            this.Controls.Add(this.cNameLbl);
            this.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ClientListItem";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(320, 58);
            this.Click += new System.EventHandler(this.ClientListItem_Click);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ClientListItem_Paint);
            this.MouseEnter += new System.EventHandler(this.ClientListItem_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.ClientListItem_MouseLeave);
            ((System.ComponentModel.ISupportInitialize)(this.picArrow)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cPhoto)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label cNameLbl;
        private System.Windows.Forms.Label cAddressLbl;
        private System.Windows.Forms.PictureBox cPhoto;
        private System.Windows.Forms.PictureBox picArrow;
    }
}
