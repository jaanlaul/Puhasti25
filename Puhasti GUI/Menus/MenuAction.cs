using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Puhasti
{
    class MenuAction : Element
    {
        private string aadress;

        private Func<bool> klikk_handler;

        public MenuAction(string nimi, Func<bool> klikk_handler)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(250, 30);

            this.nimi = nimi;
            this.klikk_handler = klikk_handler;
        }

        public override void Uuenda()
        {
        }

        public override void Joonista(Graphics g)
        {
            StringFormat sf = new StringFormat();

            drawMenuRectangle(true, g);

            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(nimi, new Font("Roboto", 12), new SolidBrush(vajutus ? Color.Black : Color.White), alignTextRect(kast), sf);

            AnimKlikkRender(g);
        }

        public void SetKlikkHandler(Func<bool> klikk_handler)
        {
            this.klikk_handler = klikk_handler;
        }

        public override void Klikk()
        {
            klikk_handler();

            AnimKlikkStart();
           
        }

    }
}
