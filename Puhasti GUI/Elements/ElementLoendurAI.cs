using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public class ElementLoendurAI : ElementAI
    {

        private string aadress_väärtus = "VÄÄRTUS";
        private string aadress_veateade = "VEATEADE";
        
        private bool veateade = false;

        private static readonly Random random = new Random();

        // lisatud

        public string loendur = "N/A";
        public string tänane = "N/A";
        private string aadress_summaarne_loendur = "";
        public string aadress_tänane_loendur = "";

        public ElementLoendurAI(int id, string nimi, int seadme_id, string formaat, Ühik ühik, ElementGraafik graafik, bool logi, string aadress_summaarne_loendur, string aadress_tänane_loendur)
            : base(id, nimi, seadme_id, formaat, ühik, graafik, logi)
        {
            this.aadress_summaarne_loendur = aadress_summaarne_loendur;
            this.aadress_tänane_loendur = aadress_tänane_loendur;
            //this.aadress_väärtus = aadress_väärtus;

            // aadresside allocatimine
            aadress_väärtus = "D" + (6000 + seadme_id * 2);
            aadress_veateade = TeeBitiAadress(4025, 0, seadme_id);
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

                int l = plc.LoeDInt(aadress_summaarne_loendur);
                loendur = (l /100).ToString();

                int t = plc.LoeDInt(aadress_tänane_loendur);
                tänane = (t / 100).ToString();

                resetError();
            }
            catch (Exception ex)
            {
                väärtus = "ERR";
                setError();
            }
        }


        public override void Klikk()
        {
            menüü.elemendid.Clear();
            menüü.elemendid.Add(new MenuText(nimi));
            if (graafik != null && logi)
                menüü.elemendid.Add(new MenuAction("Vaata graafikut", delegate() { graafik.SetAI(this, DateTime.Now.AddDays(-1)); return true; }));
            menüü.elemendid.Add(new MenuAction("Vaata loenduri logi", delegate () { System.Diagnostics.Process.Start("C:\\Visualiseerimine\\Loendurid"); return true; }));
            menüü.elemendid.Add(new MenuValue("Summaarne loendur", aadress_summaarne_loendur, MenuValue.Tüüp.Int32_100, "0 000 000", "m³"));
            menüü.elemendid.Add(new MenuValue("Tänane loendur", aadress_tänane_loendur, MenuValue.Tüüp.Int32_100, "          # ##0", "m³"));
            //menüü.Add(new MenuText("Siia tuleb kalibreerimine", kast, 2));
            menüü.arvutaAsukohad(kast);
            menüü.vajabUuendamist = true;

            AnimKlikkStart();

            //System.Diagnostics.Process.Start("C:\\Program Files (x86)\\BlueBox\\BlueBoxSoft.exe");
        }
        

    }
}
