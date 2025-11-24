using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public class ElementAI : Element
    {

        private string aadress_väärtus = "VÄÄRTUS";
        private string aadress_veateade = "VEATEADE";
        public int seadme_id;
        
        public string väärtus = "N/A";
        private bool veateade = false;
        
        public string formaat;
        public Ühik ühik;

        public bool logi = false;
        public ElementGraafik graafik;

        public Color graafikuVärv = Color.Red;

        private static readonly Random random = new Random();

        public ElementAI(int id, string nimi, int seadme_id, string formaat, Ühik ühik, ElementGraafik graafik, bool logi)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(85, 38);

            this.nimi = nimi;
            this.formaat = formaat;
            this.ühik = ühik;
            this.seadme_id = seadme_id;
            this.logi = logi;
            this.graafik = graafik;
            this.id = id;

            // aadresside allocatimine
            aadress_väärtus = "D" + (6000 + seadme_id * 2);
            aadress_veateade = TeeBitiAadress(4025, 0, seadme_id);

            // DEBUG - random värvi genereerimine
            graafikuVärv = Color.FromArgb(random.Next(0, 200), random.Next(0, 200), random.Next(0, 200));

            // lisa graafikute loetelusse
            if (logi) graafik.addAI(this);
        }

        public override void Uuenda()
        {
            try
            {
                float f = plc.LoeFloat(aadress_väärtus);
                if (f > 100000.0 || f < -100000.0)
                {
                    setError();
                    return;
                }

                väärtus = f.ToString(formaat);
                veateade = plc.LoeBit(aadress_veateade);

                resetError();
            }
            catch (Exception ex)
            {
                väärtus = "ERR";
                setError();
            }
        }

        public virtual void Logi()
        {
            if (logi)
            {
                Uuenda();
                File.AppendAllText("Log/" + seadme_id + "_" + DateTime.Now.ToString("yyyyMMdd") + ".txt", DateTime.Now.ToString("yyyy-MM-dd H:mm:ss") + ";" + väärtus + Environment.NewLine);
            }
            
        }

        public override void Joonista(Graphics g)
        {

            StringFormat sf = new StringFormat();

            drawStandardRectangle(false, false, veateade, g);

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
            if (graafik != null && logi)
                menüü.elemendid.Add(new MenuAction("Vaata graafikut", delegate() { graafik.SetAI(this, DateTime.Now.AddDays(-1)); return true; }));
            //menüü.Add(new MenuText("Siia tuleb kalibreerimine", kast, 2));
            menüü.arvutaAsukohad(kast);

            AnimKlikkStart();
            
        }

        public enum Tüüp { Int16, Int32, Float, Bit }

    }
}
