using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementPilt : Element
    {

        private string aadress;
        private Image pilt;
       
        private bool error = false;

        public ElementPilt(int id, string nimi, string pilt)
        {
            this.pilt = Image.FromFile(pilt);
            
            kast.Location = new Point(100, 100);

            if (this.pilt != null)
            {
                kast.Size = new Size(this.pilt.Width, this.pilt.Height);
            }

            else
            {
                kast.Size = new Size(100, 100);
            }

            this.nimi = nimi;
            
            this.id = id;
        }

        public override void Uuenda()
        {

        }

        public override void Joonista(Graphics g)
        {

            StringFormat sf = new StringFormat();

            if (valitud) g.FillRectangle(new SolidBrush(Color.Black), kast.Location.X - 5, kast.Location.Y - 5, kast.Size.Width + 10, kast.Size.Height + 10);

            if (pilt != null) g.DrawImage(pilt, kast);
            
            if (error) g.FillRectangle(new SolidBrush(Color.Pink), kast);

            AnimKlikkRender(g);

        }

        public override void Klikk()
        {
            

            AnimKlikkStart();

        }

    }
}
