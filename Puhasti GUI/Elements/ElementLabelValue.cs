using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementLabelValue : Element
    {

        private string aadress;
        private Tüüp tüüp;
        private string formaat;
        private string silt;
        private Ühik ühik;
        private float koef;

        public string väärtus = "N/A";
        private bool sees = false;

        public ElementLabelValue(int id, string nimi, string aadress, Tüüp tüüp, string formaat, float koef, Ühik ühik, string silt)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(205, 25);

            this.nimi = nimi;
            this.aadress = aadress;
            this.tüüp = tüüp;
            this.formaat = formaat;
            this.ühik = ühik;
            this.koef = koef;
            this.silt = silt;
            this.id = id;
        }

        public ElementLabelValue(int id, string nimi, string aadress, Tüüp tüüp, string formaat, float koef, Ühik ühik, string silt, int laius)
        : this(id, nimi, aadress, tüüp, formaat, koef, ühik, silt)
        {
            kast.Size = new Size(laius, 25);
        }

        public override void Uuenda()
        {

            try
            {
                if (tüüp == Tüüp.Bit)
                {
                    bool b = plc.LoeBit(aadress);
                    sees = b;
                    string[] jupid = formaat.Split('/');
                    väärtus = (b ? jupid[0] : (jupid.Length > 1 ? jupid[1] : "-"));
                }
                else if (tüüp == Tüüp.Float)
                {
                    float f = plc.LoeFloat(aadress) * koef;
                    väärtus = f.ToString(formaat);
                }
                else if (tüüp == Tüüp.Int16)
                {
                    float f = (float)plc.LoeInt(aadress) * koef;
                    väärtus = f.ToString(formaat);
                }
                else if (tüüp == Tüüp.Int32)
                {
                    float f = (float)plc.LoeDInt(aadress) * koef;
                    väärtus = f.ToString(formaat);
                }

                resetError();

            }
            catch (Exception ex)
            {
                setError();
            }

        }

        public override void Joonista(Graphics g)
        {

            StringFormat sf = new StringFormat();
            
            drawStandardRectangle(sees, false, false, g);

            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(silt + " " + väärtus + " " + ühik.nimi, new Font("Roboto", 12), getColorLabel(), kast, sf);

            //sf.Alignment = StringAlignment.Center;
            //sf.LineAlignment = StringAlignment.Far;
            //g.DrawString(ühik.nimi, new Font("Roboto", 10), getColorLabelUnit(), kast, sf);

            AnimKlikkRender(g);
        }

        public override void Klikk()
        {
            menüü.elemendid.Clear();
            menüü.elemendid.Add(new MenuText(nimi));
            menüü.arvutaAsukohad(kast);

            AnimKlikkStart();
            
        }

        public enum Tüüp { Int16, Int32, Float, Bit }

    }
}
