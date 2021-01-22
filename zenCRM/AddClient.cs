using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Linq;
using zenCRM.Models;
using zenCRM.Helpers;
using zenCRM.Properties;
using System.IO;
using SubSonic.DataProviders;
using System.Transactions;
using System.Data;
using SubSonic.Repository;
using zenCRM.Controls;

namespace zenCRM
{
    public partial class AddClient : Form
    {
        private string _cName;
        private string _cFpTemplate;

        private IQueryable<Client> clients;

        Client _client = new Client();

        private string fpTemplate;
        public List<List<string>> idDataList = new List<List<string>>();

        Utilities utilities = new Utilities();

        public AddClient(Client client)
        {
            InitializeComponent();
            _client = client;

            ReInitialize();
            InitializeEdit();
            DisplayMessage("أضف بيانات العميل", true);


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
            cMobile.Text = _client.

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
            clients = Client.GetClients();

        }
        private void InitializeFp()
        {
            if (fpTemplate == null)
            {

                fpCheckImag.Image = Resources.fp; ;
                fpCheckImag.Cursor = Cursors.Default;

            }
            else
            {
                fpCheckImag.Image = Resources.fp_succ;
                fpCheckImag.Cursor = Cursors.Hand;
            }
        }

        private void InitializeIdImages()
        {
            if (idDataList.Count == 0) return;
            flowLayoutPanel2.Controls.OfType<IdListItem>().ToList().ForEach(idListItem => idListItem.Dispose());

            foreach (List<string> idData in idDataList)
            {
                IdListItem idListItem = new IdListItem();
                idListItem.IdImageLocation = idData[0];
                idListItem.IdNo = idData[1];
                idListItem.IdType = IdType.GetName(idData[2]);
                idListItem.IdDateIssue = idData[3];
                idListItem.IdDateExp = idData[4];
                //.ListItemClick += new EventHandler((sender, e) => listItem_Click(sender, e, client));
                idListItem.IdListDelClick += new EventHandler((sender, e) => IdListDel_Click(sender, e, idData[0]));
                idListItem.IdListViewClick += new EventHandler((sender, e) => IdListView_Click(sender, e, idData[0]));

                flowLayoutPanel2.Controls.Add(idListItem);

                //utilities.showImage(idData, flowLayoutPanel2, this);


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
                File.Delete(imageLocation);

                //myList.Add(new List<string> { imageLocation, idType });
                idDataList.RemoveAll(subList => subList.Contains(imageLocation));
                InitializeIdImages();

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

                fpTemplate = formfp.GetMyResult();
                InitializeFp();
                // do what ever with result...
            }
        }

        private void CSave_Click(object sender, EventArgs e)
        {
            IDataProvider provider = Database.provider;

            Client client = new Client();
            Client resultClient;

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

            if (_cFpTemplate != null) client.FpTemplate = _cFpTemplate;

            client.CreatedDate = DateTime.Now;
            client.LastUpdatedDate = DateTime.Now;

            client.UId = Guid.NewGuid().ToString();

            //id images
            foreach (List<string> idData in idDataList)
            {
                IdImage idImage = new IdImage();
                idImage.ClientUId = client.UId;
                idImage.ImageName = Path.GetFileName(idData[0]);
                idImage.IdNo = idData[1];
                idImage.IdType = Int32.Parse(idData[2]);
                idImage.IdDateIssue = idData[3];
                idImage.IdDateExp = idData[4];
                idImages.Add(idImage);


            }

            using (SharedDbConnectionScope sharedConnectionScope = new SharedDbConnectionScope(provider))
            {
                using (IDbTransaction ts = sharedConnectionScope.CurrentConnection.BeginTransaction())
                {
                    foreach (IdImage idImage in idImages)
                    {
                        idImage.Save();
                    }
                    resultClient = client.Save();

                    ts.Commit();
                }
            }



            if (resultClient != null)
            {
                DisplayMessage("تم اضافة العميل!", true);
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
            if (fpTemplate == null) return;

            var confirmResult = MessageBox.Show("هل تريد حذف البصمة?",
                                     "تأكيد الحذف!",
                                     MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                fpTemplate = null;
                InitializeFp();
            }
            else
            {
                // If 'No', do something here.
            }


        }
    }
}
