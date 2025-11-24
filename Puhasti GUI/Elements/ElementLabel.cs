using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementLabel : Element
    {
        private float fontSize;

        public ElementLabel(int id, string nimi, float fontSize)
        {
            this.id = id;
            kast.Location = new Point(100, 100);
            Size suurus = MenuText.MeasureString(nimi, new Font("Roboto", fontSize), 500).ToSize();
            kast.Size = new Size(suurus.Width + 10, suurus.Height);
            this.nimi = nimi;
            this.fontSize = fontSize;
        }

        public override void Uuenda()
        {
        }

        public override void Joonista(Graphics g)
        {
            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Center;

            g.DrawString(nimi, new Font("Roboto", fontSize), new SolidBrush(Color.Black), kast, sf);
        }

        public override void Klikk()
        {
            menüü.elemendid.Clear();
        }

    }
}
