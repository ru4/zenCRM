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
    public partial class ClientDetails : Form
    {
        private Client _client = new Client();
        private IQueryable<IdImage> _idImages;
        private JacksiroKe.MdiTabCtrl.TabControl _tabControl = Utilities.tabControl;

        public ClientDetails(Client client)
        {
            InitializeComponent();

            _client = client;
            InitializeData();
            InitializeFp();
            InitializeIdImages();
        }

        private void InitializeData()
        {
            _idImages = IdImage.GetIdImagesForClient(_client.UId);
            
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
                string imageLocation = Utilities.idImagePath + idImage.ImageName;
                IdListItem idListItem = new IdListItem();
                idListItem.ShowDelBtns = false;
                idListItem.IdImageLocation = imageLocation;                
                idListItem.IdNo = idImage.IdNo;
                idListItem.IdType = IdType.GetName(idImage.IdType.ToString());
                idListItem.IdDateIssue = idImage.IdDateIssue.ToString();
                idListItem.IdDateExp = idImage.IdDateExp.ToString();
                //.ListItemClick += new EventHandler((sender, e) => listItem_Click(sender, e, client));
                //idListItem.IdListDelClick += new EventHandler((sender, e) => IdListDel_Click(sender, e, idData));
                idListItem.IdListViewClick += new EventHandler((sender, e) => IdListView_Click(sender, e, imageLocation));

                flowLayoutPanel1.Controls.Add(idListItem);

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

        private void CEdit_Click(object sender, EventArgs e)
        {
            AddClient form = new AddClient(_client);
            form.Text = _client.Name;
            _tabControl.TabPages.Add(form);
            this.Close();
         }

        private void CPrint_Click(object sender, EventArgs e)
        {

            PrintClass p = new PrintClass();
            p.printClient(_client, _idImages);
        }
    }
}
