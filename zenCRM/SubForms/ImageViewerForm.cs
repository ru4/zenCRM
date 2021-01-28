using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zenCRM
{
    public partial class ImageViewer : Form
    {
        private string _imageLocation = string.Empty;
        public ImageViewer(string ImageLocation)
        {
            InitializeComponent();
            _imageLocation = ImageLocation;

            ImagePb.ImageLocation = _imageLocation;


        }
    }
}
