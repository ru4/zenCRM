using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using zenCRM.Classes;
using zenCRM.Controls;
using zenCRM.Helpers;
using zenCRM.Models;
using zenCRM.Properties;

namespace zenCRM
{
    public partial class ClientDetailsForm : Form
    {
        private Client _client = new Client();
        private List<IdImage> _idImages = new List<IdImage>();
        private JacksiroKe.MdiTabCtrl.TabControl _tabControl = Utilities.tabControl;

        private Label cStatusMsg = new Label();

        public ClientDetailsForm(Client client)
        {
            InitializeComponent();

            _client = client;
            InitializeData();
            InitializeFp();
            InitializeIdImages();
            InitializeBtns();
            DisplayMessage("بيانات العميل", true);

            this.FormClosing += Utilities.TabControl1_FocusedChanged;

        }

        private void InitializeBtns()
        {
            if (_client.IsSuspended)
            {
                cStatusMsg.Parent = cImagePb;
                cStatusMsg.Location = new Point(0, cImagePb.Height - 20);
                cStatusMsg.Size = new Size(cImagePb.Width, 20);
                cStatusMsg.ForeColor = Color.White;
                cStatusMsg.TextAlign = ContentAlignment.MiddleCenter;
                cStatusMsg.BackColor = Color.FromArgb(150, 191, 31, 31);
                cStatusMsg.Visible = true;
                cStatusMsg.Text = "معطل";
                cUnsuspend.Visible = true;
                cSuspend.Visible = false;

            }
            else
            {
                cStatusMsg.Visible = false;
                cUnsuspend.Visible = false;
                cSuspend.Visible = true;

            }

        }
        private void InitializeData()
        {
            using (DatabaseContext db = new DatabaseContext())
                _idImages = IdImage.GetIdImagesByClient(db, _client);

            cName.Text = _client.Name;
            cMobileLbl.Text = _client.Mobile;
            cTelLbl.Text = _client.Tel;
            cFaxLbl.Text = _client.Fax;
            cAddressLbl.Text = _client.Address;
            cNotesLbl.Text = _client.Notes;
            cAddressTopLbl.Text = _client.Address;
            cLastUpdateLbl.Text = _client.LastUpdatedDate.ToString();
            
  
        }

        private void InitializeFp()
        {
            if (String.IsNullOrWhiteSpace(_client.FpTemplate))
            {

                fpCheckImag.Image = Resources.fp;
            }
            else
            {
                fpCheckImag.Image = Resources.fp_succ;

            }
        }


        private void InitializeIdImages()
        {

            foreach (IdImage idImage in _idImages)
            {
                string imageLocation = Utilities.idImagePath() + idImage.ImageName;
                IdListItem idListItem = new IdListItem();
                idListItem.ShowDelBtns = false;
                idListItem.IdImageLocation = imageLocation;
                idListItem.IdNo = idImage.IdNo;
                idListItem.IdType = IdType.GetName(idImage.IdType.ToString());
                idListItem.IdDateIssue = idImage.IdDateIssue.ToString();
                idListItem.IdDateExp = idImage.IdDateExp.ToString();
                idListItem.IdListViewClick += new EventHandler((sender, e) => IdListView_Click(sender, e, imageLocation));

                flowLayoutPanel1.Controls.Add(idListItem);


            }
        }

        private void IdListView_Click(object sender, EventArgs e, string imageLocation)
        {
            using (ImageViewer form = new ImageViewer(imageLocation))
            {
                form.ShowDialog();
                // do what ever with result...
            }
        }

        private void CEdit_Click(object sender, EventArgs e)
        {
            AddClientForm form = new AddClientForm(_client);
            form.Text = _client.Name;
            _tabControl.TabPages.Add(form);
            this.Close();
        }

        private void CPrint_Click(object sender, EventArgs e)
        {

            PrintClass p = new PrintClass();
            p.printClient(_client, _idImages);
        }

        private void CSuspend_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show("هل تريد تعطيل العميل?",
                            "تأكيد التعطيل!",
                            MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                using (var db = new DatabaseContext())
                {
                    _client = _client.Suspend(db);
                    if (_client.IsSuspended == true)
                    {
                        InitializeBtns();
                        DisplayMessage("تعم تعطيل العميل!", true);
                    }
                }
             
            }
        }

        private void CUnsuspend_Click(object sender, EventArgs e)
        {
            var confirmResult = MessageBox.Show("هل تريد تتشيط العميل?",
                                     "تأكيد النشيط!",
                                     MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                using (var db = new DatabaseContext())
                {
                    _client = _client.Unsuspend(db);
                    if (_client.IsSuspended == false)
                    {
                        InitializeBtns();
                        DisplayMessage("تم تنشيط العميل!", true);
                    }
                }
              
            }
        }


        private void DisplayMessage(string message, bool normalMessage)
        {
            try
            {
                Utilities.ShowStatusBar(message, statusBar, normalMessage);
            }
            catch (Exception ex)
            {
                Utilities.ShowStatusBar(ex.Message, statusBar, false);
            }
        }
    }
}
