using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zenCRM.Controls
{
    public partial class ClientListItem : UserControl
    {
        private Label cStatusMsg = new Label();

        public ClientListItem()
        {
            InitializeComponent();
        }

        #region Properites

        private string _cName;
        private string _cAddress;
        private Boolean _isSuspend;
        private Image _cImage;



        public Boolean IsSuspend
        {
            get { return _isSuspend; }
            set
            {
                _isSuspend = value;
                if (_isSuspend)
                {
                    cStatusMsg.Parent = cPhoto;
                    cStatusMsg.Location = new Point(0, cPhoto.Height - 20);
                    cStatusMsg.Size = new Size(cPhoto.Width, 20);
                    cStatusMsg.ForeColor = Color.White;
                    cStatusMsg.TextAlign = ContentAlignment.MiddleCenter;
                    cStatusMsg.BackColor = Color.FromArgb(150, 191, 31, 31);
                    cStatusMsg.Visible = true;
                    cStatusMsg.Text = "معطل";
                    
                }
                else cStatusMsg.Visible = false;
            }
        }


        [Category("Custom Props")]
        public string ClinetName
        {
            get { return _cName; }
            set { _cName = value; cNameLbl.Text = value; }
        }

        [Category("Custom Props")]
        public string ClientAddress
        {
            get { return _cAddress; }
            set { _cAddress = value; cAddressLbl.Text = value; }
        }

        [Category("Custom Props")]
        public Image ClientImage
        {
            get { return _cImage; }
            set { _cImage = value; cPhoto.Image = value; }
        }

        #endregion

        private void ClientListItem_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);
        }

        private void ClientListItem_MouseEnter(object sender, EventArgs e)
        {
            this.BackColor = Color.LightGray;
        }

        private void ClientListItem_MouseLeave(object sender, EventArgs e)
        {
            this.BackColor = Color.White;
        }


        [Browsable(true)]
        [Category("Action")]
        [Description("Invoked when user clicks button")]
        public event EventHandler ListItemClick;

      
        private void CNameLbl_Click(object sender, EventArgs e)
        {
            if (this.ListItemClick != null)
                this.ListItemClick(this, e);
        }

        private void CAddressLbl_Click(object sender, EventArgs e)
        {
            if (this.ListItemClick != null)
                this.ListItemClick(this, e);
        }

        private void ClientListItem_Click(object sender, EventArgs e)
        {
            if (this.ListItemClick != null)
                this.ListItemClick(this, e);

        }
    }
}
