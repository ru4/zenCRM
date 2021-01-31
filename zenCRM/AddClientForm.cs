using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using zenCRM.Models;
using zenCRM.Helpers;
using zenCRM.Properties;
using System.IO;
using System.Data;
using zenCRM.Controls;
using Microsoft.EntityFrameworkCore.Storage;
using zenCRM.Classes;

namespace zenCRM
{
    public partial class AddClientForm : Form
    {
        private string _cName;

        private JacksiroKe.MdiTabCtrl.TabControl _tabControl = Utilities.tabControl;

        private List<Client> clients = new List<Client>();

        //for edit client
        Client _client;
        public List<IdImage> _idImages = new List<IdImage>();
        //

        private string fpTemplate;
        public List<List<string>> idDataList = new List<List<string>>();

        Utilities utilities = new Utilities();

        public AddClientForm(Client client)
        {
            InitializeComponent();
            _client = client;

            using (DatabaseContext db = new DatabaseContext())
                _idImages = IdImage.GetIdImagesByClient(db, _client);

            ReInitialize();

            InitializeEdit();

            DisplayMessage("تعديل بيانات العميل", true);


        }
        public AddClientForm()
        {
            InitializeComponent();

            ReInitialize();
            DisplayMessage("أضف بيانات العميل", true);

        }

        private void ReInitialize()
        {

            idDataList = new List<List<string>>();
            fpTemplate = null;
            this.ActiveControl = cName;

            InitializeTextboxIcons();
            InitializeData();
            PopulateIdImages();
            InitializeFp();

            Utilities.ClearTextBoxes(this.Controls);

        }

        private void ResetTextboxIcon(PictureBox picIcon, TextBox txtParent)
        {
            picIcon.Parent = txtParent;
            picIcon.Location = new Point(0, 2);
            picIcon.Height = txtParent.Height - 8;
        }

        private void InitializeTextboxIcons()
        {
            // Initialize textboxes icons
            ResetTextboxIcon(picIcoName, cName);
            ResetTextboxIcon(picIcoMobile, cMobile);
            ResetTextboxIcon(picIcoPhone, cTel);
            ResetTextboxIcon(picIcoFax, cFax);
            ResetTextboxIcon(picIcoLocation, cAddress);
            ResetTextboxIcon(picIcoNotes, cNotes);
            // Adjust icon height for multiline textbox
            picIcoNotes.Height = cAddress.Height - 8;
        }

        private void InitializeEdit()
        {
            cName.Text = _client.Name;
            cMobile.Text = _client.Mobile;
            cTel.Text = _client.Tel;
            cFax.Text = _client.Fax;
            cAddress.Text = _client.Address;
            cNotes.Text = _client.Notes;
            fpTemplate = _client.FpTemplate;

            InitializeFp();
            PopulateIdImagesEdit();
            PopulateIdImages();

        }
        private void PopulateIdImagesEdit()
        {
            foreach (IdImage idImage in _idImages)
            {
                string imageLocation = Utilities.idImagePath() + idImage.ImageName;

                idDataList.Add(new List<string>{ imageLocation, idImage.IdNo, idImage.IdType.ToString(),
                    idImage.IdDateIssue.ToString(), idImage.IdDateExp.ToString() });
            }
        }


        private void InitializeData()
        {
            using (DatabaseContext db = new DatabaseContext())
                clients = Client.GetClients(db);

        }
        private void InitializeFp()
        {
            if (String.IsNullOrWhiteSpace(fpTemplate))
            {

                fpCheckImag.Image = Resources.fp;
                fpCheckImag.Cursor = Cursors.Default;
                cFpReg.Text = "إضافة بصمة";
            }
            else
            {
                fpCheckImag.Image = Resources.fp_succ;
                fpCheckImag.Cursor = Cursors.Hand;
                cFpReg.Text = "تعديل بصمة";

            }
        }

