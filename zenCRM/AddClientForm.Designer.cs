namespace zenCRM
{
    partial class AddClientForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddClientForm));
            this.cSave = new System.Windows.Forms.Button();
            this.cIdImageAdd = new System.Windows.Forms.Button();
            this.cFpReg = new System.Windows.Forms.Button();
            this.panel2 = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.picIcoNotes = new System.Windows.Forms.PictureBox();
            this.picIcoLocation = new System.Windows.Forms.PictureBox();
            this.picIcoName = new System.Windows.Forms.PictureBox();
            this.picIcoFax = new System.Windows.Forms.PictureBox();
            this.picIcoMobile = new System.Windows.Forms.PictureBox();
            this.picIcoPhone = new System.Windows.Forms.PictureBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cName = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cMobile = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cTel = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cFax = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cAddress = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cNotes = new System.Windows.Forms.TextBox();
            this.statusBar = new zenCRM.Controls.StatusBar();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.label15 = new System.Windows.Forms.Label();
            this.fpCheckImag = new System.Windows.Forms.PictureBox();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoNotes)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoLocation)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoName)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoFax)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoMobile)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoPhone)).BeginInit();
            this.flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fpCheckImag)).BeginInit();
            this.SuspendLayout();
            // 
            // cSave
            // 
            this.cSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(187)))), ((int)(((byte)(64)))));
            this.cSave.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.cSave, "cSave");
            this.cSave.ForeColor = System.Drawing.Color.White;
            this.cSave.Name = "cSave";
            this.cSave.UseVisualStyleBackColor = false;
            this.cSave.Click += new System.EventHandler(this.CSave_Click);
            // 
            // cIdImageAdd
            // 
            this.cIdImageAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(239)))));
            this.cIdImageAdd.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.cIdImageAdd, "cIdImageAdd");
            this.cIdImageAdd.ForeColor = System.Drawing.Color.White;
            this.cIdImageAdd.Name = "cIdImageAdd";
            this.cIdImageAdd.UseVisualStyleBackColor = false;
            this.cIdImageAdd.Click += new System.EventHandler(this.CIdImageAdd_Click);
            // 
            // cFpReg
            // 
            this.cFpReg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(170)))), ((int)(((byte)(239)))));
            this.cFpReg.FlatAppearance.BorderSize = 0;
            resources.ApplyResources(this.cFpReg, "cFpReg");
            this.cFpReg.ForeColor = System.Drawing.Color.White;
            this.cFpReg.Name = "cFpReg";
            this.cFpReg.UseVisualStyleBackColor = false;
            this.cFpReg.Click += new System.EventHandler(this.CFpReg_Click);
            // 
            // panel2
            // 
            resources.ApplyResources(this.panel2, "panel2");
            this.panel2.Controls.Add(this.cFpReg);
            this.panel2.Controls.Add(this.cIdImageAdd);
            this.panel2.Controls.Add(this.cSave);
            this.panel2.Name = "panel2";
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.picIcoNotes);
            this.panel1.Controls.Add(this.picIcoLocation);
            this.panel1.Controls.Add(this.picIcoName);
            this.panel1.Controls.Add(this.picIcoFax);
            this.panel1.Controls.Add(this.picIcoMobile);
            this.panel1.Controls.Add(this.picIcoPhone);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.cName);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.cMobile);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.cTel);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.cFax);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cAddress);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.cNotes);
            resources.ApplyResources(this.panel1, "panel1");
            this.panel1.Name = "panel1";
            // 
            // picIcoNotes
            // 
            this.picIcoNotes.BackColor = System.Drawing.Color.Transparent;
            this.picIcoNotes.Image = global::zenCRM.Properties.Resources.icoNote;
            resources.ApplyResources(this.picIcoNotes, "picIcoNotes");
            this.picIcoNotes.Name = "picIcoNotes";
            this.picIcoNotes.TabStop = false;
            // 
            // picIcoLocation
            // 
            this.picIcoLocation.BackColor = System.Drawing.Color.Transparent;
            this.picIcoLocation.Image = global::zenCRM.Properties.Resources.icoLocation;
            resources.ApplyResources(this.picIcoLocation, "picIcoLocation");
            this.picIcoLocation.Name = "picIcoLocation";
            this.picIcoLocation.TabStop = false;
            // 
            // picIcoName
            // 
            this.picIcoName.BackColor = System.Drawing.Color.Transparent;
            this.picIcoName.Image = global::zenCRM.Properties.Resources.icoCustomer;
            resources.ApplyResources(this.picIcoName, "picIcoName");
            this.picIcoName.Name = "picIcoName";
            this.picIcoName.TabStop = false;
            // 
            // picIcoFax
            // 
            this.picIcoFax.BackColor = System.Drawing.Color.Transparent;
            this.picIcoFax.Image = global::zenCRM.Properties.Resources.icoFax;
            resources.ApplyResources(this.picIcoFax, "picIcoFax");
            this.picIcoFax.Name = "picIcoFax";
            this.picIcoFax.TabStop = false;
            // 
            // picIcoMobile
            // 
            this.picIcoMobile.BackColor = System.Drawing.Color.Transparent;
            this.picIcoMobile.Image = global::zenCRM.Properties.Resources.icoMobile;
            resources.ApplyResources(this.picIcoMobile, "picIcoMobile");
            this.picIcoMobile.Name = "picIcoMobile";
            this.picIcoMobile.TabStop = false;
            // 
            // picIcoPhone
            // 
            this.picIcoPhone.BackColor = System.Drawing.Color.Transparent;
            this.picIcoPhone.Image = global::zenCRM.Properties.Resources.icoPhone;
            resources.ApplyResources(this.picIcoPhone, "picIcoPhone");
            this.picIcoPhone.Name = "picIcoPhone";
            this.picIcoPhone.TabStop = false;
            // 
            // label2
            // 
            resources.ApplyResources(this.label2, "label2");
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Name = "label2";
            // 
            // cName
            // 
            resources.ApplyResources(this.cName, "cName");
            this.cName.Name = "cName";
            // 
            // label7
            // 
            resources.ApplyResources(this.label7, "label7");
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Name = "label7";
            // 
            // cMobile
            // 
            resources.ApplyResources(this.cMobile, "cMobile");
            this.cMobile.Name = "cMobile";
            // 
            // label9
            // 
            resources.ApplyResources(this.label9, "label9");
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Name = "label9";
            // 
            // cTel
            // 
            resources.ApplyResources(this.cTel, "cTel");
            this.cTel.Name = "cTel";
            // 
            // label10
            // 
            resources.ApplyResources(this.label10, "label10");
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Name = "label10";
            // 
            // cFax
            // 
            resources.ApplyResources(this.cFax, "cFax");
            this.cFax.Name = "cFax";
            // 
            // label4
            // 
            resources.ApplyResources(this.label4, "label4");
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Name = "label4";
            // 
            // cAddress
            // 
            resources.ApplyResources(this.cAddress, "cAddress");
            this.cAddress.Name = "cAddress";
            // 
            // label5
            // 
            resources.ApplyResources(this.label5, "label5");
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Name = "label5";
            // 
            // cNotes
            // 
            resources.ApplyResources(this.cNotes, "cNotes");
            this.cNotes.Name = "cNotes";
            // 
            // statusBar
            // 
            resources.ApplyResources(this.statusBar, "statusBar");
            this.statusBar.Message = "اشعارات";
            this.statusBar.MessageType = false;
            this.statusBar.Name = "statusBar";
            this.statusBar.StatusBarBackColor = System.Drawing.SystemColors.Control;
            this.statusBar.StatusBarForeColor = System.Drawing.SystemColors.ControlText;
            // 
            // flowLayoutPanel1
            // 
            resources.ApplyResources(this.flowLayoutPanel1, "flowLayoutPanel1");
            this.flowLayoutPanel1.Controls.Add(this.label15);
            this.flowLayoutPanel1.Controls.Add(this.fpCheckImag);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            // 
            // label15
            // 
            resources.ApplyResources(this.label15, "label15");
            this.label15.Name = "label15";
            // 
            // fpCheckImag
            // 
            resources.ApplyResources(this.fpCheckImag, "fpCheckImag");
            this.fpCheckImag.Name = "fpCheckImag";
            this.fpCheckImag.TabStop = false;
            // 
            // AddClientForm
            // 
            resources.ApplyResources(this, "$this");
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.statusBar);
            this.Controls.Add(this.panel2);
            this.Name = "AddClientForm";
            this.panel2.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoNotes)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoLocation)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoName)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoFax)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoMobile)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picIcoPhone)).EndInit();
            this.flowLayoutPanel1.ResumeLayout(false);
            this.flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fpCheckImag)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button cSave;
        private System.Windows.Forms.Button cIdImageAdd;
        private System.Windows.Forms.Button cFpReg;
        private System.Windows.Forms.Panel panel2;
        private Controls.StatusBar statusBar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox cName;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox cMobile;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox cTel;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox cFax;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox cAddress;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox cNotes;
        private System.Windows.Forms.PictureBox picIcoPhone;
        private System.Windows.Forms.PictureBox picIcoNotes;
        private System.Windows.Forms.PictureBox picIcoLocation;
        private System.Windows.Forms.PictureBox picIcoName;
        private System.Windows.Forms.PictureBox picIcoFax;
        private System.Windows.Forms.PictureBox picIcoMobile;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.PictureBox fpCheckImag;
    }
}

