using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementSagedusmuundur : Element
    {

        private string aadress_sees = "SEES";
        private string aadress_man = "MAN";
        private string aadress_veateade = "VIGA";
        private string aadress_käsiasend = "KÄSI";
        private string aadress_kiirus_man = "KIIRUS_MAN";
        private string aadress_kiirus_käsiasend = "KIIRUS_KÄSI";
        private string aadress_status_hz = "STATUS_HZ";
        private string aadress_töötunnid = "TT";
        private string aadress_reset = "RESET";
private int seadme_id;

        private ElementMootor.Tüüp tüüp;
        private InfoSuund infoSuund;

        private bool sees = false;
        private bool man = false;
        private bool kiirusMan = false;
        private bool veateade = false;
        private string kiirusString = "?";
        private int kiirusInt = 0;
        private int maxKiirus = 50;
        private int koefitsent = 1;
        private string ühik = "Hz";

        public ElementSagedusmuundur(int id, string nimi, int seadme_id, ElementMootor.Tüüp tüüp, InfoSuund infoSuund, int maxKiirus, int koefitsent, string ühik)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(40, 40);

            this.nimi = nimi;
            this.seadme_id = seadme_id;
            this.tüüp = tüüp;
            this.infoSuund = infoSuund;
            this.id = id;
            this.maxKiirus = maxKiirus;
            this.koefitsent = koefitsent;
            this.ühik = ühik;

            // aadresside allocatimine
            aadress_sees = TeeBitiAadress(4015, 10, seadme_id);
            aadress_man = "H" + TeeBitiAadress(3, 2, seadme_id);
            aadress_veateade = TeeBitiAadress(4012, 8, seadme_id);
            aadress_reset = TeeBitiAadress(4037, 8, seadme_id);
            aadress_käsiasend = "H" + TeeBitiAadress(6, 4, seadme_id);
            aadress_kiirus_man = "H" + TeeBitiAadress(9, 6, seadme_id);
            aadress_kiirus_käsiasend = "D" + (1050 + seadme_id);
            //aadress_status_hz = "D" + (7596 + seadme_id * 2);
            aadress_status_hz = "D" + (1200 + seadme_id);
            aadress_töötunnid = "D" + (3000 + seadme_id * 2);
        }

        public override void Uuenda()
        {

            try
            {
                sees = plc.LoeBit(aadress_sees);
                man = plc.LoeBit(aadress_man);
                kiirusMan = plc.LoeBit(aadress_kiirus_man);
                veateade = plc.LoeBit(aadress_veateade);
                //kiirusFloat = plc.LoeFloat(aadress_status_hz);
                kiirusInt = plc.LoeInt(aadress_status_hz);
                kiirusString = (kiirusInt / koefitsent).ToString();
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
            drawStandardEllipse(sees, man || kiirusMan, veateade, g);

            ElementMootor.drawElementSymbol(kast, tüüp, sees, kiirusInt, vajutus, valitud, g);

            if (infoSuund == InfoSuund.Keskel)
            {
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(kiirusString, new Font("Roboto", 10), vajutus && !valitud ? colorLabel : (sees ? colorBackRun : colorBack), kast, sf);
            }

            switch (infoSuund)
            {
                case InfoSuund.All:
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Near;
                    g.DrawString(kiirusString + " " + ühik, new Font("Roboto", 11), colorLabel, new Rectangle(kast.X, kast.Y + kast.Height, kast.Width, kast.Height), sf);
                    break;
                case InfoSuund.Üleval:
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Far;
                    g.DrawString(kiirusString + " " + ühik, new Font("Roboto", 11), colorLabel, new Rectangle(kast.X, kast.Y - kast.Height, kast.Width, kast.Height), sf);
                    break;
                case InfoSuund.Vasakul:
                    sf.Alignment = StringAlignment.Far;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(kiirusString + " " + ühik, new Font("Roboto", 11), colorLabel, new Rectangle(kast.X - kast.Width, kast.Y, kast.Width, kast.Height), sf);
                    break;
                case InfoSuund.Paremal:
                    sf.Alignment = StringAlignment.Near;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(kiirusString + " " + ühik, new Font("Roboto", 11), colorLabel, new Rectangle(kast.X + kast.Width, kast.Y, kast.Width, kast.Height), sf);
                    break;
            }

            string tekst = "";
            if (tüüp == ElementMootor.Tüüp.Mootor) tekst = "M";
            if (tüüp == ElementMootor.Tüüp.Soojendus) tekst = "S";
            if (tüüp == ElementMootor.Tüüp.Vent) tekst = "V";
            g.DrawString(tekst, new Font("Roboto", 15), getColorLabel(), kast, sf);

            AnimKlikkRender(g);

        }

        public override void Klikk()
        {

            menüü.elemendid.Clear();
            menüü.elemendid.Add(new MenuText(nimi));
            menüü.elemendid.Add(new MenuToggle("Lülita automaatrežiimile", "AUTO", "", nimi, delegate (PLC plc) { return !plc.LoeBit(aadress_man); }, delegate(PLC plc) { menüü.vajabUuendamist = true; return plc.KirjutaBit(aadress_man, false); }));
            menüü.elemendid.Add(new MenuToggle("Lülita käsitsi sisse", "SISSE", aadress_käsiasend, nimi, delegate (PLC plc) { return plc.LoeBit(aadress_man) && plc.LoeBit(aadress_käsiasend); }, delegate(PLC plc) { menüü.vajabUuendamist = true; return plc.KirjutaBit(aadress_käsiasend, true) && plc.KirjutaBit(aadress_man, true); }, Color.Yellow));
            menüü.elemendid.Add(new MenuToggle("Lülita käsitsi välja", "VÄLJA", aadress_käsiasend, nimi, delegate (PLC plc) { return plc.LoeBit(aadress_man) && !plc.LoeBit(aadress_käsiasend); }, delegate(PLC plc) { menüü.vajabUuendamist = true; return plc.KirjutaBit(aadress_käsiasend, false) && plc.KirjutaBit(aadress_man, true); }, Color.Yellow));
            menüü.elemendid.Add(new MenuToggle("Lülita kiirus autorežiimile", "AUTO", "", nimi, delegate (PLC plc) { return !plc.LoeBit(aadress_kiirus_man); }, delegate(PLC plc) { menüü.vajabUuendamist = true; return plc.KirjutaBit(aadress_kiirus_man, false); }));
            menüü.elemendid.Add(new MenuToggle("Lülita kiirus käsirežiimile", "KÄSI", "   ", nimi, delegate (PLC plc) { return plc.LoeBit(aadress_kiirus_man); }, delegate(PLC plc) { menüü.vajabUuendamist = true; return plc.KirjutaBit(aadress_kiirus_man, true); }, Color.Yellow));
            //menüü.elemendid.Add(new MenuSlider("Käsirežiimi asend", aadress_kiirus_käsiasend, 0, 2300, 1));
            menüü.elemendid.Add(new MenuSlider("Käsirežiimi asend", aadress_kiirus_käsiasend, 0, maxKiirus, koefitsent));
            menüü.elemendid.Add(new MenuValue("Seadme seisund", aadress_veateade, MenuValue.Tüüp.Bit, "VIGA/OK", ""));
            if (veateade)  // 
                menüü.elemendid.Add(new MenuToggle("Eemalda veateade", "RESET", aadress_reset, nimi, delegate (PLC plc) { return plc.LoeBit(aadress_veateade); }, delegate (PLC plc) { menüü.vajabUuendamist = true; return plc.KirjutaBit(aadress_reset, true); }, Color.Red));
            if (tüüp != ElementMootor.Tüüp.Klapp3T && tüüp != ElementMootor.Tüüp.KlappVasakuleParemale && tüüp != ElementMootor.Tüüp.KlappÜlesAlla)
                menüü.elemendid.Add(new MenuValue("Töötunde", aadress_töötunnid, MenuValue.Tüüp.Int32, "0", "h"));
            //menüü.Add(new MenuValue("Käiviti tagasiside", "H0.0", MenuValue.Tüüp.Bit, "KÄIB/-", ""));
            menüü.arvutaAsukohad(kast);
            menüü.vajabUuendamist = true;

            AnimKlikkStart();
            this.Uuenda();

        }

        public enum InfoSuund { Keskel, Üleval, All, Vasakul, Paremal }

    }
}
