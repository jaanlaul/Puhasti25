using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementParam : Element
    {

        private string aadress;
        private Tüüp tüüp;
        private string formaat;
        private Ühik ühik;
        private float miinimum;
        private float maksimum;
        private float koef;

        private string väärtus = "N/A";

        public ElementParam(int id, string nimi, string aadress, string formaat, Ühik ühik, float miinimum, float maksimum, float koef, int laius, int kõrgus, Tüüp tüüp)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(laius == 0 ? 400 : laius, kõrgus == 0 ? 30 : kõrgus);

            this.nimi = nimi;
            this.aadress = aadress;
            this.tüüp = tüüp;
            this.formaat = formaat;
            this.ühik = ühik;
            this.miinimum = miinimum;
            this.maksimum = maksimum;
            this.koef = koef;

            this.id = id;
        }

        public override void Uuenda()
        {

            try
            {
                if (tüüp == Tüüp.Float)
                {
                    float f = plc.LoeFloat(aadress) * koef;
                    väärtus = f.ToString(formaat);
                }
                else if (tüüp == Tüüp.Int16)
                {
                    int f = plc.LoeInt(aadress);
                    väärtus = (((float)f) * koef).ToString(formaat);
                }
                else if (tüüp == Tüüp.Int32)
                {
                    int f = plc.LoeDInt(aadress);
                    väärtus = (((float)f) * koef).ToString(formaat);
                }
                resetError();

            }
            catch (Exception ex)
            {
                väärtus = "ERR";
                setError();
            }

        }

        public override void Joonista(Graphics g)
        {

            StringFormat sf = new StringFormat();

            drawStandardRectangle(false, false, false, g);

            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(nimi, new Font("Roboto", 12), getColorLabelUnit(), new Rectangle(kast.Location, new Size(kast.Width - 75, kast.Height)), sf);

            sf.Alignment = StringAlignment.Far;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(väärtus + " " + ühik.nimi, new Font("Roboto", 15), getColorLabel(), kast, sf);

            AnimKlikkRender(g);
        }

        public override void Klikk()
        {
            menüü.elemendid.Clear();
            menüü.elemendid.Add(new MenuKeypad(nimi, aadress, miinimum, maksimum, tüüp, koef, this.kast));
            menüü.arvutaAsukohad(kast);

            AnimKlikkStart();
        }

        public enum Tüüp { Int16, Int32, Float }

    }
}
