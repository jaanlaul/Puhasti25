using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementMahutiNivoo : Element
    {
        public Color värv;
        public float maht = 0f;
        private Func<Element, bool> updateHandler;
        private Image pilt;

        public ElementMahutiNivoo(int id, string nimi, int laius, int kõrgus, Color värv, Func<Element, bool> updateHandler)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(laius, kõrgus);

            pilt = Image.FromFile("Mahuti loige.png");

            this.nimi = nimi;
            this.updateHandler = updateHandler;
            this.id = id;
            this.värv = värv;
        }
        public override void Uuenda()
        {
            try
            {
                if (updateHandler != null) updateHandler(this);
                if (maht > 100f) maht = 100f;
                if (maht < 0f) maht = 0f;
            }
            catch (Exception) { }
        }

        public override void Joonista(Graphics g)
        {
            int kõrgus = (int)((100 - maht) / 100 * kast.Height);
            g.FillRectangle(new SolidBrush(Color.FromArgb(255, 65, 65, 65)), kast);
            g.FillRectangle(new SolidBrush(Color.FromArgb(255, värv)), kast.X, kast.Y + kõrgus, kast.Width, kast.Height - kõrgus);
            g.DrawImage(pilt, kast);
        }

        public override void Klikk()
        {
            
        }

    }
}
