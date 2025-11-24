using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class MenuValue : Element
    {
        private string aadress;
        private Tüüp tüüp;
        private string formaat;
        private string ühik;

        private string väärtus = "?";

        public MenuValue(string nimi, string aadress, Tüüp tüüp, string formaat, string ühik)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(250, 30);

            this.nimi = nimi;
            this.aadress = aadress;
            this.tüüp = tüüp;
            this.formaat = formaat;
            this.ühik = ühik;
        }

        public override void Uuenda()
        {
            try
            {
                // boolean
                if (tüüp == Tüüp.Bit)
                {
                    bool b = plc.LoeBit(aadress);
                    string[] jupid = formaat.Split('/');
                    väärtus = (b ? jupid[0] : (jupid.Length > 1 ? jupid[1] : "-"));
                }
                else if (tüüp == Tüüp.Float)
                {
                    float f = plc.LoeFloat(aadress);
                    väärtus = f.ToString(formaat);
                }
                else if (tüüp == Tüüp.Int16)
                {
                    int f = plc.LoeInt(aadress);
                    väärtus = f.ToString(formaat);
                }
                else if (tüüp == Tüüp.Int32)
                {
                    int f = plc.LoeDInt(aadress);
                    väärtus = f.ToString(formaat);
                }
                else if (tüüp == Tüüp.Int32_100)
                {
                    double f = plc.LoeDInt(aadress);
                    väärtus = (f / 100).ToString(formaat);
                }

            }
            catch (Exception ex)
            {
                väärtus = "ERR";
            }

        }

        public override void Joonista(Graphics g)
        {

            StringFormat sf = new StringFormat();

            drawMenuRectangle(false, g);

            g.FillRectangle(new SolidBrush(Color.FromArgb(40, 0, 0, 0)), kast);

            Rectangle datakast = new Rectangle(kast.X + 4, kast.Y + 4, 95, 22);
            g.FillRectangle(new SolidBrush(Color.DarkGray), datakast);

            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(väärtus, new Font("Roboto", 12), new SolidBrush(Color.Black), alignTextRect(datakast), sf);

            sf.Alignment = StringAlignment.Far;
            sf.LineAlignment = StringAlignment.Far;
            g.DrawString(ühik, new Font("Roboto", 8), new SolidBrush(Color.Black), alignTextRect(datakast), sf);

            Rectangle tekstikast = new Rectangle(kast.X + 105, kast.Y + 2, 190, 26);

            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(nimi, new Font("Roboto", 11), new SolidBrush(Color.White), alignTextRect(tekstikast), sf);

        }
        

        public override void Klikk()
        {
            
        }

        public enum Tüüp { Int16, Int32, Int32_100, Float, Bit }

    }
}
