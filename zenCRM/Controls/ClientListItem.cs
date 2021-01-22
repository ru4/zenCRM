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
        public ClientListItem()
        {
            InitializeComponent();
        }

        #region Properites

        private string _cName;
        private string _cAddress;
        private Image _cImage;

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

        //[Category("Custom Props")]
        //public Image ClientImage
        //{
        //    get { return _cImage; }
        //    set { _cImage = value; cPhoto.Image = value; }
        //}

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
