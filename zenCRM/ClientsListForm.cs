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
using zenCRM.Properties;

namespace zenCRM
{
    public partial class ClientsListForm : Form
    {
        private List<Client> clients;
        private int clientsCount;
        int currentPage = 0;
        int currentSize = 10;
        double allPagesCount;

        Label noResultsLbl = new Label();

        private JacksiroKe.MdiTabCtrl.TabControl _tabControl = Utilities.tabControl;

        Panel IconPanel = new Panel();
        PictureBox fpIcon = new PictureBox();

        public ClientsListForm()
        {
            InitializeComponent();

            InitializeData();
            populateClients(null, currentPage, currentSize);
            InitializeSearchIcons();

            noResultsLbl.Text = "لا توجد نتائج!";
        }

        private void InitializeData()
        {
           
        }

        private void populateClients(string q, int pagenum, int pagesize)
        {
            if (currentPage < 0) { currentPage = 0; return; }

            var db = new DatabaseContext();
            {
                if (String.IsNullOrWhiteSpace(q))
                {
                    clients = Client.GetClients(db, pagenum, pagesize);
                    clientsCount = Client.GetClients(db).Count();

                }
                else
                {
                    clients = Client.GetClients(db, q, pagenum, pagesize);
                    clientsCount = Client.GetClients(db, q, 0, 0).Count();

                }
            }
            

            nextBtn.Visible = (currentSize * (currentPage + 1)) >= clientsCount ? false : true;

            prevBtn.Visible = currentPage==0 ? false : true;

            flowLayoutPanel1.Controls.Clear();

            foreach (Client client in clients)
            {
                ClientListItem listItem = new ClientListItem();
                listItem.ClinetName = client.Name;
                listItem.ClientAddress = client.Name;
                listItem.IsSuspend = client.IsSuspended;

                flowLayoutPanel1.Controls.Add(listItem);

                listItem.ListItemClick += new EventHandler((sender, e) => listItem_Click(sender, e, client));
            }

            if(clients.Count() == 0) flowLayoutPanel1.Controls.Add(noResultsLbl);

            pageLbl.Text = String.Empty;
            allPagesCount = Math.Ceiling(((double)clientsCount / (double)pagesize));

            if(allPagesCount>0) pageLbl.Text = String.Format("صفحة {0} من {1}", (currentPage + 1).ToString(), (allPagesCount));

            noResultsLbl.Visible = clients.Count() == 0 ? true : false;

        }

        private void listItem_Click(object sender, EventArgs e, Client client)
        {
            ClientDetailsForm form = new ClientDetailsForm(client);
            form.Text = client.Name;
            _tabControl.TabPages.Add(form);
        }
        private void CSearch_Enter(object sender, EventArgs e)
        {
            if (cSearch.ForeColor == Color.Silver)
            {
                cSearch.ForeColor = Color.Black;
                cSearch.Text = "";
            }
        }

        private void CSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cSearch.Text))
            {
                cSearch.ForeColor = Color.Silver;
                cSearch.Text = "ابحث عن عميل..";
            }
        }

        private void InitializeSearchIcons()
        {

            IconPanel.Parent = cSearch;
            IconPanel.Size = new Size(cSearch.Height - 8, cSearch.Height - 8);  // use your numbers!
            IconPanel.Location = new Point(2, 2);
            IconPanel.BackgroundImageLayout = ImageLayout.Zoom;
            IconPanel.BackgroundImage = Resources.search_icon;
            IconPanel.Cursor = Cursors.Default;
            IconPanel.Click += IconPanel_Click;

        }


        void IconPanel_Click(object sender, EventArgs e)
        {
            if (cSearch.ForeColor == Color.Black)
            {
                cSearch.ForeColor = Color.Black;
                cSearch.Text = "";
                populateClients(null, currentPage, currentSize);
            }
            else
            {
                cSearch.Focus();
            }
            // do click stuff
        }

        

        private void CSearch_TextChanged(object sender, EventArgs e)
        {
            IconPanel.BackgroundImage = cSearch.ForeColor == Color.Silver ?
            Resources.search_icon :
            Resources.close_button;
        }

        private void NextBtn_Click(object sender, EventArgs e)
        {
            currentPage = ((currentPage + 1) * currentSize) < clientsCount ?
               (currentPage + 1) : currentPage;

            string q = cSearch.ForeColor == Color.Black ? cSearch.Text : null;
            populateClients(q, currentPage, currentSize);
        }

        private void PrevBtn_Click(object sender, EventArgs e)
        {

            currentPage = (currentPage - 1) >= 0 ? (currentPage - 1) : 0;

            string q = cSearch.ForeColor == Color.Black ? cSearch.Text : null;
            populateClients(q, currentPage, currentSize);
        }

  

        private void CSearch_KeyUp(object sender, KeyEventArgs e)
        {
            
        }

        private void PaginationPanel_Paint(object sender, PaintEventArgs e)
        {

            ControlPaint.DrawBorder(e.Graphics, ClientRectangle,
                                  Color.LightGray, 0, ButtonBorderStyle.None,
                                  Color.LightGray, 1, ButtonBorderStyle.Solid,
                                  Color.LightGray, 0, ButtonBorderStyle.None,
                                  Color.LightGray, 0, ButtonBorderStyle.None);
        }

        private void FpSearch_Click(object sender, EventArgs e)
        {
            using (FingerPrintCheck formfp = new FingerPrintCheck())
            {
                formfp.ShowDialog();
                Client client = formfp.GetMyResult();
                if (client != null)
                {
                    ClientDetailsForm form = new ClientDetailsForm(client);
                    formfp.Text += client.Name; //Declare text for this tab
                    _tabControl.TabPages.Add(form);

                }

            }
        }

        private void CSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = e.SuppressKeyPress = true;
                currentPage = 0;
                populateClients(cSearch.Text, currentPage, currentSize);
            }
        }

        private void refreshBtn_Click(object sender, EventArgs e)
        {
            cSearch.ForeColor = Color.Silver;
            cSearch.Text = "ابحث عن عميل..";

            InitializeSearchIcons();
            currentPage = 0;
            populateClients(null, currentPage, currentSize);
        }
    }
}
