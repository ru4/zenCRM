using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using zenCRM.Models;

namespace zenCRM.Helpers
{
    public class Utilities
    {
        

        //public List<string> idImagesPath = new List<string>();
        //to store id image path with id type

        public static string  idImagePath = AppDomain.CurrentDomain.BaseDirectory + "id_images\\";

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
                statusBar.StatusBarBackColor = Color.FromArgb(79, 208, 154);
            else
                statusBar.StatusBarBackColor = Color.FromArgb(230, 112, 134);

        }

      
        //private void viewImg_Click(object sender, EventArgs e)
        //{
        //    Button btn = (Button)sender;

        //    for (int i = 1; i <= counter; i++)
        //    {
        //        if (btn.Name == ("viewImg_" + i))
        //        {
        //            // When find specific button do what do you want.
        //            //Then exit from loop by break.
        //            PictureBox pictureBox = (PictureBox)_form.Controls.Find("pictureBox_" + i, true)[0];
        //            string imageLocation = pictureBox.ImageLocation;

        //            Process.Start(imageLocation);

        //            break;
        //        }
        //    }
        //}




    }
}
