using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementGrupp : Element
    {

        public ElementGrupp(int id, string nimi, int laius, int kõrgus)
        {
            this.id = id;
            kast.Location = new Point(100, 100);
            kast.Size = new Size(laius, kõrgus);
            this.nimi = nimi;
        }

        public override void Uuenda()
        {
        }

        public override void Joonista(Graphics g)
        {
            g.DrawRectangle(new Pen(Color.Gray, 2), kast);

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Near;

            g.DrawString(nimi, new Font("Roboto", 12, FontStyle.Bold), new SolidBrush(Color.Black), kast, sf);
        }

        public override void Klikk()
        {
        }

    }
}
