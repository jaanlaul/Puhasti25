using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementMootor : Element
    {

        private string aadress_sees = "SEES";
        private string aadress_man = "MAN";
        private string aadress_veateade = "VIGA";
        private string aadress_käsiasend = "KÄSI";
        private string aadress_töötunnid = "TT";
        private int seadme_id;
        private double scale = 1;

        private Tüüp tüüp;

        private bool sees = false;
        private bool man = false;
        private bool veateade = false;

        public ElementMootor(int id, string nimi, int seadme_id, Tüüp tüüp)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(40, 40);

            this.nimi = nimi;
            this.seadme_id = seadme_id;

            this.id = id;
            this.tüüp = tüüp;
            

            // aadresside allocatimine
            aadress_sees = TeeBitiAadress(4015, 10, seadme_id);
            aadress_man = "H" + TeeBitiAadress(3, 2, seadme_id);
            aadress_veateade = TeeBitiAadress(4012, 8, seadme_id);
            aadress_käsiasend = "H" + TeeBitiAadress(6, 4, seadme_id);
            aadress_töötunnid = "D" + (6000 + seadme_id * 2);
        }

        public override void Uuenda()
        {

            try
            {
                sees = plc.LoeBit(aadress_sees);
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
            if (tüüp == Tüüp.JahutusVent) scale = 0.5;
            if (tüüp == Tüüp.VäikeMootor) scale = 0.5;

            kast.Size = new Size((int)(40 * scale), (int)(40 * scale));

            StringFormat sf = new StringFormat();
            
            drawStandardEllipse((tüüp == Tüüp.KlappVasakuleParemale || tüüp == Tüüp.KlappÜlesAlla ? false : sees), man, veateade, g);

            drawElementSymbol(kast, tüüp, sees, 0f, vajutus, valitud, g);

            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;

            string tekst = "";
            if (tüüp == Tüüp.Mootor) tekst = "M";
            if (tüüp == Tüüp.VäikeMootor) tekst = "M";
            if (tüüp == Tüüp.Soojendus) tekst = "S";
            if (tüüp == Tüüp.Vent) tekst = "V";
            if (tüüp == Tüüp.VäikeMootor)
            {
                g.DrawString(tekst, new Font("Roboto", 10), getColorLabel(), alignTextRect(kast), sf);
            }
            else
            {
                g.DrawString(tekst, new Font("Roboto", 15), getColorLabel(), alignTextRect(kast), sf);
            }
            AnimKlikkRender(g);

        }

        public override void Klikk()
        {

            menüü.elemendid.Clear();
            menüü.elemendid.Add(new MenuText(nimi));
            menüü.elemendid.Add(new MenuToggle("Lülita automaatrežiimile", "AUTO", "", nimi, delegate (PLC plc) { return !plc.LoeBit(aadress_man); }, delegate(PLC plc) { return plc.KirjutaBit(aadress_man, false); }));
            menüü.elemendid.Add(new MenuToggle("Lülita käsitsi sisse", "SISSE", aadress_käsiasend, nimi, delegate (PLC plc) { return plc.LoeBit(aadress_man) && plc.LoeBit(aadress_käsiasend); }, delegate(PLC plc) { return plc.KirjutaBit(aadress_käsiasend, true) && plc.KirjutaBit(aadress_man, true); }, Color.Yellow));
            menüü.elemendid.Add(new MenuToggle("Lülita käsitsi välja", "VÄLJA", aadress_käsiasend, nimi, delegate (PLC plc) { return plc.LoeBit(aadress_man) && !plc.LoeBit(aadress_käsiasend); }, delegate(PLC plc) { return plc.KirjutaBit(aadress_käsiasend, false) && plc.KirjutaBit(aadress_man, true); }, Color.Yellow));
            menüü.elemendid.Add(new MenuValue("Seadme seisund", aadress_veateade, MenuValue.Tüüp.Bit, "VIGA/OK", ""));
            if (tüüp != Tüüp.Klapp3T && tüüp != Tüüp.KlappVasakuleParemale && tüüp != Tüüp.KlappÜlesAlla)
                menüü.elemendid.Add(new MenuValue("Töötunde", aadress_töötunnid, MenuValue.Tüüp.Int32, "0", "h"));
            //menüü.Add(new MenuValue("Käiviti tagasiside", "H0.0", MenuValue.Tüüp.Bit, "KÄIB/-", "", kast, 4));
            menüü.arvutaAsukohad(kast);
            menüü.vajabUuendamist = true;

            AnimKlikkStart();

        }

        public static Point getCenterPoint(Rectangle kast)
        {
            return new Point(kast.Left + kast.Width / 2, kast.Top + kast.Height / 2);
        }

        public static Point createPointOnCircle(Point center, int radius, int angle)
        {
            return new Point(center.X + (int)(radius * Math.Cos(angle * Math.PI / 180)), center.Y + (int)(radius * Math.Sin(angle * Math.PI / 180)));
        }

        public static void drawElementSymbol(Rectangle kast, Tüüp tüüp, bool sees, float asendProtsentides, bool vajutus, bool valitud, Graphics g)
        {

            Point[] points = new Point[] { };
            Point center = getCenterPoint(kast);
            int r = kast.Height / 2;

            switch (tüüp)
            {
                case Tüüp.JahutusVent:
                        points = new Point[] {
                        createPointOnCircle(center, r, 90),
                        createPointOnCircle(center, r, 210),
                        createPointOnCircle(center, r, 330)
                    };
                    break;
                case Tüüp.PumpAlla:
                    points = new Point[] {
                        createPointOnCircle(center, r, 90),
                        createPointOnCircle(center, r, 210),
                        createPointOnCircle(center, r, 330)
                    };
                    break;
                case Tüüp.PumpÜles:
                    points = new Point[] {
                        createPointOnCircle(center, r, 270),
                        createPointOnCircle(center, r, 30),
                        createPointOnCircle(center, r,150)
                    };
                    break;
                case Tüüp.PumpVasakule:
                    points = new Point[] {
                        createPointOnCircle(center, r, 180),
                        createPointOnCircle(center, r, 300),
                        createPointOnCircle(center, r, 60)
                    };
                    break;
                case Tüüp.PumpParemale:
                    points = new Point[] {
                        createPointOnCircle(center, r, 0),
                        //createPointOnCircle(center, r, 20),
                        createPointOnCircle(center, r, 120),
                        createPointOnCircle(center, r, 240)
                    };
                    break;
                case Tüüp.KlappÜlesAlla:
                case Tüüp.KlappVasakuleParemale:
                    float nurk = asendProtsentides / 100 * 90;
                    if (tüüp == Tüüp.KlappVasakuleParemale) nurk += 90;
                    if (sees) nurk += 90;
                    sees = false;
                    int nurkNorm = 14;
                    points = new Point[] {
                        createPointOnCircle(center, r, 0 + nurkNorm - (int)nurk),
                        createPointOnCircle(center, r, 180 - nurkNorm - (int)nurk),
                        createPointOnCircle(center, r, 180 + nurkNorm - (int)nurk),
                        createPointOnCircle(center, r, 360 - nurkNorm - (int)nurk)
                    };
                    break;
                case Tüüp.Klapp3T:
                    sees = false;
                    float asend = asendProtsentides / 100;
                    if (sees) asend = 1f;
                    if (asend > 0.5f) asend -= 0.1f;
                    sees = false;
                    int nurkMax = 18;
                    int nurkMin = 0;
                    int nurk0 = (int)(nurkMax * (1 - asend));
                    int nurk1 = nurkMax - nurk0;
                    int rToru = (int)(r * Math.Cos((270 + nurkMax) * Math.PI / 180));
                    int rToru0 = (int)(r * Math.Cos((270 + nurk0) * Math.PI / 180));
                    int rToru1 = rToru - rToru0;
                    points = new Point[] {
                        createPointOnCircle(center, r, 270 - nurkMax),
                        createPointOnCircle(center, r, 270 + nurkMax),
                        createPointOnCircle(center, rToru, 0),
                        createPointOnCircle(center, rToru, 180)
                    };
                    g.FillPolygon(vajutus && !valitud ? colorLabelVajutus : colorSymbol, points);
                    points = new Point[] {
                        createPointOnCircle(center, r, 90 - nurk0),
                        createPointOnCircle(center, r, 90 + nurk0),
                        createPointOnCircle(center, rToru0, 180),
                        createPointOnCircle(center, rToru0, 0)
                    };
                    g.FillPolygon(vajutus && !valitud ? colorLabelVajutus : colorSymbol, points);
                    points = new Point[] {
                        createPointOnCircle(center, r, 0 - nurk1),
                        createPointOnCircle(center, r, 0 + nurk1),
                        createPointOnCircle(center, rToru1, 90),
                        createPointOnCircle(center, rToru1, 270)
                    };
                    g.FillPolygon(vajutus && !valitud ? colorLabelVajutus : colorSymbol, points);
                    points = new Point[] {
                        createPointOnCircle(center, r / 2, 0),
                        createPointOnCircle(center, r / 2, 90),
                        createPointOnCircle(center, rToru, 180),
                        createPointOnCircle(center, r / 2, 270)
                    };
                    //g.FillPolygon(vajutus && !valitud ? colorLabelVajutus : colorSymbol, points);
                    break;

            }

            if (points.Length > 0) g.FillPolygon(vajutus && !valitud ? colorLabelVajutus : (sees ? colorSymbolRun : colorSymbol), points);

        }

        public enum Tüüp { Vent, PumpAlla, PumpÜles, PumpVasakule, PumpParemale, Soojendus, KlappÜlesAlla, KlappVasakuleParemale, Klapp3T, Mootor, JahutusVent, VäikeMootor }

    }
}
