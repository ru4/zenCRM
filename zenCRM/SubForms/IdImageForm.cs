using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;
using WIA;
using zenCRM.Helpers;
using zenCRM.Models;

namespace zenCRM
{
    public partial class IdImageForm : Form
    {

        string fileDirPath = Utilities.idImagePath;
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

            WIA.ICommonDialog dialog = new WIA.CommonDialog();


            //First item starts with 1 not 0

            //gets image from scanner
            //ImageFile image = (ImageFile)dialog.ShowTransfer(item, FormatID.wiaFormatJPEG, true);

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
                    image = myip.Apply(image);



                    Directory.CreateDirectory(fileDirPath);

                    // and then create a new Image from it

                    string filePath = fileDirPath +
                            DateTime.Now.ToString("yyyyMMddHHmmss.fff") + string.Format(@"{0}.jpg", Guid.NewGuid());


                    image.SaveFile(filePath);

                    idData = new List<string> { filePath, cIdNo.Text, cIdType.SelectedValue.ToString(),
                    cIdDateIssue.Text, cIdDateExp.Text };

                    //utilities.showImage(idData, flowLayoutPanel1, this);
                    this.Close();

                }
                DisplayMessage("لم يتم اضافة الهوية!", false);


            }
            catch (Exception ex)
            {
                DisplayMessage(ex.Message, false);

            }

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
