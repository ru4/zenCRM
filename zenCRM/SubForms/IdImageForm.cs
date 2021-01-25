using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using WIA;
using zenCRM.Helpers;
using zenCRM.Models;

namespace zenCRM
{
    public partial class IdImageForm : Form
    {
        Image mergedImage;

        List<ImageFile> imageFiles = new List<ImageFile>();

        string fileDirPath = Utilities.idImagePath();
        string fileDirPathTemp = Utilities.idImagePathTemp();

        List<string> idData = new List<string>();

        Utilities utilities = new Utilities();
        public IdImageForm()
        {
            InitializeComponent();
            ReInitialize();
        }

        private void ReInitialize()
        {
            Utilities.ClearTextBoxes(this.Controls);
            InitializeComboBox();
            DisplayMessage("أضف هوية للعميل ", true);
            this.ActiveControl = cIdNo;

        }

        private void InitializeComboBox()
        {
            //Build a list
            List<IdType> dataSource = IdType.GetIdTypes();

            //Setup data binding
            cIdType.DataSource = dataSource;
            cIdType.DisplayMember = "Name";
            cIdType.ValueMember = "Value";

            // make it readonly
            cIdType.DropDownStyle = ComboBoxStyle.DropDownList;

            cIdType.SelectedItem = null;
            cIdType.SelectedText = "--اختر--";

        }

        public void ScanImage()
        {


            ScanProcess();
            SaveScanedImage();


        }

        private void ScanProcess()
        {
            this.Focus();
            WIA.ICommonDialog dialog = new WIA.CommonDialog();
            try
            {
                ImageFile image = (ImageFile)dialog.ShowAcquireImage(
                            WiaDeviceType.ScannerDeviceType,
                            WiaImageIntent.ColorIntent,
                            WiaImageBias.MaximizeQuality,
                            FormatID.wiaFormatBMP,
                            false,
                            true,
                            false);


                WIA.ImageProcess myip = new WIA.ImageProcess();  // use to compress jpeg.
                myip.Filters.Add(myip.FilterInfos["Convert"].FilterID);
                myip.Filters[1].Properties["FormatID"].set_Value(WIA.FormatID.wiaFormatJPEG);
                myip.Filters[1].Properties["Quality"].set_Value(80);
                if (image != null)
                {
                    imageFiles.Add(image);

                    var confirmResult = MessageBox.Show("هل تريد تصوير وجه آخر للهوية؟?",
                                    "مواصلة المسح الضوئي",
                                    MessageBoxButtons.YesNo);
                    if (confirmResult == DialogResult.Yes)
                    {
                        ScanProcess();
                        
                    }
                }
            }
            catch (Exception ex)
            {
                DisplayMessage(ex.Message, false);

            }
        }

        private void SaveScanedImage()
        {

            Directory.CreateDirectory(fileDirPath);

            // and then create a new Image from it
            if (!imageFiles.Any()) return;

            string filePath = fileDirPath +
                    DateTime.Now.ToString("yyyyMMddHHmmss.fff") + string.Format(@"{0}.jpg", Guid.NewGuid());


            List<System.Drawing.Bitmap> images = new List<System.Drawing.Bitmap>();

            System.Drawing.Bitmap finalImage = null;

            int width = 0;

            int height = 0;

            foreach (ImageFile image in imageFiles)

            {

                //create a Bitmap from the file and add it to the list
                var imageBytes = (byte[])image.FileData.get_BinaryData();
                var ms = new MemoryStream(imageBytes);
                Image img = Image.FromStream(ms);

                System.Drawing.Bitmap bitmap = new System.Drawing.Bitmap(img);

                //update the size of the final bitmap

     


                height += bitmap.Height;

                width = bitmap.Width > width ? bitmap.Width : width;

                images.Add(bitmap);

            }

            //create a bitmap to hold the combined image

            finalImage = new System.Drawing.Bitmap(width, height);

            //get a graphics object from the image so we can draw on it

            using (System.Drawing.Graphics g = System.Drawing.Graphics.FromImage(finalImage))

            {

                //set background color

                g.Clear(System.Drawing.Color.Black);

                //go through each image and draw it on the final image

                int offset = 0;

                foreach (System.Drawing.Bitmap image in images)

                {

                    g.DrawImage(image,

                    new System.Drawing.Rectangle(0, offset, image.Width, image.Height));

                    offset += image.Height;

                }

            }



            finalImage.Save(filePath);

            idData = new List<string> { filePath, cIdNo.Text, cIdType.SelectedValue.ToString(),
                    cIdDateIssue.Text, cIdDateExp.Text };

            imageFiles = new List<ImageFile>();
            this.Close();
        }

      
        private void buttonScan_Click(object sender, EventArgs e)
        {
            if (!IdValidation()) return;
            ScanImage();
        }

        private void ButtonBrowse_Click(object sender, EventArgs e)
        {
            if (!IdValidation()) return;
            // open file dialog   
            OpenFileDialog open = new OpenFileDialog();
            // image filters  
            open.Filter = "Image Files(*.jpg; *.jpeg; *.gif; *.bmp)|*.jpg; *.jpeg; *.gif; *.bmp";
            if (open.ShowDialog() == DialogResult.OK)
            {

                Bitmap bitmap = new Bitmap(open.FileName);

                string filePath = fileDirPath +
                     DateTime.Now.ToString("yyyyMMddHHmmss.fff") + string.Format(@"{0}.jpg", Guid.NewGuid());


                bitmap.Save(filePath, ImageFormat.Jpeg);

                idData = new List<string> { filePath, cIdNo.Text, cIdType.SelectedValue.ToString(),
                    cIdDateIssue.Text, cIdDateExp.Text };
                this.Close();

            }
        }

        private Boolean IdValidation()
        {
            if (cIdNo.Text.Trim() == "" || cIdType.SelectedValue == null)
            {
                DisplayMessage("قم بتعبئة بيانات الهوية!", false);
                return false;
            }
            try
            {
                Convert.ToDateTime(cIdDateIssue.Text.ToString());
            }
            catch
            {
                DisplayMessage("تاريخ الإصدار غير صحيح!", false);
                return false;
            }

            try
            {
                Convert.ToDateTime(cIdDateExp.Text.ToString());
            }
            catch
            {
                DisplayMessage("تاريخ الإنتهاء غير صحيح!", false);
                return false;
            }

            return true;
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


        public List<string> GetMyResult()
        {
            return idData;
        }

    }
}
