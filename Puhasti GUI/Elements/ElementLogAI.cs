using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public class ElementLogAI : ElementAI
    {
        private string aadress = "VÄÄRTUS";
        private string aadress_luba_logi = "";

        public ElementLogAI(int id, string nimi, string aadress, string formaat, Ühik ühik, ElementGraafik graafik, string aadress_luba_logi) : base(id, nimi, id, formaat, ühik, graafik, true)
        {
            // aadresside allocatimine
            this.aadress = aadress;
            this.aadress_luba_logi = aadress_luba_logi;
            //this.formaat = formaat;
            //this.graafik = graafik;
        }

        public override void Uuenda()
        {
            try
            {
                float f = plc.LoeFloat(aadress);
                //float f = plc.LoeFloat(aadress);
                if (f > 100000.0 || f < -100000.0)
                {
                    setError();
                    return;
                }

                väärtus = f.ToString(formaat);
                logi = (aadress_luba_logi == "" ? true : plc.LoeBit(aadress_luba_logi));

                resetError();
            }
            catch (Exception ex)
            {
                väärtus = "ERR";
                setError();
            }
        }

        public override void Logi()
        {
            Uuenda();
            if (logi)
            {
                
                File.AppendAllText("Log/" + seadme_id + "_" + DateTime.Now.ToString("yyyyMMdd") + ".txt", DateTime.Now.ToString("yyyy-MM-dd H:mm:ss") + ";" + väärtus + Environment.NewLine);
            }
            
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
                menüü.elemendid.Add(new MenuAction("Vaata graafikut", delegate() { graafik.SetAI(this, DateTime.Now.AddDays(-1)); return true; }));
            //menüü.Add(new MenuText("Siia tuleb kalibreerimine", kast, 2));
            menüü.arvutaAsukohad(kast);

            AnimKlikkStart();
            
        }

        public enum Tüüp { Int16, Int32, Float, Bit }

    }
}
