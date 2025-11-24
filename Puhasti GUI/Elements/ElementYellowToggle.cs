using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementYellowToggle : Element
    {

        private string aadress;

        private bool väärtus = false;

        public ElementYellowToggle(int id, string nimi, string aadress, int laius, int kõrgus)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(laius == 0 ? 300 : laius, kõrgus == 0 ? 30 : kõrgus);

            this.nimi = nimi;
            this.aadress = aadress;

            this.id = id;
        }

        public override void Uuenda()
        {
            try
            {
                väärtus = plc.LoeBit(aadress);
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

            valitud = false;
            drawYellowRectangle(väärtus, false, false, g);

            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(nimi, new Font("Roboto", 12), getColorLabel(), kast, sf);

            sf.Alignment = StringAlignment.Far;
            sf.LineAlignment = StringAlignment.Far;
            g.DrawString(väärtus ? "SEES" : "VÄLJAS", new Font("Roboto", 10), getColorLabelUnit(), kast, sf);

            AnimKlikkRender(g);
        }

        public override void Klikk()
        {
            väärtus = !väärtus;
            if (plc != null)
            {
                try
                {
                    plc.KirjutaBit(aadress, väärtus);
                    File.AppendAllText("Logi/" + DateTime.Now.ToString("yyyyMMdd") + ".txt", DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss") + "; " + nimi + "; " + väärtus + ";" + Environment.NewLine, Encoding.UTF8);
                }
                catch (Exception) 
                {
                    setError();
                }
            }
            menüü.elemendid.Clear();

            AnimKlikkStart();
        }

    }
}
