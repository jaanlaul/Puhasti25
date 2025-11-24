using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementCustomValue : Element
    {
        
        private string formaat;
        private Ühik ühik;
        private float koef;

        public string väärtus = "N/A";
        private bool sees = false;

        public ElementCustomValue(int id, string nimi, Ühik ühik)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(65, 38);

            this.nimi = nimi;
            this.formaat = formaat;
            this.ühik = ühik;
            this.koef = koef;

            this.id = id;
        }

        public ElementCustomValue(int id, string nimi, Ühik ühik, int laius)
        : this(id, nimi, ühik)
        {
            kast.Size = new Size(laius, 38);
        }

        public override void Uuenda()
        {
        }

        public void Määra(string väärtus, bool error)
        {
            this.väärtus = väärtus;
            this.error = error;
        }

        public void Määra(string väärtus, Ühik ühik, bool error)
        {
            this.Määra(väärtus, error);
            this.ühik = ühik;
        }

        public override void Joonista(Graphics g)
        {

            StringFormat sf = new StringFormat();
            
            drawStandardRectangle(sees, false, false, g);

            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Near;
            g.DrawString(väärtus, new Font("Roboto", 15), getColorLabel(), kast, sf);

            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Far;
            g.DrawString(ühik.nimi, new Font("Roboto", 12), getColorLabelUnit(), kast, sf);

            AnimKlikkRender(g);
        }

        public override void Klikk()
        {
            menüü.elemendid.Clear();
            menüü.elemendid.Add(new MenuText(nimi));
            menüü.arvutaAsukohad(kast);

            AnimKlikkStart();
            
        }
        

    }
}
