using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using zenCRM.Controls;
using zenCRM.Helpers;
using zenCRM.Models;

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
            InitializeIdImages();


        }

        private void InitializeData()
        {
            _idImages = IdImage.GetIdImagesForClient(_client.UId);
            
            cName.Text = _client.Name;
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
                idListItem.IdDateIssue = idImage.IdDateIssue;
                idListItem.IdDateExp = idImage.IdDateExp;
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
    }
}
