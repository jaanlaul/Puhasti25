using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class MenuText : Element
    {

        public MenuText(string nimi)
        {
            kast.Location = new Point(100, 100);
            SizeF suurus = MeasureString(nimi, new Font("Roboto", 12), 250);
            kast.Size = new Size(250, suurus.ToSize().Height + 10);
            this.nimi = nimi;
        }

        public override void Uuenda()
        {
        }

        public override void Joonista(Graphics g)
        {
            drawMenuRectangle(false, g);

            g.FillRectangle(new SolidBrush(Color.FromArgb(40, 0, 0, 0)), kast);

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Center;

            g.DrawString(nimi, new Font("Roboto", 12), new SolidBrush(Color.White), alignTextRect(kast), sf);

        }

        public override void Klikk()
        {
        }

        public static SizeF MeasureString(string s, Font font, int width)
        {
            SizeF result;
            using (var image = new Bitmap(1, 1))
            {
                using (var g = Graphics.FromImage(image))
                {
                    result = g.MeasureString(s, font, width);
                }
            }

            return result;
        }

    }
}
