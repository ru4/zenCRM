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

        List<ImageFile> imageFiles = new List<ImageFile>();

        string fileDirPath = Utilities.idImagePath();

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



        private void ScanProcess()
        {
            ImageFile image = null;
            this.Focus();
            WIA.ICommonDialog dialog = new WIA.CommonDialog();

            try
            {
                Device scannerDevice = dialog.ShowSelectDevice(WiaDeviceType.ScannerDeviceType, false, false);
                if (scannerDevice != null)
                {

                    IItems scannnerItems = dialog.ShowSelectItems(scannerDevice);

                    if (scannnerItems != null)
                    {
                        foreach (WIA.Item scannnerItem in scannnerItems)
                        {
                            AdjustScannerSettings(scannnerItem, 200);
                            object scanResult = dialog.ShowTransfer(scannnerItem, WIA.FormatID.wiaFormatJPEG, false);
                            image = (ImageFile)scanResult;
                            break;
                        }

                    }


                    if (image != null)
                    {
                        imageFiles.Add(image);

                        var confirmResult = MessageBox.Show("هل تريد تصوير وجهه اخر للهوية؟",
                                        "مواصلة المسح الضوئي",
                                        MessageBoxButtons.YesNo);
                        if (confirmResult == DialogResult.Yes)
                        {
                            ScanProcess();

                        }
                    }

                }
            }
            catch (Exception ex)
            {
                DisplayMessage(ex.Message, false);
            }


        }

        private static void AdjustScannerSettings(IItem scannnerItem, int scanResolutionDPI)
        {
            const string WIA_HORIZONTAL_SCAN_RESOLUTION_DPI = "6147";
            const string WIA_VERTICAL_SCAN_RESOLUTION_DPI = "6148";
         
            SetWIAProperty(scannnerItem.Properties, WIA_HORIZONTAL_SCAN_RESOLUTION_DPI, scanResolutionDPI);
            SetWIAProperty(scannnerItem.Properties, WIA_VERTICAL_SCAN_RESOLUTION_DPI, scanResolutionDPI);

        }

        private static void SetWIAProperty(IProperties properties, object propName, object propValue)
        {
            Property prop = properties.get_Item(ref propName);
            prop.set_Value(ref propValue);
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

                Bitmap bitmap = new Bitmap(img);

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

            //to compress the image
            //var encoderParameters = new EncoderParameters(1);
            //encoderParameters.Param[0] = new EncoderParameter(Encoder.Quality, 75L);


            //finalImage.Save(filePath, ImageFormat.Jpeg);

            using (MemoryStream ms = new MemoryStream())
            {
                finalImage.Save(ms, ImageFormat.Jpeg);
                // Example usage: DecryptBytes(encryptedBytes, "SensitivePhrase", "SodiumChloride");
                byte[] imageByte = DataEncryption.Encrypt(ms.ToArray(), Utilities.EncryptionPhrases["passPhrase"],
                       Utilities.EncryptionPhrases["salt"], Utilities.EncryptionPhrases["initVector"]);


                File.WriteAllBytes(filePath, imageByte);
            }



            idData = new List<string> { filePath, cIdNo.Text, cIdType.SelectedValue.ToString(),
                    cIdDateIssue.Text, cIdDateExp.Text };

            imageFiles = new List<ImageFile>();
            this.Close();
        }



        private void buttonScan_Click(object sender, EventArgs e)
        {
            if (!IdValidation()) return;
            ScanProcess();
            SaveScanedImage();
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


                //bitmap.Save(filePath, ImageFormat.Jpeg);

                using (MemoryStream ms = new MemoryStream())
                {
                    bitmap.Save(ms, ImageFormat.Jpeg);
                    // Example usage: DecryptBytes(encryptedBytes, "SensitivePhrase", "SodiumChloride");
                    byte[] imageByte = DataEncryption.Encrypt(ms.ToArray(), Utilities.EncryptionPhrases["passPhrase"],
                       Utilities.EncryptionPhrases["salt"], Utilities.EncryptionPhrases["initVector"]);


                    File.WriteAllBytes(filePath, imageByte);
                }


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
