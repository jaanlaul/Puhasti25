using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementOnOffText : Element
    {
        private float fontSize;
        private string aadress;
        private bool showIfOff;
        private bool väärtus = false;
        private Color värv;
        
        public ElementOnOffText(int id, string nimi, float fontSize, string aadress, bool showIfOff, Color värv)
        {
            this.id = id;
            kast.Location = new Point(100, 100);
            Size suurus = MenuText.MeasureString(nimi, new Font("Roboto", fontSize), 500).ToSize();
            kast.Size = new Size(suurus.Width + 10, suurus.Height);
            this.nimi = nimi;
            this.fontSize = fontSize;
            this.aadress = aadress;
            this.showIfOff = showIfOff;
            this.värv = värv;
        }

        public override void Uuenda()
        {
            try
            {
                väärtus = plc.LoeBit(aadress);
                resetError();
            }
            catch (Exception ex)
            {
                setError();
            }
        }

        public override void Joonista(Graphics g)
        {
            if (väärtus && !showIfOff || !väärtus && showIfOff)
            {
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Near;
                sf.LineAlignment = StringAlignment.Center;

                if (error) g.FillRectangle(colorBackError, kast);

                g.DrawString(nimi, new Font("Roboto", fontSize), new SolidBrush(värv), kast, sf);
            }
        }

        public override void Klikk()
        {
            menüü.elemendid.Clear();
        }

    }
}