        private void PopulateIdImages()
        {
            flowLayoutPanel1.Controls.OfType<IdListItem>().ToList().ForEach(idListItem => idListItem.Dispose());
            if (idDataList.Count == 0) return;
            foreach (List<string> idData in idDataList)
            {
                IdListItem idListItem = new IdListItem();
                idListItem.IdImageLocation = idData[0];
                idListItem.IdNo = idData[1];
                idListItem.IdType = IdType.GetName(idData[2]);
                idListItem.IdDateIssue = idData[3];
                idListItem.IdDateExp = idData[4];
                idListItem.IdListDelClick += new EventHandler((sender, e) => IdListDel_Click(sender, e, idData[0]));
                idListItem.IdListViewClick += new EventHandler((sender, e) => IdListView_Click(sender, e, idData[0]));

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
        private void IdListDel_Click(object sender, EventArgs e, string imageLocation)
        {
            var confirmResult = MessageBox.Show("هل تريد حذف العنصر?",
                                     "تأكيد الحذف!",
                                     MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {

                //delete fom db if exisit
                using (var db = new DatabaseContext())
                {
                    string imageName = Path.GetFileName(imageLocation);
                    IdImage.Delete(db, imageName);

                    File.Delete(imageLocation);
                    idDataList.RemoveAll(subList => subList.Contains(imageLocation));
                    PopulateIdImages();

                }
            }
            else
            {

            }

        }


        private void CFpReg_Click(object sender, EventArgs e)
        {
            using (FingerPrintForm formfp = new FingerPrintForm(clients))
            {
                formfp.ShowDialog();

                fpTemplate = String.IsNullOrWhiteSpace(formfp.GetMyResult()) ? fpTemplate : formfp.GetMyResult();
                InitializeFp();
                // do what ever with result...
            }
        }

        private void CSave_Click(object sender, EventArgs e)
        {
            Client client;
            Boolean isAddNew = false;
            if (_client == null)
            {
                client = new Client();
                client.CreatedDate = DateTime.Now;
                client.UId = Guid.NewGuid().ToString();
                isAddNew = true;
            }
            else client = _client;

            _cName = cName.Text;
            client.Name = _cName;
            client.NameNormalizeArabic = Utilities.NormalizeArabic(_cName);
            client.FpTemplate = fpTemplate;
            client.Mobile = cMobile.Text;
            client.Tel = cTel.Text;
            client.Fax = cFax.Text;
            client.Address = cAddress.Text;
            client.Notes = cNotes.Text;
            client.LastUpdatedDate = DateTime.Now;
            client.IsSynced = false;

            Client newClient = ClientClass.AddOrUpdateClient(client, idDataList, isAddNew);
            if (newClient != null)
            {

                if (isAddNew) DisplayMessage("تم إضافة العميل!", true);
                else
                {
                    ClientDetailsForm form = new ClientDetailsForm(_client);
                    form.Text = _client.Name;
                    _tabControl.TabPages.Add(form);
                    this.Close();
                    return;
                }
                InitializeData();
                ReInitialize();

            }
            else DisplayMessage("حدث خطأ!", false);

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

        private void CIdImageAdd_Click(object sender, EventArgs e)
        {
            using (IdImageForm form = new IdImageForm())
            {
                List<string> idData = new List<string>();
                form.ShowDialog();
                idData = form.GetMyResult();
                if (idData.Count == 0) return;
                idDataList.Add(idData);

                PopulateIdImages();

                // do what ever with result...
            }

        }

        private void FpCheckImag_Click(object sender, EventArgs e)
        {

            if (String.IsNullOrWhiteSpace(fpTemplate)) return;

            var confirmResult = MessageBox.Show("هل تريد حذف البصمة?",
                                     "تأكيد الحذف!",
                                     MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                using (var db = new DatabaseContext())
                {
                    fpTemplate = null;
                    if (_client.DeleteFp(db).FpTemplate == null)
                    {
                        InitializeFp();
                        DisplayMessage("تم حذف البصمة!", true);

                    }
                }

            }
            else
            {
                // If 'No', do something here.
            }


        }
    }
}
