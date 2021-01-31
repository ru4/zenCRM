using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace zenCRM.Helpers
{
    public class Utilities
    {
        static Timer statusMsgTimer = new Timer();

        public static string idImagePath()
        {
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData);
            string userFilePath = Path.Combine(localAppData, "zenCRM\\");
            string idImagePath = userFilePath + "IdImages\\";

            //string idImagePath = AppDomain.CurrentDomain.BaseDirectory + "IdImages\\";

            Directory.CreateDirectory(idImagePath);
            return idImagePath;

        }

        public static Dictionary<string, String> EncryptionPhrases = new Dictionary<string, String>
        {
            { "passPhrase", "xCLD=^eTtRsm5C5Q#F" },
            { "salt", "mHG+=TbxTav@Y8jQcB" },
            { "initVector", "XpPDVQxb7Y-WMmqL" },


         };

        public static ImageCodecInfo GetEncoder(ImageFormat format)
        {
            var codecs = ImageCodecInfo.GetImageDecoders();
            foreach (var codec in codecs)
            {
                if (codec.FormatID == format.Guid)
                {
                    return codec;
                }
            }
            return null;
        }

        public static string HashPassword(string input)
        { // Create a function to easily hash passwords
            using (SHA256 sha256Hash = SHA256.Create())
            {
                // ComputeHash - returns byte array  
                byte[] bytes = sha256Hash.ComputeHash(Encoding.UTF8.GetBytes(input));

                // Convert byte array to a string   
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < bytes.Length; i++)
                {
                    builder.Append(bytes[i].ToString("x2"));
                }
                return builder.ToString();
            }// One function to hash using SHA256 with EasyEncryption library, returns a string.
        }




        public static string NormalizeArabic(string text)
        {

            text = Regex.Replace(text, @"[إأٱآا]", "ا");
            text = Regex.Replace(text, @"ى", "ي");
            text = Regex.Replace(text, @"ؤ", "ء");
            text = Regex.Replace(text, @"ئ", "ء");
            text = Regex.Replace(text, @"ة", "ه");

            return text;
        }

        private static JacksiroKe.MdiTabCtrl.TabControl _tabControl;
        public static JacksiroKe.MdiTabCtrl.TabControl tabControl
        {
            get
            {

                return _tabControl;
            }
            set
            {
                _tabControl = value;
                // _tabControl.FocusedChanged += TabControl1_FocusedChanged;
            }

        }


        public static void TabControl1_FocusedChanged(object sender, EventArgs e)
        {
            renderMdiBackground();
        }

        private static void renderMdiBackground()
        {
            if (tabControl.TabPages.Count == 0)
            {

                tabControl.Hide();

            }

        }

        public static void ClearTextBoxes(Control.ControlCollection controls)
        {
            foreach (TextBox tb in controls.OfType<TextBox>())
                tb.Text = string.Empty;

            foreach (RichTextBox tb in controls.OfType<RichTextBox>())
                tb.Text = string.Empty;

            foreach (Control c in controls)
                ClearTextBoxes(c.Controls);
        }
        public static void EnableControls(bool enableControl, params Control[] controls)
        {
            foreach (var control in controls)
            {
                control.Enabled = enableControl;
            }
        }

        public static Bitmap GetImage(byte[] buffer, int width, int height)
        {
            Bitmap output = new Bitmap(width, height);
            Rectangle rect = new Rectangle(0, 0, width, height);
            BitmapData bmpData = output.LockBits(rect, ImageLockMode.ReadWrite, output.PixelFormat);
            IntPtr ptr = bmpData.Scan0;

            Marshal.Copy(buffer, 0, ptr, buffer.Length);
            output.UnlockBits(bmpData);

            return output;
        }


        public static void ShowStatusBar(string message, Controls.StatusBar statusBar, bool type)
        {
            statusMsgTimer.Stop();

            statusBar.Visible = true;
            statusBar.Message = message;
            statusBar.StatusBarForeColor = Color.White;
            if (type)
            {
                statusBar.StatusBarBackColor = Color.FromArgb(79, 208, 154);
                HideStatusBar(statusBar);
            }

            else
                statusBar.StatusBarBackColor = Color.FromArgb(230, 112, 134);

        }

        private static void HideStatusBar(Controls.StatusBar statusBar)
        {
            statusMsgTimer = new Timer();
            statusMsgTimer.Interval = 6000; // it will Tick in 3 seconds
            statusMsgTimer.Tick += (s, e) =>
            {
                statusBar.Visible = false;
                statusMsgTimer.Stop();
            };
            statusMsgTimer.Start();
        }






    }
}
