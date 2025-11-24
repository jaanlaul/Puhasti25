using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementCustomAI : ElementAI
    {

        public ElementCustomAI(int id, string nimi, Ühik ühik, ElementGraafik graafik, bool logi) : base(id, nimi, id, "", ühik, graafik, logi)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(65, 38);

            this.nimi = nimi;
            this.formaat = formaat;
            this.ühik = ühik;

            this.id = id;
        }

        public ElementCustomAI(int id, string nimi, Ühik ühik, ElementGraafik graafik, bool logi, int laius)
        : this(id, nimi, ühik, graafik, logi)
        {
            kast.Size = new Size(laius, 38);
        }

        public override void Uuenda()
        {
        }

        public override void Logi()
        {
            if (logi)
            {
                if (!väärtus.Equals("-") && !väärtus.Equals("0") && !väärtus.Equals("N/A"))
                    File.AppendAllText("Log/" + seadme_id + "_" + DateTime.Now.ToString("yyyyMMdd") + ".txt", DateTime.Now.ToString("yyyy-MM-dd H:mm:ss") + ";" + väärtus + Environment.NewLine);
            }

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
            
            drawStandardRectangle(false, false, false, g);

            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Near;
            g.DrawString(väärtus, new Font("Roboto", 15), getColorLabel(), kast, sf);

            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Far;
            g.DrawString(ühik.nimi, new Font("Roboto", 10), getColorLabelUnit(), kast, sf);

            AnimKlikkRender(g);
        }

        public override void Klikk()
        {
            menüü.elemendid.Clear();
            menüü.elemendid.Add(new MenuText(nimi));
            if (graafik != null)
                menüü.elemendid.Add(new MenuAction("Vaata graafikut", delegate () { graafik.SetAI(this, DateTime.Now.AddDays(-1)); return true; }));
            menüü.arvutaAsukohad(kast);

            AnimKlikkStart();
            
        }
        

    }
}
