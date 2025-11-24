using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementPöördklapp : Element
    {

        private string aadress_asend = "SEES";
        private string aadress_man = "MAN";
        private string aadress_veateade = "VIGA";
        private string aadress_käsiasend = "KÄSI";
        private int seadme_id;

        private ElementMootor.Tüüp tüüp;
        private InfoSuund infoSuund;

        private int asend = 0;
        private bool man = false;
        private bool veateade = false;

        public ElementPöördklapp(int id, string nimi, int seadme_id, ElementMootor.Tüüp tüüp, InfoSuund infoSuund)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(40, 40);

            this.nimi = nimi;
            this.seadme_id = seadme_id;
            this.tüüp = tüüp;
            this.infoSuund = infoSuund;

            this.id = id;

            // aadresside allocatimine
            aadress_asend = "D" + (1200 + seadme_id);
            //aadress_asend = "D" + (7596 + seadme_id * 2);
            aadress_man = "H" + TeeBitiAadress(9, 6, seadme_id);
            aadress_veateade = TeeBitiAadress(4012, 8, seadme_id);
            aadress_käsiasend = "D" + (1050 + seadme_id);
        }

        public override void Uuenda()
        {

            try
            {
                asend = plc.LoeInt(aadress_asend) / 60;
                man = plc.LoeBit(aadress_man);
                veateade = plc.LoeBit(aadress_veateade);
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

            drawStandardEllipse(false, man, veateade, g);
            
            ElementMootor.drawElementSymbol(kast, tüüp, false, asend, vajutus, valitud, g);

            switch (infoSuund)
            {
                case InfoSuund.All:
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Near;
                    g.DrawString(asend.ToString("0") + "%", new Font("Roboto", 10), colorLabel, new Rectangle(kast.X, kast.Y + kast.Height, kast.Width, kast.Height), sf);
                    break;
                case InfoSuund.Üleval:
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Far;
                    g.DrawString(asend.ToString("0") + "%", new Font("Roboto", 10), colorLabel, new Rectangle(kast.X, kast.Y - kast.Height, kast.Width, kast.Height), sf);
                    break;
                case InfoSuund.Vasakul:
                    sf.Alignment = StringAlignment.Far;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(asend.ToString("0") + "%", new Font("Roboto", 10), colorLabel, new Rectangle(kast.X - kast.Width, kast.Y, kast.Width, kast.Height), sf);
                    break;
                case InfoSuund.Paremal:
                    sf.Alignment = StringAlignment.Near;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(asend.ToString("0") + "%", new Font("Roboto", 10), colorLabel, new Rectangle(kast.X + kast.Width, kast.Y, kast.Width, kast.Height), sf);
                    break;
            }

            AnimKlikkRender(g);

        }

        public override void Klikk()
        {

            menüü.elemendid.Clear();
            menüü.elemendid.Add(new MenuText(nimi));
            menüü.elemendid.Add(new MenuToggle("Lülita automaatrežiimile", "AUTO", "", nimi, delegate (PLC plc) { return !plc.LoeBit(aadress_man); }, delegate(PLC plc) { return plc.KirjutaBit(aadress_man, false); }));
            menüü.elemendid.Add(new MenuToggle("Lülita käsirežiimile", "KÄSI", "   ", nimi, delegate (PLC plc) { return plc.LoeBit(aadress_man); }, delegate(PLC plc) { return plc.KirjutaBit(aadress_man, true); }, Color.Yellow));
            menüü.elemendid.Add(new MenuSlider("Käsirežiimi asend", aadress_käsiasend, 0, 100, 60));
            menüü.elemendid.Add(new MenuValue("Seadme seisund", aadress_veateade, MenuValue.Tüüp.Bit, "VIGA/OK", ""));
            menüü.arvutaAsukohad(kast);
            menüü.vajabUuendamist = true;

            AnimKlikkStart();

        }

        public enum InfoSuund { Üleval, All, Vasakul, Paremal }

    }
}
