using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using zenCRM.Helpers;

namespace zenCRM
{
    public partial class ImageViewer : Form
    {
        private string _imageLocation = string.Empty;
        public ImageViewer(string ImageLocation)
        {
            InitializeComponent();
            _imageLocation = ImageLocation;

            LoadImage();
           

        }
        private void LoadImage()
        {
            try
            {
                byte[] encryptedBytes = File.ReadAllBytes(_imageLocation);
                byte[] imageByte = DataEncryption.Decrypt(encryptedBytes, Utilities.EncryptionPhrases["passPhrase"],
                       Utilities.EncryptionPhrases["salt"], Utilities.EncryptionPhrases["initVector"]);

                using (MemoryStream ms = new MemoryStream(imageByte))
                {
                    Image image = Image.FromStream(ms);
                    ImagePb.Image = image;
                }
            }
            catch{}
          

        }

    }
}
