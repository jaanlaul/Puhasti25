using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementButton : Element
    {

        public Color värv = Color.Black;

        private Func<bool> klikkHandler;
        private Func<Element, bool> updateHandler;

        public ElementButton(int id, string nimi, int x, int y, int laius, int kõrgus, Func<bool> klikkHandler)
        {
            kast.Location = new Point(x, y);
            kast.Size = new Size(laius, kõrgus);

            this.nimi = nimi;
            this.klikkHandler = klikkHandler;
            this.id = id;
        }

        public ElementButton(int id, string nimi, int x, int y, int laius, int kõrgus, Func<bool> klikkHandler, Func<Element, bool> updateHandler)
            : this(id, nimi, x, y, laius, kõrgus, klikkHandler)
        {
            this.updateHandler = updateHandler;
        }

        public override void Uuenda()
        {
            try
            {
                if (updateHandler != null) updateHandler(this);
            }
            catch (Exception) {}
        }

        public override void Joonista(Graphics g)
        {
            StringFormat sf = new StringFormat();

            /*g.FillRectangle(new SolidBrush(Color.Black), kast);
            if (hover) g.FillRectangle(new SolidBrush(Color.FromArgb(60, 60, 60)), kast);
            if (vajutus) g.FillRectangle(new SolidBrush(Color.LightGray), kast);*/

            if (klikkHandler == null)
            {
                hover = false;
                vajutus = false;
            }
            valitud = false;

            drawStandardRectangle(false, false, false, g);

            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(nimi, new Font("Roboto", 12), vajutus && !valitud ? colorLabelVajutus : new SolidBrush(värv), alignTextRect(kast), sf);

            AnimKlikkRender(g);
        }

        public void SetKlikkHandler(Func<bool> klikkHandler)
        {
            this.klikkHandler = klikkHandler;
        }

        public override void Klikk()
        {
            try
            {
                if (klikkHandler != null) klikkHandler();
            }
            catch (Exception) { }

            AnimKlikkStart();
        }

    }
}
