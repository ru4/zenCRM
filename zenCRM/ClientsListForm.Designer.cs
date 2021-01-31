namespace zenCRM
{
    partial class ClientsListForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ClientsListForm));
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.fpSearch = new System.Windows.Forms.Button();
            this.cSearch = new System.Windows.Forms.TextBox();
            this.paginationPanel = new System.Windows.Forms.Panel();
            this.pageLbl = new System.Windows.Forms.Label();
            this.prevBtn = new System.Windows.Forms.Button();
            this.nextBtn = new System.Windows.Forms.Button();
            this.refreshBtn = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.paginationPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flowLayoutPanel1.AutoScroll = true;
            this.flowLayoutPanel1.BackColor = System.Drawing.SystemColors.Control;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(-2, 72);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Padding = new System.Windows.Forms.Padding(5, 10, 5, 10);
            this.flowLayoutPanel1.Size = new System.Drawing.Size(802, 322);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.refreshBtn);
            this.panel1.Controls.Add(this.fpSearch);
            this.panel1.Controls.Add(this.cSearch);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(800, 71);
            this.panel1.TabIndex = 2;
            // 
            // fpSearch
            // 
            this.fpSearch.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("fpSearch.BackgroundImage")));
            this.fpSearch.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.fpSearch.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
            this.fpSearch.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fpSearch.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.fpSearch.Location = new System.Drawing.Point(12, 19);
            this.fpSearch.Margin = new System.Windows.Forms.Padding(2);
            this.fpSearch.Name = "fpSearch";
            this.fpSearch.Size = new System.Drawing.Size(39, 32);
            this.fpSearch.TabIndex = 2;
            this.fpSearch.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.fpSearch.UseVisualStyleBackColor = true;
            this.fpSearch.Click += new System.EventHandler(this.FpSearch_Click);
            // 
            // cSearch
            // 
            this.cSearch.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cSearch.ForeColor = System.Drawing.Color.Silver;
            this.cSearch.Location = new System.Drawing.Point(388, 19);
            this.cSearch.Margin = new System.Windows.Forms.Padding(2);
            this.cSearch.Name = "cSearch";
            this.cSearch.Size = new System.Drawing.Size(402, 30);
            this.cSearch.TabIndex = 0;
            this.cSearch.Text = "ابحث عن عميل..";
            this.cSearch.TextChanged += new System.EventHandler(this.CSearch_TextChanged);
            this.cSearch.Enter += new System.EventHandler(this.CSearch_Enter);
            this.cSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.CSearch_KeyDown);
            this.cSearch.KeyUp += new System.Windows.Forms.KeyEventHandler(this.CSearch_KeyUp);
            this.cSearch.Leave += new System.EventHandler(this.CSearch_Leave);
            // 
            // paginationPanel
            // 
            this.paginationPanel.Controls.Add(this.pageLbl);
            this.paginationPanel.Controls.Add(this.prevBtn);
            this.paginationPanel.Controls.Add(this.nextBtn);
            this.paginationPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.paginationPanel.Location = new System.Drawing.Point(0, 392);
            this.paginationPanel.Margin = new System.Windows.Forms.Padding(2);
            this.paginationPanel.Name = "paginationPanel";
            this.paginationPanel.Size = new System.Drawing.Size(800, 58);
            this.paginationPanel.TabIndex = 3;
            this.paginationPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.PaginationPanel_Paint);
            // 
            // pageLbl
            // 
            this.pageLbl.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.pageLbl.AutoSize = true;
            this.pageLbl.Location = new System.Drawing.Point(388, 19);
            this.pageLbl.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.pageLbl.Name = "pageLbl";
            this.pageLbl.Size = new System.Drawing.Size(0, 17);
            this.pageLbl.TabIndex = 2;
            // 
            // prevBtn
            // 
            this.prevBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.prevBtn.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
            this.prevBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.prevBtn.Font = new System.Drawing.Font("Segoe UI", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.prevBtn.Location = new System.Drawing.Point(714, 22);
            this.prevBtn.Margin = new System.Windows.Forms.Padding(2);
            this.prevBtn.Name = "prevBtn";
            this.prevBtn.Size = new System.Drawing.Size(75, 22);
            this.prevBtn.TabIndex = 1;
            this.prevBtn.Text = "السابق";
            this.prevBtn.UseVisualStyleBackColor = true;
            this.prevBtn.Click += new System.EventHandler(this.PrevBtn_Click);
            // 
            // nextBtn
            // 
            this.nextBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.nextBtn.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
            this.nextBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.nextBtn.Font = new System.Drawing.Font("Segoe UI", 6.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.nextBtn.Location = new System.Drawing.Point(12, 22);
            this.nextBtn.Margin = new System.Windows.Forms.Padding(2);
            this.nextBtn.Name = "nextBtn";
            this.nextBtn.Size = new System.Drawing.Size(75, 22);
            this.nextBtn.TabIndex = 0;
            this.nextBtn.Text = "التالي";
            this.nextBtn.UseVisualStyleBackColor = true;
            this.nextBtn.Click += new System.EventHandler(this.NextBtn_Click);
            // 
            // refreshBtn
            // 
            this.refreshBtn.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.refreshBtn.FlatAppearance.BorderColor = System.Drawing.Color.DarkGray;
            this.refreshBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.refreshBtn.Font = new System.Drawing.Font("Segoe UI", 7F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.refreshBtn.Location = new System.Drawing.Point(55, 19);
            this.refreshBtn.Margin = new System.Windows.Forms.Padding(2);
            this.refreshBtn.Name = "refreshBtn";
            this.refreshBtn.Size = new System.Drawing.Size(52, 32);
            this.refreshBtn.TabIndex = 3;
            this.refreshBtn.Text = "تحديث";
            this.refreshBtn.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.refreshBtn.UseVisualStyleBackColor = true;
            this.refreshBtn.Click += new System.EventHandler(this.refreshBtn_Click);
            // 
            // ClientsListForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.paginationPanel);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "ClientsListForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "العملاء";
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.paginationPanel.ResumeLayout(false);
            this.paginationPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox cSearch;
        private System.Windows.Forms.Panel paginationPanel;
        private System.Windows.Forms.Button nextBtn;
        private System.Windows.Forms.Button prevBtn;
        private System.Windows.Forms.Label pageLbl;
        private System.Windows.Forms.Button fpSearch;
        private System.Windows.Forms.Button refreshBtn;
    }
}