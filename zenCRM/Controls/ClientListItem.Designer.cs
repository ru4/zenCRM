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
            this.cPhoto = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.cPhoto)).BeginInit();
            this.SuspendLayout();
            // 
            // cNameLbl
            // 
            this.cNameLbl.BackColor = System.Drawing.Color.Transparent;
            this.cNameLbl.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.cNameLbl.Location = new System.Drawing.Point(5, 12);
            this.cNameLbl.Name = "cNameLbl";
            this.cNameLbl.Size = new System.Drawing.Size(329, 28);
            this.cNameLbl.TabIndex = 1;
            this.cNameLbl.Text = "أحمد على صالح سالم";
            this.cNameLbl.Click += new System.EventHandler(this.CNameLbl_Click);
            this.cNameLbl.MouseEnter += new System.EventHandler(this.ClientListItem_MouseEnter);
            this.cNameLbl.MouseLeave += new System.EventHandler(this.ClientListItem_MouseLeave);
            // 
            // cAddressLbl
            // 
            this.cAddressLbl.BackColor = System.Drawing.Color.Transparent;
            this.cAddressLbl.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.cAddressLbl.ForeColor = System.Drawing.Color.Gray;
            this.cAddressLbl.Location = new System.Drawing.Point(5, 37);
            this.cAddressLbl.Name = "cAddressLbl";
            this.cAddressLbl.Size = new System.Drawing.Size(329, 19);
            this.cAddressLbl.TabIndex = 2;
            this.cAddressLbl.Text = "المنصورة، عدن";
            this.cAddressLbl.Click += new System.EventHandler(this.CAddressLbl_Click);
            this.cAddressLbl.MouseEnter += new System.EventHandler(this.ClientListItem_MouseEnter);
            this.cAddressLbl.MouseLeave += new System.EventHandler(this.ClientListItem_MouseLeave);
            // 
            // cPhoto
            // 
            this.cPhoto.Image = global::zenCRM.Properties.Resources.default_user_image;
            this.cPhoto.Location = new System.Drawing.Point(338, 12);
            this.cPhoto.Name = "cPhoto";
            this.cPhoto.Size = new System.Drawing.Size(50, 50);
            this.cPhoto.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.cPhoto.TabIndex = 3;
            this.cPhoto.TabStop = false;
            // 
            // ClientListItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.cPhoto);
            this.Controls.Add(this.cAddressLbl);
            this.Controls.Add(this.cNameLbl);
            this.Font = new System.Drawing.Font("Segoe UI", 7.8F);
            this.Name = "ClientListItem";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.Size = new System.Drawing.Size(400, 72);
            this.Click += new System.EventHandler(this.ClientListItem_Click);
            this.Paint += new System.Windows.Forms.PaintEventHandler(this.ClientListItem_Paint);
            this.MouseEnter += new System.EventHandler(this.ClientListItem_MouseEnter);
            this.MouseLeave += new System.EventHandler(this.ClientListItem_MouseLeave);
            ((System.ComponentModel.ISupportInitialize)(this.cPhoto)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label cNameLbl;
        private System.Windows.Forms.Label cAddressLbl;
        private System.Windows.Forms.PictureBox cPhoto;
    }
}
