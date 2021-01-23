using libzkfpcsharp;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;
using zenCRM.Models;
using zenCRM.Helpers;
using zenCRM.Properties;
using zenCRM.Controls;

namespace zenCRM
{

    public partial class FingerPrintCheck : Form
    {
        ClientListItem clientListItem = new ClientListItem();
        private List<Client> _clients = new List<Client>();
        private JacksiroKe.MdiTabCtrl.TabControl _tabControl;

        Thread captureThread = null;

        zkfp fpInstance = new zkfp();
        IntPtr FormHandle = IntPtr.Zero; // To hold the handle of the form
        bool bIsTimeToDie = false;

        byte[] FPBuffer;   // Image Buffer


        byte[] RegTmp = new byte[2048];
        byte[] CapTmp = new byte[2048];
        int cbCapTmp = 2048;
        int iFid = 1;

        const int MESSAGE_CAPTURED_OK = 0x0400 + 6;




        private int mfpWidth = 0;
        private int mfpHeight = 0;


        public FingerPrintCheck(JacksiroKe.MdiTabCtrl.TabControl tabControl)
        {
            InitializeComponent();
            using (var db = new DatabaseContext())
                _clients = Client.GetClients(db);

            _tabControl = tabControl;

            InitializeFpDevices();

        }
        private void InitializeFpDevices()
        {

            int initializeCallBackCode = fpInstance.Initialize();
            if (zkfp.ZKFP_ERR_OK == initializeCallBackCode)
            {
                int nCount = fpInstance.GetDeviceCount();




                // CONNECT DEVICE

                #region -------- CONNECT DEVICE --------

                int openDeviceCallBackCode = fpInstance.OpenDevice(0);
                if (zkfp.ZKFP_ERR_OK != openDeviceCallBackCode)
                {
                    DisplayMessage($"Uable to connect with the device! (Return Code: {openDeviceCallBackCode} )", false);
                    return;
                }


                byte[] paramValue = new byte[4];
                int size = 4;

                //fpInstance.GetParameters

                fpInstance.GetParameters(1, paramValue, ref size);
                zkfp2.ByteArray2Int(paramValue, ref mfpWidth);

                size = 4;
                fpInstance.GetParameters(2, paramValue, ref size);
                zkfp2.ByteArray2Int(paramValue, ref mfpHeight);

                FPBuffer = new byte[mfpWidth * mfpHeight];

                //FPBuffer = new byte[fpInstance.imageWidth * fpInstance.imageHeight];

                captureThread = new Thread(new ThreadStart(DoCapture));
                captureThread.IsBackground = true;
                captureThread.Start();


                bIsTimeToDie = false;

                string devSN = fpInstance.devSn;
                lblDeviceStatus.Text = "متصل: " + devSN;
                DisplayMessage("إضعط بصبعك على جهاز البصمة للتحقق", true);



                #endregion

            }
            else
                DisplayMessage("فشلت تهيئة جهاز البصمة " + FingerPrintDeviceUtilities.DisplayDeviceErrorByCode(initializeCallBackCode) + " !! ", false);

        }

        [DllImport("user32.dll", EntryPoint = "SendMessageA")]
        public static extern int SendMessage(IntPtr hwnd, int wMsg, IntPtr wParam, IntPtr lParam);

        private void DoCapture()
        {
            try
            {
                while (!bIsTimeToDie)
                {
                    cbCapTmp = 2048;
                    int ret = fpInstance.AcquireFingerprint(FPBuffer, CapTmp, ref cbCapTmp);

                    if (ret == zkfp.ZKFP_ERR_OK)
                    {
                        SendMessage(FormHandle, MESSAGE_CAPTURED_OK, IntPtr.Zero, IntPtr.Zero);
                    }
                    Thread.Sleep(100);
                }
            }
            catch { }

        }

        protected override void DefWndProc(ref Message m)
        {
            switch (m.Msg)
            {
                case MESSAGE_CAPTURED_OK:
                    {

                        panel1.Controls.Remove(clientListItem);

                        DisplayFingerPrintImage();

                        if (!_clients.Any())
                        {
                            DisplayMessage(MessageManager.msg_FP_UnidentifiedFingerPrint, false);
                            return;
                        }
                        foreach (Client client in _clients)
                        {
                            if (String.IsNullOrWhiteSpace(client.FpTemplate)) continue;

                            RegTmp = zkfp.Base64String2Blob(client.FpTemplate);

                            int ret = fpInstance.Match(CapTmp, RegTmp);
                            if (90 < ret)
                            {
                                clientListItem = new ClientListItem();
                                clientListItem.ClinetName = client.Name;
                                clientListItem.IsSuspend = client.IsSuspended;
                                clientListItem.ClientAddress = client.Name;
                                clientListItem.ListItemClick += new EventHandler((sender, e) => listItem_Click(sender, e, client));
                                panel1.Controls.Add(clientListItem);

                                DisplayMessage("%"+ret + " [" + client.Name + "]", true);
                                return;
                            }


                        }
                        DisplayMessage("فشل التحقق!", false);
                    }
                    break;
                default:
                    base.DefWndProc(ref m);
                    break;
            }
        }

        private void DisplayFingerPrintImage()
        {
            // NORMAL METHOD >>>

            //Bitmap fingerPrintImage = Utilities.GetImage(FPBuffer, fpInstance.imageWidth, fpInstance.imageHeight);
            //Rectangle cropRect = new Rectangle(0, 0, pbxImage2.Width / 2, pbxImage2.Height / 2);
            //Bitmap target = new Bitmap(cropRect.Width, cropRect.Height);
            //using (Graphics g = Graphics.FromImage(target))
            //{
            //    g.DrawImage(fingerPrintImage, new Rectangle(0, 0, target.Width, target.Height), cropRect, GraphicsUnit.Pixel);
            //}
            //this.pbxImage2.Image = target;



            // OPTIMIZED METHOD
            MemoryStream ms = new MemoryStream();
            BitmapFormat.GetBitmap(FPBuffer, mfpWidth, mfpHeight, ref ms);
            Bitmap bmp = new Bitmap(ms);
            this.picFPImg.Image = bmp;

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

        private void FingerPrintCheck_Load(object sender, EventArgs e) { FormHandle = this.Handle; }


        private void listItem_Click(object sender, EventArgs e, Client client)
        {
            this.Close();
            ClientDetails form = new ClientDetails(client);
            form.Text = client.Name;
            _tabControl.TabPages.Add(form);
        }

        private void FingerPrintCheck_FormClosing(object sender, FormClosingEventArgs e)
        {
            bIsTimeToDie = true;
            fpInstance.Clear();
            fpInstance.Finalize();

            fpInstance.CloseDevice();
            if (captureThread != null) captureThread.Abort();

        }
    }
}
