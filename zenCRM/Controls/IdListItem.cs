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
    public partial class IdListItem : UserControl
    {
        private string _cIdNoLbl;
        private string _cIdDateIssueLbl;
        private string _cIdDateExpLbl;
        private string _cIdPb;
        private string _cIdTypeLbl;
        private Boolean _showDelBtns = true;
        Button viewImg = new Button();


        Button deleteImg = new Button();

        public IdListItem()
        {
            InitializeComponent();
            CreateBtns();
        }

        private void CreateBtns()
        {
            var alphaIndex = panel3.Controls.IndexOf(cIdPb);
            Console.WriteLine(alphaIndex);

            
            deleteImg.Text = "حذف";
            deleteImg.Font = new Font("Segoe UI", 6.5F);
            deleteImg.Location = new Point(0, panel3.Height - deleteImg.Height);

            deleteImg.Click += IdListDel_Click;
            panel3.Controls.Add(deleteImg);
            panel3.Controls.SetChildIndex(deleteImg, 0);

            viewImg.Text = "عرض";
            viewImg.Font = new Font("Segoe UI", 6.5F);
            viewImg.Location = new Point(deleteImg.Width + 3, panel3.Height - deleteImg.Height);
            viewImg.Click += IdListView_Click;
            panel3.Controls.Add(viewImg);
            panel3.Controls.SetChildIndex(viewImg, 0);



        }

        private void IdListItem_Paint(object sender, PaintEventArgs e)
        {
            ControlPaint.DrawBorder(e.Graphics, this.ClientRectangle, Color.LightGray, ButtonBorderStyle.Solid);

        }


        public Boolean ShowDelBtns
        {
            get { return _showDelBtns; }
            set {
                _showDelBtns = value;

                if(!_showDelBtns)
                {
                    viewImg.Location = new Point(0, panel3.Height - deleteImg.Height);
                    deleteImg.Visible = false;
                }
            }
        }



        public string IdType
        {
            get { return _cIdTypeLbl; }
            set { _cIdTypeLbl = value; cIdTypeLbl.Text = value; }
        }



        public string IdNo
        {
            get { return _cIdNoLbl; }
            set { _cIdNoLbl = value; cIdNoLbl.Text = value; }
        }



        public string IdDateIssue
        {
            get { return _cIdDateIssueLbl; }
            set { _cIdDateIssueLbl = value; cIdDateIssueLbl.Text = value; }
        }



        public string IdDateExp
        {
            get { return _cIdDateExpLbl; }
            set { _cIdDateExpLbl = value; cIdDateExpLbl.Text = value; }
        }


        public string IdImageLocation
        {
            get { return _cIdPb; }
            set { _cIdPb = value; cIdPb.ImageLocation = value; }
        }


        [Browsable(true)]
        [Category("Action")]
        [Description("Invoked when user clicks button")]
        public event EventHandler IdListDelClick;
        public event EventHandler IdListViewClick;


        private void IdListView_Click(object sender, EventArgs e)
        {
            if (this.IdListViewClick != null)
                this.IdListViewClick(this, e);
        }
        private void IdListDel_Click(object sender, EventArgs e)
        {
            if (this.IdListDelClick != null)
                this.IdListDelClick(this, e);
        }

    }
}
