using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace zenCRM.Controls
{
    class FlatButton : Control
    {
        private SolidBrush textBrush;
        private Rectangle borderRectangle;
        private StringFormat stringFormat = new StringFormat();

        public override Cursor Cursor { get; set; } = Cursors.Hand;


        public float BorderThickness { get; set; } = 2;
        public Color OnMouseDownBackColor { get; set; } = ColorTranslator.FromHtml("#31302b");
        public Color OnMouseUpBackColor { get; set; }  = ColorTranslator.FromHtml("#FFF");
        public Color TextColor { get; set; } = ColorTranslator.FromHtml("#FFF");

        public FlatButton()
        {
            textBrush = new SolidBrush(TextColor);

            stringFormat.Alignment = StringAlignment.Center;
            stringFormat.LineAlignment = StringAlignment.Center;

            this.Paint += FlatButton_Paint;
        }

        private void FlatButton_Paint(object sender, PaintEventArgs e)
        {
            borderRectangle = new Rectangle(0, 0, Width, Height);
            //e.Graphics.DrawRectangle(new Pen(borderBrush, BorderThickness), borderRectangle);
            e.Graphics.DrawString(this.Text, this.Font,  textBrush , borderRectangle, stringFormat);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            base.BackColor = OnMouseDownBackColor;
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            base.BackColor = OnMouseUpBackColor;
        }
    }
}
