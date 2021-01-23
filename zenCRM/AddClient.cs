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

namespace zenCRM
{
    public partial class AddClient : Form
    {
        private string _cName;
        private string _cFpTemplate;

        private JacksiroKe.MdiTabCtrl.TabControl _tabControl = Utilities.tabControl;

        private List<Client> clients = new List<Client>();

        //for edit client
        Client _client;
        public List<IdImage> _idImages = new List<IdImage>();
        //

        private string fpTemplate;
        public List<List<string>> idDataList = new List<List<string>>();

        Utilities utilities = new Utilities();

        public AddClient(Client client)
        {
            InitializeComponent();
            _client = client;
            using (var db = new DatabaseContext())
                _idImages = IdImage.GetIdImagesForClient(db, _client.UId);

            ReInitialize();

            InitializeEdit();
            DisplayMessage("تعديل بيانات العميل", true);


        }
        public AddClient()
        {
            InitializeComponent();

            ReInitialize();
            DisplayMessage("أضف بيانات العميل", true);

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
            populateIdImagesEdit();
            InitializeIdImages();

        }
        private void populateIdImagesEdit()
        {
            foreach(IdImage idImage in _idImages)
            {
                string imageLocation = Utilities.idImagePath() + idImage.ImageName;

                idDataList.Add(new List<string>{ imageLocation, idImage.IdNo, idImage.IdType.ToString(),
                    idImage.IdDateIssue.ToString(), idImage.IdDateExp.ToString() });
            }
        }
        private void ReInitialize()
        {


            idDataList = new List<List<string>>();
            fpTemplate = null;
            this.ActiveControl = cName;

            InitializeData();
            InitializeFp();

            Utilities.ClearTextBoxes(this.Controls);
            InitializeIdImages();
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

        private void InitializeIdImages()
        {
            flowLayoutPanel2.Controls.OfType<IdListItem>().ToList().ForEach(idListItem => idListItem.Dispose());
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

                flowLayoutPanel2.Controls.Add(idListItem);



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
                    InitializeIdImages();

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

                fpTemplate =  String.IsNullOrWhiteSpace(formfp.GetMyResult()) ? fpTemplate : formfp.GetMyResult();
                InitializeFp();
                // do what ever with result...
            }
        }

        private void CSave_Click(object sender, EventArgs e)
        {

            Client client = _client != null ? _client: new Client();
            client.UId = _client != null ? _client.UId :  Guid.NewGuid().ToString();

            Client resultClient = null;

            List<IdImage> idImages = new List<IdImage>();


            _cName = cName.Text;
            _cFpTemplate = fpTemplate;

            //client
            if (!String.IsNullOrWhiteSpace(_cName))
            {
                client.Name = _cName;
                client.NameNormalizeArabic = Utilities.NormalizeArabic(_cName);
            }
            else { DisplayMessage("أضف اسما!", false); return; }

            if (!String.IsNullOrWhiteSpace(fpTemplate)) client.FpTemplate = _cFpTemplate;

            client.Mobile = cMobile.Text;
            client.Tel = cTel.Text;
            client.Fax = cFax.Text;
            client.Address = cAddress.Text;
            client.Notes = cNotes.Text;

            if(_client == null) client.CreatedDate = DateTime.Now;

            client.LastUpdatedDate = DateTime.Now;



            //id images
            foreach (List<string> idData in idDataList)
            {
                string imageName = Path.GetFileName(idData[0]);
                using (var db = new DatabaseContext())
                    if (IdImage.Get(db, imageName) != null) continue;

                IdImage idImage = new IdImage();
                idImage.UId = Guid.NewGuid().ToString();
                idImage.ClientUId = client.UId;
                idImage.ImageName = imageName;
                idImage.IdNo = idData[1];
                idImage.IdType = Int32.Parse(idData[2]);
                idImage.IdDateIssue = Convert.ToDateTime(idData[3]);
                idImage.IdDateExp = Convert.ToDateTime(idData[4]);
                idImages.Add(idImage);


            }


            
            using (DatabaseContext db = new DatabaseContext())
            using (var transaction = db.Database.BeginTransaction())
            {
                
                    foreach (IdImage idImage in idImages)
                    {
                        idImage.Save(db);
                    }

                    resultClient = _client != null ? client.Update(db) : client.Save(db);

                    transaction.Commit();
               
            }




            if (resultClient != null)
            {

                if (_client == null) DisplayMessage("تم إضافة العميل!", true);
                else
                {
                    ClientDetails form = new ClientDetails(_client);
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

                InitializeIdImages();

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
