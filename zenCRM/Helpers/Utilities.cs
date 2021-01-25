using System;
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
        public static string loginMessage = "بيانات الدخول خاطئة!";

        public static string idImagePath()
        {
            string idImagePath = AppDomain.CurrentDomain.BaseDirectory + "id_images\\";
            Directory.CreateDirectory(idImagePath);
            return idImagePath;

        }
        public static string idImagePathTemp()
        {
            string idImagePathTemp = AppDomain.CurrentDomain.BaseDirectory + "id_images_temp\\";
            Directory.CreateDirectory(idImagePathTemp);
            return idImagePathTemp;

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


        public static JacksiroKe.MdiTabCtrl.TabControl tabControl { get; set; }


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
            var t = new Timer();
            t.Interval = 3000; // it will Tick in 3 seconds
            t.Tick += (s, e) =>
            {
                statusBar.Visible = false;
                t.Stop();
            };
            t.Start();
        }






    }
}
