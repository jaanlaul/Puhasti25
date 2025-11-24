using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Net;
using Newtonsoft.Json;
using System.Diagnostics;

namespace Puhasti
{
    public partial class Form1 : Form
    {
        Random rnd = new Random();

        PLC plc;

        List<Leht> lehed = new List<Leht>();

        Menüü menüü;

        public Leht leht;

        bool tööta = true;
        DateTime logiaeg = DateTime.Now;
        public static bool logitud;
        public int x3;
        public int y3;
        public int x4;
        public int y4;

        ElementSagedusmuundur Pump_06PU03;
        ElementSagedusmuundur Pump_06PU04;
        ElementSagedusmuundur Pump_06PU03R;
        ElementSagedusmuundur Pump_06PU04R;
        ElementDisabledMootor Disabled_06PU03;
        ElementDisabledMootor Disabled_06PU04;
        ElementLogAI Filter1_keskmestatud;
        ElementLogAI Filter2_keskmestatud;
        ElementLogAI Filter1_protsessi_number;
        ElementLogAI Filter2_protsessi_number;
        ElementLogAI Filter1_kemikaali_number;
        ElementLogAI Filter2_kemikaali_number;
        ElementGraafik graafik;

        string LiigmudaProtsess;

        System.Threading.Thread uuendamine;
        //System.Threading.Thread jääksoojus;
        System.Threading.Thread loendurid_thread;

        Dictionary<String, Element> jk = new Dictionary<String, Element>();

        //bool run = true;
        //int step = 0; <

        public Form1()
        {
            // esialgne init
            InitializeComponent();

            // näita rakendust täisekraanil
            //this.TopMost = true;
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            //SetStyle(ControlStyles.SupportsTransparentBackColor, true);

            // plc instance'i tegemine
            plc = new PLC_FINS();
            //plc = new PLC_FINS2();
            //plc = new PLC_Dummy();
            //PLC.setInstance(plc);
            //plc = PLC.getInstance(); // muuta PLC klassi sees

            // menüü instance'i tegemine
            menüü = Menüü.getInstance();

            // joonistamise puhver jms seaded
            this.SetStyle(
                ControlStyles.AllPaintingInWmPaint |
                ControlStyles.UserPaint |
                ControlStyles.DoubleBuffer,
                true);

        }

        private void finSanalog1_Load(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            // lehed
            lehed.Add(new Leht("Pealeht", "Taust.png", 0));
            lehed.Add(new Leht("Graafik", null, 1));
            //lehed.Add(new Leht("Puhasti seaded", null, 2));


            // aktiivne leht
            leht = lehed[0];
            leht.Näita();

            // ühikud graafiku jaoks
            Ühik ühikKraadTselsius = new Ühik("°C", -5f, 165f);
            Ühik ühikBar = new Ühik("bar", 0f, 10f);
            Ühik ühikMilliBar = new Ühik("mmBar", -600f, 200f);
            Ühik ühikAeratsiooniMilliBar = new Ühik("mmBar", 0f, 500f);
            Ühik ühikBar1 = new Ühik("bar", 0f, 1f);
            Ühik ühikSek = new Ühik("sek", 0f, 3600f);
            Ühik ühikMinut = new Ühik("min", 0f, 3600f);
            Ühik ühikNull = new Ühik("", 0f, 0f);
            Ühik ühikProtsent = new Ühik("%", 0f, 100f);
            Ühik ühikKuupmeeter = new Ühik("m³", 0f, 100f);
            Ühik ühikMikroSiemens = new Ühik("µS/cm", 0f, 100f);
            Ühik ühikHerts = new Ühik("Hz", 0f, 100f);
            Ühik ühikKelvin = new Ühik("K", 0f, 50f);
            Ühik ühikKuupmeetritTunnis = new Ühik("m³/h", 0f, 100f);
            Ühik ühikKuupmeetritTunnis1 = new Ühik("m³/h", -40f, 40f);
            Ühik ühikLiitritTunnis = new Ühik("l/h", 0f, 6000f);
            Ühik ühikKilovatt = new Ühik("kW", 0f, 3000f);
            Ühik ühikKilogrammiTunnis = new Ühik("kg/h", 0f, 8000f);
            Ühik ühikMegavattTund = new Ühik("MWh", 0f, 2000f);
            Ühik ühikTonn = new Ühik("t", 0f, 2000f);
            Ühik ühikPartsPerMillion = new Ühik("ppm", 0f, 12f);
            Ühik ühikMilliVolt = new Ühik("mV", -200f, 600f);
            Ühik ühikpH = new Ühik("pH", 0f, 14f);
            Ühik ühikMeeter = new Ühik("m", 0f, 6f);
            Ühik ühikLäbilaskvus = new Ühik("LMH/bar", 0f, 600f);
            Ühik ühikTMP = new Ühik("mmBar", -100f, 100f);
            Ühik ühikID = new Ühik("Tsükli ID", 0f, 40f);
            Ühik ühikID1 = new Ühik("Kemikaali ID", 0f, 10f);
            Ühik ühikKuivaine = new Ühik("g/l", 0f, 20f);

            // ühikute graafiku jooned
            ühikKraadTselsius.graafikJooned = new float[4] { 0f, 50f, 100f, 150f };
            ühikBar.graafikJooned = new float[1] { 5f };
            ühikMilliBar.graafikJooned = new float[3] { -100f, 0f, 100f };
            ühikKuupmeetritTunnis1.graafikJooned = new float[3] { -20f, 0f, 20f };

            // graafikuelemendi ettevalmistamine
            //ElementGraafik graafik = new ElementGraafik(900, "Graafik", this.Width - 400, this.Height - 200, lehed[1], this);
            //lehed[1].elemendid.Add(graafik);


            graafik = new ElementGraafik(900, "Graafik", this.Width - 400, this.Height - 200, lehed[1], this);
            lehed[1].elemendid.Add(graafik);


            // PEALEHT

            lehed[0].elemendid.Add(new ElementGrupp(450, "Flotomuda", 210, 192));
            lehed[0].elemendid.Add(new ElementGrupp(451, "Aeroobne muda", 210, 192));
            lehed[0].elemendid.Add(new ElementGrupp(452, "Liigmuda eraldamine", 210, 192));
            lehed[0].elemendid.Add(new ElementGrupp(453, "", 210, 230));
            lehed[0].elemendid.Add(new ElementGrupp(454, "Filtratsioon", 280, 1110));




            // mahuti nivood
            lehed[0].elemendid.Add(new ElementMahutiNivoo(50, "Ühtlustusmahuti nivoo", 50, 150, Color.FromArgb(255, 43, 44, 124),  //(255, 205, 194, 166)
                delegate (Element element) { ((ElementMahutiNivoo)element).maht = plc.LoeFloat("D6004") / 6.43f * 100f; return true; }));

            lehed[0].elemendid.Add(new ElementMahutiNivoo(51, "Koagulandimahuti nivoo", 25, 85, Color.FromArgb(255, 221, 121, 7),
                delegate (Element element) { ((ElementMahutiNivoo)element).maht = plc.LoeFloat("D6006") / 18f * 100f; return true; }));
            //delegate(Element element) 
            //{
            //    //bool punane = false;
            //    if (plc.LoeBit("4022.2")) // v6
            //    {
            //        ((ElementMahutiNivoo)element).maht = 60.0f;
            //    }
            //    else
            //    {
            //        ((ElementMahutiNivoo)element).maht = 80.0f;
            //    }

            //    if (plc.LoeBit("4022.4")) // hhl
            //    {
            //        ((ElementMahutiNivoo)element).maht = 100.0f;
            //        //punane = true;
            //    }

            //    if (!plc.LoeBit("4022.3")) // lll
            //    {
            //        ((ElementMahutiNivoo)element).maht = 40.0f;
            //        //punane = true;
            //    }
            //    //((ElementMahutiNivoo)element).värv = (punane ? Color.Red : Color.FromArgb(255, 11, 85, 158));
            //    return true;
            //}));

            //lehed[0].elemendid.Add(new ElementMahutiNivoo(52, "Liivafiltri vahemahuti nivoo", 26, 95, Color.FromArgb(255, 11, 85, 158),
            //    delegate(Element element) { ((ElementMahutiNivoo)element).maht = plc.LoeFloat("D6016") / 12f * 100f; return true; }));

            lehed[0].elemendid.Add(new ElementMahutiNivoo(53, "Aeroobse muda nivoo", 50, 190, Color.FromArgb(255, 155, 116, 104), //(255, 125, 80, 14)
                delegate (Element element) { ((ElementMahutiNivoo)element).maht = plc.LoeFloat("D6074") / 50f * 100f; return true; }));

            lehed[0].elemendid.Add(new ElementMahutiNivoo(54, "Flotomuda nivoo", 50, 300, Color.FromArgb(255, 155, 116, 104),
                delegate (Element element) { ((ElementMahutiNivoo)element).maht = plc.LoeFloat("D6070") / 120f * 100f; return true; }));

            lehed[0].elemendid.Add(new ElementMahutiNivoo(55, "Filtratsioonimahuti 1 nivoo", 20, 90, Color.FromArgb(255, 155, 116, 104),
                delegate (Element element) { ((ElementMahutiNivoo)element).maht = plc.LoeFloat("D6080") / 3.18f * 100f; return true; }));

            lehed[0].elemendid.Add(new ElementMahutiNivoo(56, "Filtratsioonimahuti 2 nivoo", 20, 90, Color.FromArgb(255, 155, 116, 104),
                delegate (Element element) { ((ElementMahutiNivoo)element).maht = plc.LoeFloat("D6082") / 3.18f * 100f; return true; }));

            lehed[0].elemendid.Add(new ElementMahutiNivoo(57, "Lamellsetiti 2 nivoo", 10, 80, Color.FromArgb(255, 155, 116, 104),
                delegate (Element element) { ((ElementMahutiNivoo)element).maht = plc.LoeFloat("D6018") / 4.5f * 100f; return true; }));

            lehed[0].elemendid.Add(new ElementMahutiNivoo(58, "Lamellsetiti 3 nivoo", 10, 80, Color.FromArgb(255, 155, 116, 104),
                delegate (Element element) { ((ElementMahutiNivoo)element).maht = plc.LoeFloat("D6020") / 4.5f * 100f; return true; }));

            lehed[0].elemendid.Add(new ElementMahutiNivoo(59, "Permeaadimahuti nivoo", 10, 80, Color.FromArgb(255, 118, 118, 180),
               delegate (Element element) { ((ElementMahutiNivoo)element).maht = plc.LoeFloat("D6084") / 4.5f * 100f; return true; }));

            lehed[0].elemendid.Add(new ElementOnOffPilt(296, "06VM01 avatud", "4041.09", "Roheline täpp.png", null));
            lehed[0].elemendid.Add(new ElementOnOffPilt(297, "06VM03 avatud", "4041.10", "Roheline täpp.png", null));
            lehed[0].elemendid.Add(new ElementOnOffPilt(285, "06VM05 avatud", "4041.11", "Roheline täpp.png", null));

            // mootorid ja klapid

            //lehed[0].elemendid.Add(new ElementPöördklapp(100 + 7, "V1 Resti jahutusvee segamisventiil", 7, ElementMootor.Tüüp.Klapp3T, ElementPöördklapp.InfoSuund.Vasakul));

            lehed[0].elemendid.Add(new ElementMootor(100 + 0, "02MIX01 (mootor) Ühtlustusmahuti sukelsegur 1", 0, ElementMootor.Tüüp.Mootor));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 1, "02PUS01 (sag-muund) Flotaatori toitepump", 1, ElementMootor.Tüüp.PumpÜles, ElementSagedusmuundur.InfoSuund.Vasakul, 2300, 1, "r/min"));
            lehed[0].elemendid.Add(new ElementMootor(100 + 2, "02PUS03 (mootor) Tehnohoone kanalisatsioonipump", 2, ElementMootor.Tüüp.PumpÜles));
            lehed[0].elemendid.Add(new ElementMootor(100 + 3, "02MIX02 (mootor) Ühtlustusmahuti sukelsegur 2", 3, ElementMootor.Tüüp.Mootor));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 4, "03PUK03 (sag-muund integr) Dosaatorpump polümerile", 4, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.Üleval, 48, 125, "l/h"));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 5, "04BLR01 (sag-muund) Aeratsioonipuhur 1", 5, ElementMootor.Tüüp.PumpParemale, ElementSagedusmuundur.InfoSuund.Vasakul, 50, 327, "Hz"));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 6, "04BLR02 (sag-muund) Aeratsioonipuhur 2", 6, ElementMootor.Tüüp.PumpParemale, ElementSagedusmuundur.InfoSuund.Vasakul, 50, 327, "Hz"));
            lehed[0].elemendid.Add(new ElementMootor(100 + 7, "04MIX01 (mootor) Aeratsioonimahuti 1 sukelsegur", 7, ElementMootor.Tüüp.Mootor));
            lehed[0].elemendid.Add(new ElementMootor(100 + 8, "04MIX02 (mootor) Aeratsioonimahuti 2 sukelsegur", 8, ElementMootor.Tüüp.Mootor));
            lehed[0].elemendid.Add(new ElementMootor(100 + 9, "04MIX03 (mootor) Aeratsioonimahuti 3 sukelsegur", 9, ElementMootor.Tüüp.Mootor));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 10, "04PUK01 (sag-muund) Tagastusmuda 1", 10, ElementMootor.Tüüp.PumpAlla, ElementSagedusmuundur.InfoSuund.Vasakul, 2300, 1, "r/min"));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 11, "04PUK02 (sag-muund) Tagastusmuda 2", 11, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.All, 2300, 1, "r/min"));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 12, "04PUK03 (sag-muund) Tagastusmuda 3", 12, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.All, 2300, 1, "r/min"));
            lehed[0].elemendid.Add(new ElementPöördklapp(100 + 13, "04VM01 (pöördklapp) Aeratsiooniks 1", 13, ElementMootor.Tüüp.KlappVasakuleParemale, ElementPöördklapp.InfoSuund.Paremal));
            lehed[0].elemendid.Add(new ElementPöördklapp(100 + 14, "04VM02 (pöördklapp) Aeratsiooniks 2", 14, ElementMootor.Tüüp.KlappVasakuleParemale, ElementPöördklapp.InfoSuund.Paremal));
            lehed[0].elemendid.Add(new ElementPöördklapp(100 + 15, "04VM03 (pöördklapp) Aeratsiooniks 3", 15, ElementMootor.Tüüp.KlappVasakuleParemale, ElementPöördklapp.InfoSuund.Paremal));
            lehed[0].elemendid.Add(new ElementMootor(100 + 16, "04VM04 (kummikiilsiiber) Tagastusmudale", 16, ElementMootor.Tüüp.KlappVasakuleParemale));
            lehed[0].elemendid.Add(new ElementMootor(100 + 17, "04VM05 (kummikiilsiiber) Liigmudale", 17, ElementMootor.Tüüp.KlappVasakuleParemale));
            lehed[0].elemendid.Add(new ElementPöördklapp(100 + 18, "04VM06 (pöördklapp) Selektori aeratsiooniks", 18, ElementMootor.Tüüp.KlappÜlesAlla, ElementPöördklapp.InfoSuund.Üleval));
            lehed[0].elemendid.Add(new ElementMootor(100 + 19, "05MIX01 (mootor) Anaeroobse mahuti sukelsegur 1", 19, ElementMootor.Tüüp.Mootor));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 20, "05PUK01 (sag-muund) Flotomuda pump", 20, ElementMootor.Tüüp.PumpAlla, ElementSagedusmuundur.InfoSuund.Vasakul, 2300, 1, "r/min"));
            lehed[0].elemendid.Add(new ElementMootor(100 + 21, "02PUK01 (mootor) Rõhutõstepump", 21, ElementMootor.Tüüp.PumpParemale));
            lehed[0].elemendid.Add(new ElementMootor(100 + 22, "04BLR03 (mootor) Aeratsioonipuhur 1 jahutusvent 1", 22, ElementMootor.Tüüp.JahutusVent));
            lehed[0].elemendid.Add(new ElementMootor(100 + 23, "04BLR04 (mootor) Aeratsioonipuhur 2 jahutusvent 1", 23, ElementMootor.Tüüp.JahutusVent));
            lehed[0].elemendid.Add(new ElementMootor(100 + 24, "04BLR05 (mootor) Aeratsioonipuhur 1 jahutusvent 2", 24, ElementMootor.Tüüp.JahutusVent));
            lehed[0].elemendid.Add(new ElementMootor(100 + 25, "04BLR06 (mootor) Aeratsioonipuhur 2 jahutusvent 2", 25, ElementMootor.Tüüp.JahutusVent));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 26, "03PUK04 (sag-muund integr) Koagulandi pump", 26, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.Üleval, 60, 100, "l/h"));
            //lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 27, " (soojendus) Liigmuda toru soojenduskaabel", 27, ElementMootor.Tüüp.Soojendus, ElementSagedusmuundur.InfoSuund.Vasakul));
            lehed[0].elemendid.Add(new ElementMootor(100 + 28, "01PUS01 (mootor) Pumpla esimene pump", 28, ElementMootor.Tüüp.PumpÜles));
            lehed[0].elemendid.Add(new ElementMootor(100 + 29, "01PUS02 (mootor) Pumpla teine pump", 29, ElementMootor.Tüüp.PumpÜles));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 30, "04BLR07 (sag-muund) Aeratsioonipuhur 3 (selektorile)", 30, ElementMootor.Tüüp.PumpÜles, ElementSagedusmuundur.InfoSuund.Vasakul, 50, 327, "Hz"));
            lehed[0].elemendid.Add(new ElementMootor(100 + 31, "04BLR08 (mootor) Aeratsioonipuhur 3 jahutusvent", 31, ElementMootor.Tüüp.JahutusVent));
            lehed[0].elemendid.Add(new ElementMootor(100 + 32, "04PUK04 (mootor) Liigmuda pump", 32, ElementMootor.Tüüp.PumpVasakule));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 34, "06PUK02 (sag-muund) Aeroobse muda pump", 34, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.All, 2300, 1, "r/min"));
            lehed[0].elemendid.Add(new ElementMootor(100 + 35, "06VM01 (kummikiilsiiber) Mudastabilisaatori settevesi", 35, ElementMootor.Tüüp.KlappVasakuleParemale));
            lehed[0].elemendid.Add(new ElementMootor(100 + 36, "06VM02 (kummikiilsiiber) Mudastabilisaatori liigmuda", 36, ElementMootor.Tüüp.KlappVasakuleParemale));
            lehed[0].elemendid.Add(new ElementPöördklapp(100 + 37, "06VM03 (pöördklapp) Flotomuda tanki aeratsioon", 37, ElementMootor.Tüüp.KlappVasakuleParemale, ElementPöördklapp.InfoSuund.Üleval));
            //lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 38, " (soojendus) Mudastabilisaatori soojenduskaabel", 38, ElementMootor.Tüüp.Soojendus, ElementSagedusmuundur.InfoSuund.Vasakul));
            lehed[0].elemendid.Add(new ElementMootor(100 + 39, "05MIX02 (mootor) Anaeroobse mahuti sukelsegur 2", 39, ElementMootor.Tüüp.Mootor));

            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 40, "06PU01 (sag-muund) Tagastusmuda pump 1", 40, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.All, 2300, 1, "r/min"));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 41, "06PU02 (sag-muund) Tagastusmuda pump 2", 41, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.All, 2300, 1, "r/min"));
            //lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 42, "06PU03 (sag-muund) Filtratsioonipump 1", 42, ElementMootor.Tüüp.PumpParemale, ElementSagedusmuundur.InfoSuund.Üleval, 2300, 1, "r/min"));
            //lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 43, "06PU04 (sag-muund) Filtratsioonipump 2", 43, ElementMootor.Tüüp.PumpParemale, ElementSagedusmuundur.InfoSuund.Üleval, 2300, 1, "r/min"));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 44, "06BLR01 (sag-muund) Aeratsioonipuhur filtratsioonimahutis 1", 44, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.Üleval, 2300, 1, "r/min"));
            lehed[0].elemendid.Add(new ElementMootor(100 + 45, "06PU06 (mootor) Dosaatorpump NaOCl Permeaaditorustik 1", 45, ElementMootor.Tüüp.PumpVasakule));
            lehed[0].elemendid.Add(new ElementMootor(100 + 46, "06PU07 (mootor) Dosaatorpump sidrunhape Permeaaditorustik 1", 46, ElementMootor.Tüüp.PumpVasakule));
            lehed[0].elemendid.Add(new ElementMootor(100 + 47, "06PU08 (mootor) Dosaatorpump NaOCl Permeaaditorustik 2", 47, ElementMootor.Tüüp.PumpVasakule));
            lehed[0].elemendid.Add(new ElementMootor(100 + 48, "06PU09 (mootor) Dosaatorpump sidrunhape Permeaaditorustik 2", 48, ElementMootor.Tüüp.PumpVasakule));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 49, "06BLR02 (sag-muund) Aeratsioonipuhur filtratsioonimahutis 2", 49, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.Üleval, 2300, 1, "r/min"));
            lehed[0].elemendid.Add(new ElementMootor(100 + 1000, "06VM01 (klapp) Automaatsiiber DN125 filtratsioonimahuti 1", 1000, ElementMootor.Tüüp.KlappVasakuleParemale));
            lehed[0].elemendid.Add(new ElementMootor(100 + 1001, "06VM02 (klapp) Automaatsiiber DN 50 filtratsioonimahuti 1", 1001, ElementMootor.Tüüp.KlappVasakuleParemale));
            lehed[0].elemendid.Add(new ElementMootor(100 + 1002, "06VM03 (klapp) Automaatsiiber DN125 filtratsioonimahuti 2", 1002, ElementMootor.Tüüp.KlappVasakuleParemale));
            lehed[0].elemendid.Add(new ElementMootor(100 + 1003, "06VM04 (klapp) Automaatsiiber DN 50 filtratsioonimahuti 2", 1003, ElementMootor.Tüüp.KlappVasakuleParemale));
            lehed[0].elemendid.Add(new ElementMootor(100 + 1004, "06VM05 (klapp) Automaatsiiber DN250 sissevool", 1004, ElementMootor.Tüüp.KlappÜlesAlla));

            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 1005, "03PUK05 (sag-muund) Polümeri etteandepump", 1005, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.Üleval, 50, 120, "Hz"));
            lehed[0].elemendid.Add(new ElementMootor(100 + 1006, "03MIX01 (mootor) Polümeri segaja 1", 1006, ElementMootor.Tüüp.VäikeMootor));
            lehed[0].elemendid.Add(new ElementMootor(100 + 1007, "03MIX02 (mootor) Polümeri segaja 2", 1007, ElementMootor.Tüüp.VäikeMootor));
            lehed[0].elemendid.Add(new ElementSagedusmuundur(100 + 1008, "03DOS01 (sag-muund) Polümeri dosaatorkruvi", 1008, ElementMootor.Tüüp.Mootor, ElementSagedusmuundur.InfoSuund.Üleval, 50, 120, "Hz"));
            lehed[0].elemendid.Add(new ElementMootor(100 + 1009, "03VM01 (klapp) Polümeri veeklapp", 1009, ElementMootor.Tüüp.KlappÜlesAlla));

            lehed[0].elemendid.Add(new ElementMootor(100 + 1010, "04VM07 (klapp) Aeratsioonimahuti 1 väljavooluklapp", 1010, ElementMootor.Tüüp.KlappVasakuleParemale));
            lehed[0].elemendid.Add(new ElementMootor(100 + 1011, "04VM08 (klapp) Aeratsioonimahuti 2 väljavooluklapp", 1011, ElementMootor.Tüüp.KlappVasakuleParemale));
            lehed[0].elemendid.Add(new ElementMootor(100 + 1012, "04VM09 (klapp) Aeratsioonimahuti 3 väljavooluklapp", 1012, ElementMootor.Tüüp.KlappVasakuleParemale));
           
            Pump_06PU03 = new ElementSagedusmuundur(142, "06PU03(sag - muund) Filtratsioonipump 1", 42, ElementMootor.Tüüp.PumpParemale, ElementSagedusmuundur.InfoSuund.Üleval, 2300, 1, "r/min");
            Pump_06PU04 = new ElementSagedusmuundur(143, "06PU04(sag - muund) Filtratsioonipump 2", 43, ElementMootor.Tüüp.PumpParemale, ElementSagedusmuundur.InfoSuund.Üleval, 2300, 1, "r/min");
            Pump_06PU03R = new ElementSagedusmuundur(151, "06PU03(sag - muund) Filtratsioonipump 1", 42, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.Üleval, 2300, 1, "r/min");
            Pump_06PU04R = new ElementSagedusmuundur(152, "06PU04(sag - muund) Filtratsioonipump 2", 43, ElementMootor.Tüüp.PumpVasakule, ElementSagedusmuundur.InfoSuund.Üleval, 2300, 1, "r/min");
            Disabled_06PU03 = new ElementDisabledMootor(153, "06PU03", ElementMootor.Tüüp.PumpÜles);
            Disabled_06PU04 = new ElementDisabledMootor(154, "06PU04", ElementMootor.Tüüp.PumpÜles);
            Filter1_keskmestatud = new ElementLogAI(582, "Keskmestatud läbilaskvus Filter 1", "D6560", "0", ühikLäbilaskvus, graafik, "");
            Filter2_keskmestatud = new ElementLogAI(583, "Keskmestatud läbilaskvus Filter 2", "D6580", "0", ühikLäbilaskvus, graafik, "");
            Filter1_protsessi_number = new ElementLogAI(586, "Filter1 protsessi number", "D6502", "0", ühikID, graafik, "");
            Filter2_protsessi_number = new ElementLogAI(587, "Filter2 protsessi number", "D6504", "0", ühikID, graafik, "");
            Filter1_kemikaali_number = new ElementLogAI(588, "Filter1 Kemikaali number", "D6516", "0", ühikID1, graafik, "");
            Filter2_kemikaali_number = new ElementLogAI(589, "Filter2 Kemikaali number", "D6518", "0", ühikID1, graafik, "");

            lehed[0].elemendid.Add(Disabled_06PU03);
            lehed[0].elemendid.Add(Disabled_06PU04);
            lehed[0].elemendid.Add(Pump_06PU03);
            lehed[0].elemendid.Add(Pump_06PU04);
            lehed[0].elemendid.Add(Pump_06PU03R);
            lehed[0].elemendid.Add(Pump_06PU04R);
            lehed[0].elemendid.Add(Filter1_keskmestatud);
            lehed[0].elemendid.Add(Filter2_keskmestatud);
            lehed[0].elemendid.Add(Filter1_protsessi_number);
            lehed[0].elemendid.Add(Filter2_protsessi_number);
            lehed[0].elemendid.Add(Filter1_kemikaali_number);
            lehed[0].elemendid.Add(Filter2_kemikaali_number);

            // analoogsisendid
            lehed[0].elemendid.Add(new ElementAI(200 + 0, "02MP01 (AI) Rõhutõstepumba rõhk", 0, "0.00", ühikBar, graafik, true));
            lehed[0].elemendid.Add(new ElementLoendurAI(200 + 1, "02MF01 (AI) Flotaatorieelne vooluhulgalugeja", 1, "0.0", ühikKuupmeetritTunnis, graafik, true, "D3100", "D3112"));
            lehed[0].elemendid.Add(new ElementAI(200 + 2, "02ML01 (AI) Nivooandur ühtlustusmahutis", 2, "0.0", ühikMeeter, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 3, "03ML02 (AI) Nivooandur koagulandimahutis", 3, "0.0", ühikKuupmeeter, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 4, "02MQ01 (AI) pH analüsaator 1", 4, "0.00", ühikpH, graafik, true));
            lehed[0].elemendid.Add(new ElementLoendurAI(200 + 5, "05MF01 (AI) Settetahenduse vooluhulgalugeja", 5, "0.0", ühikKuupmeetritTunnis, graafik, true, "D3102", "D3114"));
            lehed[0].elemendid.Add(new ElementAI(200 + 6, "02MP02 (AI) Suruõhk", 6, "0.0", ühikBar, graafik, true));
            lehed[0].elemendid.Add(new ElementLoendurAI(200 + 7, "01MF01 (AI) Pumpla vooluhulgalugeja", 7, "0.0", ühikKuupmeetritTunnis, graafik, true, "D3110", "D3122"));
            lehed[0].elemendid.Add(new ElementAI(200 + 8, "04BLR  Aeratsioonipuhurite summaarne kiirus", 8, "0.0", ühikHerts, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 9, " (AI) Nivooandur lamellsetiti 2", 9, "0.0", ühikMeeter, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 10, " (AI) Nivooandur lamellsetiti 3", 10, "0.0", ühikMeeter, graafik, true));
            lehed[0].elemendid.Add(new ElementLoendurAI(200 + 11, "04MF01 (AI) Liigmuda vooluhulgalugeja", 11, "0.0", ühikKuupmeetritTunnis, graafik, true, "D3104", "D3116"));
            lehed[0].elemendid.Add(new ElementAI(200 + 12, "04MP01 (AI) Rõhuandur õhule 1", 12, "0.00", ühikBar1, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 13, "04MP02 (AI) Rõhuandur õhule 2", 13, "0.00", ühikBar1, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 14, "04MP03 (AI) Rõhuandur mudatorustikku", 14, "0.00", ühikBar1, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 15, "04VM01 (AI) Pöördklapp 1", 15, "0", ühikProtsent, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 16, "04VM02 (AI) Pöördklapp 2", 16, "0", ühikProtsent, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 17, "04VM03 (AI) Pöördklapp 3", 17, "0", ühikProtsent, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 18, "04VM06 (AI) Pöördklapp selektorisse", 18, "0", ühikProtsent, graafik, true));
            lehed[0].elemendid.Add(new ElementLoendurAI(200 + 19, "04MF02 (AI) Järve suunduv vooluhulgalugeja", 19, "0.0", ühikKuupmeetritTunnis, graafik, true, "D3106", "D3118"));
            lehed[0].elemendid.Add(new ElementAI(200 + 20, " (AI) Hapnikuandur 1", 20, "0.00", ühikPartsPerMillion, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 21, " (AI) Hapnikuandur 2", 21, "0.00", ühikPartsPerMillion, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 22, " (AI) Hapnikuandur 3", 22, "0.00", ühikPartsPerMillion, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 23, " (AI) Hapnikuandur selektoris", 23, "0.00", ühikPartsPerMillion, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 24, " (AI) Redokspotentsiaal 1", 24, "0", ühikMilliVolt, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 25, " (AI) Redokspotentsiaal 2", 25, "0", ühikMilliVolt, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 26, " (AI) Redokspotentsiaal 3", 26, "0", ühikMilliVolt, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 27, " (AI) Kuivaine sisaldus filtris", 27, "0.0", ühikKuivaine, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 28, " (AI) Roostevaba (Siemensi muunduritega) kilbi temperatuur", 28, "0.0", ühikKraadTselsius, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 29, " (AI) Kuivaine sisaldus aeratsioonimahutis", 29, "0.0", ühikKuivaine, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 30, " (AI) Välistemperatuur", 30, "0.0", ühikKraadTselsius, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 31, " (AI) KHT anduri puhastamise rõhk", 31, "0.00", ühikBar, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 32, " (AI) Hapnikuanduri temperatuur 1", 32, "0.0", ühikKraadTselsius, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 33, " (AI) Hapnikuanduri temperatuur 2", 33, "0.0", ühikKraadTselsius, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 34, " (AI) Hapnikuanduri temperatuur 3", 34, "0.0", ühikKraadTselsius, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 35, "06ML02 (AI) Flotomuda nivoo", 35, "0.0", ühikKuupmeeter, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 36, "06VM03 (AI) Mudastabilisaatori aeratsioon", 36, "0", ühikProtsent, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 37, "06ML12 (AI) Aeroobse muda nivoo", 37, "0.0", ühikKuupmeeter, graafik, true));
            lehed[0].elemendid.Add(new ElementLoendurAI(200 + 38, "06MF01 (AI) Vooluhulgamõõtja Permeaadi väljund 1", 38, "0.0", ühikKuupmeetritTunnis1, graafik, true, "D3182", "D3186"));
            lehed[0].elemendid.Add(new ElementLoendurAI(200 + 39, "06MF02 (AI) Vooluhulgamõõtja Permeaadi väljund 2", 39, "0.0", ühikKuupmeetritTunnis1, graafik, true, "D3184", "D3188"));
            lehed[0].elemendid.Add(new ElementAI(200 + 40, "06ML01 (AI) Nivooandur Filtratsioonimahuti 1", 40, "0.00", ühikMeeter, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 41, "06ML04 (AI) Nivooandur Filtratsioonimahuti 2", 41, "0.00", ühikMeeter, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 42, "06ML09 (AI) Nivooandur Permeaadimahuti", 42, "0.0", ühikMeeter, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 43, "06MP07 (AI) Rõhuandur Aeratsioonipuhur 2", 43, "0", ühikAeratsiooniMilliBar, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 44, "06MP01 (AI) Rõhuandur Permeaaditorustik 1", 44, "0", ühikMilliBar, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 45, "06MP02 (AI) Rõhuandur Permeaaditorustik 2", 45, "0", ühikMilliBar, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 46, "06MP03 (AI) Rõhuandur Tagastusmudatorustik", 46, "0.00", ühikBar, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 47, "06MP04 (AI) Rõhuandur Aeratsioonitorustik 1", 47, "0", ühikAeratsiooniMilliBar, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 48, "06MP05 (AI) Rõhuandur Aeratsioonitorustik 2", 48, "0", ühikAeratsiooniMilliBar, graafik, true));
            lehed[0].elemendid.Add(new ElementAI(200 + 49, "06MP06 (AI) Rõhuandur Aeratsioonipuhur 1", 49, "0", ühikAeratsiooniMilliBar, graafik, true));

            lehed[0].elemendid.Add(new ElementSmallValue(250, "Liigmuda toru soojenduskaabli temperatuur", "D6588", ElementSmallValue.Tüüp.Float, "0.0", 1, ühikKraadTselsius));
            lehed[0].elemendid.Add(new ElementSmallValue(251, "Kanal-pumpla toru soojenduskaabli temperatuur", "D6590", ElementSmallValue.Tüüp.Float, "0.0", 1, ühikKraadTselsius));

            lehed[0].elemendid.Add(new ElementLabelValue(252, "Flotomuda ärapumbatud kogus", "D1335", ElementLabelValue.Tüüp.Int16, "0.0", 0.01f , ühikKuupmeeter, "Pumbatud", 200));
            lehed[0].elemendid.Add(new ElementLabelValue(253, "Aeroobse muda ärapumbatud kogus", "D1349", ElementLabelValue.Tüüp.Int16, "0.0", 0.01f, ühikKuupmeeter, "Pumbatud", 200));
            lehed[0].elemendid.Add(new ElementLabelValue(254, "Eraldatud muda kogus", "D1303", ElementLabelValue.Tüüp.Int16, "0.00", 0.01f, ühikKuupmeeter, "Eraldatud  ", 200));
            lehed[0].elemendid.Add(new ElementLabelValue(255, "Muda eraldamise tsükli lõpuni jäänud aeg", "D6434", ElementLabelValue.Tüüp.Float, "0", 1, ühikMinut, "Aega lõpuni  ", 200));
            lehed[0].elemendid.Add(new ElementLabelValue(256, "Järgmise tsüklini jäänud aeg", "D3146", ElementLabelValue.Tüüp.Int32, "0", 0.0016666666666667f, ühikMinut, "Aega järgmiseni  ", 200));

            lehed[0].elemendid.Add(new ElementOnOffPilt(270, "Vedeliku andur põrandal", "H22.05", "Nivoo_punane.png", "Nivoo_roheline.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(271, "Vedeliku andur rennis", "4024.08", "Nivoo_punane.png", "Nivoo_roheline.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(272, "Aeratsioonimahuti 3 avariinivoo", "4024.09", "Nivoo_punane.png", "Nivoo_roheline.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(273, "Pumpla ujuk ALARM", "4022.03", "Nivoo_punane.png", "Nivoo_roheline.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(274, "Pumpla ujuk HHL", "4022.04", "Nivoo_kollane.png", "Nivoo_hall.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(275, "Pumpla ujuk HLL", "4022.05", "Nivoo_kollane.png", "Nivoo_hall.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(276, "Pumpla ujuk LHL", "4022.06", "Nivoo_roheline.png", "Nivoo_hall.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(277, "Pumpla ujuk LLL", "4022.07", "Nivoo_roheline.png", "Nivoo_hall.png"));

            lehed[0].elemendid.Add(new ElementOnOffPilt(278, "06ML03 Ujuklüliti LL filtratsioonimahuti 1", "4040.11", "Nivoo_roheline.png", "Nivoo_punane.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(279, "06ML05 Ujuklüliti HL filtratsioonimahuti 2", "4040.12", "Nivoo_punane.png", "Nivoo_roheline.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(294, "06ML06 Ujuklüliti LL filtratsioonimahuti 2", "4040.13", "Nivoo_roheline.png", "Nivoo_punane.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(295, "Permeaadimahuti tasapind liiga madal keemilise tagasipesu jätkamiseks", "4041.08", "Nivoo_punane.png", "Nivoo_roheline.png"));

            lehed[0].elemendid.Add(new ElementOnOffPilt(310, "03ML05", "4042.15", "Nivoo_roheline.png", "Nivoo_punane.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(311, "03ML06", "4043.00", "Nivoo_kollane.png", "Nivoo_roheline.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(312, "03ML07", "4043.01", "Nivoo_punane.png", "Nivoo_hall.png"));
            
            lehed[0].elemendid.Add(new ElementToggle(280, "Liivapüünis kasutusele", "H19.13", 200, 50));
            lehed[0].elemendid.Add(new ElementToggle(281, "Sprinklersüsteem kasutusele", "H36.11", 260, 50));
            lehed[0].elemendid.Add(new ElementToggle(282, "Flotaator kasutusele", "H20.06", 200, 50));
            lehed[0].elemendid.Add(new ElementToggle(283, "Denitrifikatsioon kasutusele", "H20.09", 200, 50));
            lehed[0].elemendid.Add(new ElementToggle(284, "Liigmuda eraldamine kasutusele", "H20.04", 200, 50));
            //lehed[0].elemendid.Add(new ElementToggle(xxx, "Käsitsi aeg", "H21.13", 200, 25));
            lehed[0].elemendid.Add(new ElementToggle(286, "Flotomuda pumpamine settekäitlusesse", "H20.07", 200, 60));
            lehed[0].elemendid.Add(new ElementYellowToggle(287, "Lamellsetitid kasutusele", "H36.10", 200, 50));
            lehed[0].elemendid.Add(new ElementSetButton(288, "Vaigista sireen", "4030.07", 150, 40));
            lehed[0].elemendid.Add(new ElementSetButton(289, "Kõrvalda alarm", "4040.14", 150, 40));
            //lehed[0].elemendid.Add(new ElementSetButton(290, "P2", "H20.15", 40, 40));
            //lehed[0].elemendid.Add(new ElementResetButton(291, "P1", "H20.15", 40, 40));
            lehed[0].elemendid.Add(new ElementToggle(292, "Aeroobse muda pumpamine settekäitlusesse", "H21.02", 200, 60));
            lehed[0].elemendid.Add(new ElementToggle(293, "Liigmuda pumpamine", "H2.00", 150, 40));
            //                                       294
            lehed[0].elemendid.Add(new ElementParam(298, "Flotomuda pumbatav kogus", "D6380", "0.0", ühikKuupmeeter, 0, 100, 1, 200, 60, ElementParam.Tüüp.Float));
            lehed[0].elemendid.Add(new ElementParam(299, "Aeroobse muda pumbatav kogus", "D6456", "0.0", ühikKuupmeeter, 0, 100, 1, 200, 60, ElementParam.Tüüp.Float));
            lehed[0].elemendid.Add(new ElementParam(304, "Piirnivoo", "D6392", "0.0", ühikKuupmeeter, 0, 100, 1, 150, 40, ElementParam.Tüüp.Float));


            lehed[0].elemendid.Add(new ElementOnOffPilt(456, "Kanalisatsioonipumpla toru soojenduskaabel", "4042.13", "Soojendus1 ON.png", "Soojendus1 OFF.png"));
            //lehed[0].elemendid.Add(new ElementOnOffPilt(457, "fan3.png", "H0.8", null, "fan3.png"));
            //lehed[0].elemendid.Add(new ElementOnOffPilt(458, "Filter töötab", "H19.2", "RUN.png", "STOP.png"));
            //lehed[0].elemendid.Add(new ElementOnOffPilt(459, "Filter töötab", "H19.2", "RUN.png", "STOP.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(460, "Liivapüünis töötab", "3241.01", "RUN.png", "STOP.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(461, "Flotaator töötab", "H19.14", "RUN.png", "STOP.png"));
            lehed[0].elemendid.Add(new ElementPilt(462, "", "valio_logo.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(463, "Liigmuda toru soojenduskaabel", "4017.05", "Soojendus1 vert ON.png", "Soojendus1 vert OFF.png"));
            lehed[0].elemendid.Add(new ElementOnOffPilt(464, "Flotomuda toru soojenduskaabel", "4018.00", "Soojendus1 ON.png", "Soojendus1 OFF.png"));
            lehed[0].elemendid.Add(new ElementOnOffText(465, "Filter 1 rõhupiirang", 14, "4024.12", false, Color.Orange));
            lehed[0].elemendid.Add(new ElementOnOffText(466, "Filter 2 rõhupiirang", 14, "4024.13", false, Color.Orange));

            //lehed[2].elemendid.Add(new ElementParam(400, "Parameeter", "D6300", "0.0", ühikBar, 0, 100, 1, 100, 40, ElementParam.Tüüp.Float));


            // loendurid
            //lehed[0].elemendid.Add(new ElementValue(252, "Deaeraatori toitevee lugeja", "D6100", ElementValue.Tüüp.Int32, "0.0", 0.01f, ühikKuupmeeter, 100));
            //lehed[0].elemendid.Add(new ElementValue(253, "Küttevee energialoendur", "D6184", ElementValue.Tüüp.Int32, "0.0",0.01f, new Ühik("MW/h"), 100));
            //lehed[0].elemendid.Add(new ElementValue(254, "Küttevee mahuloendur", "D6186", ElementValue.Tüüp.Int32, "0.0", 1f, ühikKuupmeeter, 100));
            //lehed[0].elemendid.Add(new ElementValue(255, "Küttevee tunniloendur", "D6188", ElementValue.Tüüp.Int32, "0.0", 1f, new Ühik("h"), 100));

            //lehed[0].elemendid.Add(new ElementValue(256, "TI12 Küttevee pealevool", "D7474", ElementValue.Tüüp.Float, "0.0", 1f, ühikKraadTselsius, 100));
            //lehed[0].elemendid.Add(new ElementValue(257, "TI13 Küttevee tagasivool", "D7476", ElementValue.Tüüp.Float, "0.0", 1f, ühikKraadTselsius, 100));
            //lehed[0].elemendid.Add(new ElementValue(258, "TI14 Küttevee temperatuuride vahe", "D7478", ElementValue.Tüüp.Float, "0.0", 1f, ühikKelvin, 100));
            //lehed[0].elemendid.Add(new ElementValue(260, "Küttevee hetkevõimsus", "D7480", ElementValue.Tüüp.Float, "0.0", 1f, new Ühik("kW"), 100));
            //lehed[0].elemendid.Add(new ElementValue(262, "Küttevee vooluhulk", "D7482", ElementValue.Tüüp.Float, "0.0", 1f, new Ühik("m³/h"), 100));

            // meie poolt mitte juhitavad disabled seadmed
            //lehed[0].elemendid.Add(new ElementDisabledMootor(150, "Kellegi teise pump", ElementMootor.Tüüp.PumpAlla));
            //lehed[0].elemendid.Add(new ElementDisabledMootor(151, "Kellegi teise pump", ElementMootor.Tüüp.PumpAlla));
            //lehed[0].elemendid.Add(new ElementDisabledMootor(152, "Kellegi teise pump", ElementMootor.Tüüp.PumpParemale));
            //lehed[0].elemendid.Add(new ElementDisabledMootor(153, "Kellegi teise pump", ElementMootor.Tüüp.PumpParemale));
            //lehed[0].elemendid.Add(new ElementDisabledMootor(154, "V6", ElementMootor.Tüüp.KlappVasakuleParemale, "4022.2"));
            //lehed[0].elemendid.Add(new ElementOnOffText(155, "Küttevee temperatuur piiratud!", 16, "4023.04", false, Color.Red));

            // nupud
            lehed[0].elemendid.Add(new ElementButton(300, "Juhtimise seaded", 100, 100, 150, 50, delegate() { FormSeaded f = new FormSeaded(); f.Show(); return true; }));
            lehed[0].elemendid.Add(new ElementButton(301, "SMSi saatmise seaded", 100, 100, 150, 50, delegate() { FormSMS f = new FormSMS(); f.Show(); return true; }));
            lehed[0].elemendid.Add(new ElementButton(302, "Alarmide ajalugu", 100, 100, 150, 50, delegate() { Alarmid.getInstance().kuvaVorm(); return true; }, 
                delegate(Element element) { element.nimi = "Lugemata alarme: " + Alarmid.getInstance().lugemataAlarme; ((ElementButton)element).värv = (Alarmid.getInstance().lugemataAlarme > 0 ? Color.Red : Color.Black); return true; }));
            lehed[0].elemendid.Add(new ElementButton(303, "Aktiivseid alarme pole", 100, 100, 300, 50, null,
                delegate(Element element) { 
                    element.nimi = (Alarmid.getInstance().aktiivsedAlarmid == "" ? "Aktiivseid alarme pole" : Alarmid.getInstance().aktiivsedAlarmid); 
                    ((ElementButton)element).värv = (Alarmid.getInstance().aktiivsedAlarmid == "" ? Color.Black : Color.Red);
                    SizeF suurus = MenuText.MeasureString(element.nimi, new Font("Roboto", 12), 300);
                    element.kast.Height = (int)(suurus.Height + 10f);
                    return true;
                }));
            
            // veateated  INDEKSID HÕIVATUD

            //lehed[0].elemendid.Add(new ElementOnOffText(250, "Liivapüünise STOP", 18, "4022.14", true, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(251, "pH normist väljas", 18, "4030.05", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(252, "Flotaatori ALARM", 18, "4023.05", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(253, "Flotaatori STOP", 18, "4023.07", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(255, "ProfiBus mooduli viga nr:", 18, "H23.10", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(257, "Koagulant on otsas", 18, "4030.06", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(258, "Mudatorustiku rõhualarm", 18, "H22.00", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(259, "Kompostri alarm", 18, "H21.06", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(260, "Pumpla on täis", 18, "H22.01", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(261, "PÕRANDAL VESI", 18, "H22.05", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(262, "RENNIS ON VESI", 18, "4024.08", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(263, "Ühendus pumpla PLC-ga kadunud", 18, "H21.05", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(264, "Liivafiltri pump P1 ALARM", 18, "4032.01", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(265, "Liivafiltri pump P2 ALARM", 18, "4032.02", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(266, "Liivafiltri kompressori alarm", 18, "4032.03", false, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(267, "Liivafiltri suruõhk madal", 18, "4032.06", true, Color.Red));
            //lehed[0].elemendid.Add(new ElementOnOffText(268, "STOPP lüliti on sees", 18, "H18.13", false, Color.Red));
            lehed[0].elemendid.Add(new ElementOnOffTextDelegate(269, 12, "H20.04", false, Color.Black,
                delegate (Element element)
                {
                    if (plc.LoeBit("H21.08"))
                    {
                        ((ElementOnOffTextDelegate)element).nimi = "Täitmine";
                    }
                    else if (plc.LoeBit("H21.12"))
                    {
                        ((ElementOnOffTextDelegate)element).nimi = "Muda väljastamine";
                    }
                    else if (plc.LoeBit("H21.11"))
                    {
                        ((ElementOnOffTextDelegate)element).nimi = "Settevee eraldamine";
                    }
                    else if (plc.LoeBit("H21.10"))
                    {
                        ((ElementOnOffTextDelegate)element).nimi = "Settimine";
                    }
                    else if (plc.LoeBit("H21.09"))
                    {
                        ((ElementOnOffTextDelegate)element).nimi = "Stabiliseerimine";
                    }
                    else
                    {
                        ((ElementOnOffTextDelegate)element).nimi = "";
                    }
                    return true;
                }));

            // tekstid ja teated
            //lehed[0].elemendid.Add(new ElementOnOffText(351, "Süsteem on varugeneraatori toitel", 18, "4022.6", false, Color.Orange));
            //lehed[0].elemendid.Add(new ElementOnOffText(352, "Õlikatla tööluba antud", 12, "4022.14", false, Color.Orange));

            // DEBUG-elemendid
            //lehed[0].elemendid.Add(new ElementValue(404, "DI 4", "3381.03", ElementValue.Tüüp.Bit, "ON/OFF", 1f, ühikNull));
            //lehed[0].elemendid.Add(new ElementLabel(405, "Pealkiri", 20));
            lehed[0].elemendid.Add(new ElementLabel(406, "Ühtlustusmahuti", 12));
            lehed[0].elemendid.Add(new ElementLabel(407, "Liivapüünis", 12));
            lehed[0].elemendid.Add(new ElementLabel(408, "Anaeroobne mahuti", 12));
            lehed[0].elemendid.Add(new ElementLabel(409, "Pumpla", 12));
            lehed[0].elemendid.Add(new ElementLabel(410, "Flotaator", 12));
            lehed[0].elemendid.Add(new ElementLabel(411, "Selektor", 12));
            lehed[0].elemendid.Add(new ElementLabel(412, "Aeratsioonimahuti 1", 12));
            lehed[0].elemendid.Add(new ElementLabel(413, "Aeratsioonimahuti 2", 12));
            lehed[0].elemendid.Add(new ElementLabel(414, "Aeratsioonimahuti 3", 12));
            lehed[0].elemendid.Add(new ElementLabel(415, "Lamellsetitid", 12));
            //lehed[0].elemendid.Add(new ElementLabel(416, "Liivafilter", 12));
            lehed[0].elemendid.Add(new ElementLabel(417, "Flotomuda", 12));
            lehed[0].elemendid.Add(new ElementLabel(418, "Aeroobne muda", 12));
            lehed[0].elemendid.Add(new ElementLabel(419, "Koagulant", 12));
            lehed[0].elemendid.Add(new ElementLabel(420, "Polümer", 12));
            //lehed[0].elemendid.Add(new ElementLabel(421, "Vahemahuti", 12));
            lehed[0].elemendid.Add(new ElementLabel(422, "Vesi", 12));
            lehed[0].elemendid.Add(new ElementLabel(423, "Flokulaator", 12));
            lehed[0].elemendid.Add(new ElementLabel(424, "Põrand", 12));
            lehed[0].elemendid.Add(new ElementLabel(425, "Renn", 12));

            lehed[0].elemendid.Add(new ElementRedToggle(499, "Filtratsioon peatatud", "H40.10", 260, 70));
            lehed[0].elemendid.Add(new ElementToggle(500, "Filter 1 peatatud", "H37.8", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(501, "Filter 1 ootereziimil", "H37.9", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(502, "Filter 1 töös", "H37.10", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(503, "Filter 1 pausil", "H37.11", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(504, "Filter 1 tagasipesu", "H37.12", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(505, "Filter 1 õhueraldus", "H37.13", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(506, "Filter 1 keemiline tagasipesu", "H37.14", 125, 85));
            lehed[0].elemendid.Add(new ElementToggle(507, "Filter 1 keemiline hoolduspesu", "H37.15", 125, 85));
            //lehed[0].elemendid.Add(new ElementToggle(508, "Filter 1 neutralisatsioon", "H38.0", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(509, "Filter 1 pausil", "H38.01", 125, 70));

            lehed[0].elemendid.Add(new ElementToggle(510, "Filter 2 peatatud", "H38.2", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(511, "Filter 2 ootereziimil", "H38.3", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(512, "Filter 2 töös", "H38.4", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(513, "Filter 2 pausil", "H38.5", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(514, "Filter 2 tagasipesu", "H38.6", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(515, "Filter 2 õhueraldus", "H38.7", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(516, "Filter 2 keemiline tagasipesu", "H38.8", 125, 85));
            lehed[0].elemendid.Add(new ElementToggle(517, "Filter 2 keemiline hoolduspesu", "H38.9", 125, 85));
            //lehed[0].elemendid.Add(new ElementToggle(518, "Filter 2 neutralisatsioon", "H38.10", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(519, "Filter 2 pausil", "H38.11", 125, 70));
            lehed[0].elemendid.Add(new ElementToggle(520, "Flotomuda pumpamine", "H0.10", 150, 40));
            lehed[0].elemendid.Add(new ElementToggle(521, "Sidrunhape kasutusel", "H36.15", 150, 40));
            lehed[0].elemendid.Add(new ElementToggle(522, "NaOCl kasutusel", "H37.00", 150, 40));
            lehed[0].elemendid.Add(new ElementToggle(523, "Loputusrežiim", "HH36.07", 150, 40));

            lehed[0].elemendid.Add(new ElementLabelValue(550, "Filtri 1 järele jäänud tööaeg", "D3402", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            lehed[0].elemendid.Add(new ElementLabelValue(551, "Filtri 2 järele jäänud tööaeg", "D3404", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            lehed[0].elemendid.Add(new ElementLabelValue(552, "Filtri 1 järele jäänud pausi aeg", "D3408", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            lehed[0].elemendid.Add(new ElementLabelValue(553, "Filtri 2 järele jäänud pausi aeg", "D3410", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            lehed[0].elemendid.Add(new ElementLabelValue(554, "Filtri 1 järele jäänud tagasipesu aeg", "D3414", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            lehed[0].elemendid.Add(new ElementLabelValue(555, "Filtri 2 järele jäänud tagasipesu aeg", "D3416", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            lehed[0].elemendid.Add(new ElementLabelValue(556, "Filtri 1 järele jäänud õhueralduse aeg", "D3420", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            lehed[0].elemendid.Add(new ElementLabelValue(557, "Filtri 2 järele jäänud õhueralduse aeg", "D3422", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            //lehed[0].elemendid.Add(new ElementLabelValue(558, "Filtri 1 järele jäänud keemilise tagasipesu aeg", "D3426", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            //lehed[0].elemendid.Add(new ElementLabelValue(559, "Filtri 2 järele jäänud keemilise tagasipesu aeg", "D3428", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            //lehed[0].elemendid.Add(new ElementLabelValue(560, "Filtri 1 järele jäänud neutralisatsiooni aeg", "D3432", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            //lehed[0].elemendid.Add(new ElementLabelValue(561, "Filtri 2 järele jäänud neutralisatsiooni aeg", "D3434", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            lehed[0].elemendid.Add(new ElementLabelValue(562, "Filtri 1 järele jäänud pausi aeg", "D3438", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));
            lehed[0].elemendid.Add(new ElementLabelValue(563, "Filtri 2 järele jäänud pausi aeg", "D3440", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "", 125));

            lehed[0].elemendid.Add(new ElementLabelValue(564, "Filter 1 kordus", "D1428", ElementLabelValue.Tüüp.Int16, "0", 1f, ühikNull, "Filter 1 kordus", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(565, "Filter 1 eelne aereerimine", "D3444", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Eelaereerimine", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(566, "Filter 1 esmane doseerimine", "D3450", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Esmane doseerimine", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(567, "Filter 1 esmane reageerimine", "D3462", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Esmane reageerimine", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(568, "Filter 1 täiendav doseerimine", "D3456", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Täiendav doseerimine", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(569, "Filter 1 täiendav reageerimine", "D3468", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Täiendav reageerimine", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(570, "Filter 1 neutralisatsioon", "D3432", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Neutralisatsioon", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(571, "Filter 1 järgne aereerimine", "D3426", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Järelaereerimine", 250));

            lehed[0].elemendid.Add(new ElementLabelValue(572, "Filter 2 kordus", "D1429", ElementLabelValue.Tüüp.Int16, "0", 1f, ühikNull, "Filter 2 kordus", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(573, "Filter 2 eelne aereerimine", "D3446", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Eelaereerimine", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(574, "Filter 2 esmane doseerimine", "D3452", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Esmane doseerimine", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(575, "Filter 2 esmane reageerimine", "D3464", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Esmane reageerimine", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(576, "Filter 2 täiendav doseerimine", "D3458", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Täiendav doseerimine", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(577, "Filter 2 täiendav reageerimine", "D3470", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Täiendav reageerimine", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(578, "Filter 2 neutralisatsioon", "D3434", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Neutralisatsioon", 250));
            lehed[0].elemendid.Add(new ElementLabelValue(579, "Filter 2 järgne aereerimine", "D3428", ElementLabelValue.Tüüp.Int32, "0", 0.1f, ühikSek, "Järelaereerimine", 250));

            lehed[0].elemendid.Add(new ElementLogAI(580, "Läbilaskvus Filter 1", "D6520", "0", ühikLäbilaskvus, graafik, "H40.7"));
            lehed[0].elemendid.Add(new ElementLogAI(581, "Läbilaskvus Filter 2", "D6540", "0", ühikLäbilaskvus, graafik, "H40.8"));
            //lehed[0].elemendid.Add(new ElementLogAI(582, "Keskmestatud läbilaskvus Filter 1", "D6560", "0", ühikLäbilaskvus, graafik, ""));
            //lehed[0].elemendid.Add(new ElementLogAI(583, "Keskmestatud läbilaskvus Filter 2", "D6580", "0", ühikLäbilaskvus, graafik, "")); 
            lehed[0].elemendid.Add(new ElementLogAI(584, "TMP Filter 1", "D6526", "0", ühikTMP, graafik, ""));
            lehed[0].elemendid.Add(new ElementLogAI(585, "TMP Filter 2", "D6546", "0", ühikTMP, graafik, ""));

            //0.0016666666666667f

            // KATLA IO

            // digisisendid siemensist
            //lehed[2].elemendid.Add(new ElementValue(500, "Störung Priorität 1 (Alarm) — 350.01 — Fault priority 1 (alarm)", "350.01", ElementValue.Tüüp.Bit, "ON/OFF", 1f, ühikNull));

            // analoogsisendid siemensist
            //lehed[2].elemendid.Add(new ElementValue(520, "Istwert Rücklauftemperatur Speisewasser — 362 — Actual return temperature feedwater", "362", ElementValue.Tüüp.Int16, "0.0", 0.1f, ühikKraadTselsius));

            // digiväljundid siemensisse
            //lehed[2].elemendid.Add(new ElementToggle(533, "Betrieb Speisewasserpumpe1 — 51.00 — operating Speisewasserpumpe1", "51.00", 200, 90));

            // analoogväljundid siemensisse
            //lehed[2].elemendid.Add(new ElementParam(539, "Istwert Drehzahl Speissewasserpumpe 1 — 60 — Actual speed feed water pump 1", "60", "0", ühikProtsent, 0f, 100f, 1f, 300, 60, ElementParam.Tüüp.Int16));

            //lehed[5].elemendid.Add(new ElementLabel(462, "Tapamaja soojasõlm", 16));



            // lae kõigi elementide asukohad
            LaeAsukohad();

            //x3 = Pump_06PU03.kast.X;
            //y3 = Pump_06PU03.kast.Y;
            //x4 = Pump_06PU04.kast.X;
            //y4 = Pump_06PU04.kast.Y;

            // peida esilehelt sulgemise nupp
            //button1.Visible = false;

            // GUI uuendamise taimer
            timer1.Interval = 20;
            timer1.Start();

            // graafikute logimise taimer
            //timer2.Interval = 3000;
            //timer2.Start();

            uuendamine = new System.Threading.Thread(Uuenda);
            uuendamine.Start();

            loendurid_thread = new System.Threading.Thread(Loendurid);
            loendurid_thread.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            this.Invalidate();
            Alarmid.getInstance().uuendaVormiKuiVaja();
        }

        private void timer2_Tick(object sender, EventArgs e)
        {
            aGauge1.Visible = (leht.nimi == "Pealeht");
            aGauge2.Visible = (leht.nimi == "Pealeht");
            button1.Visible = (leht.nimi == "Pealeht");
            button2.Visible = (leht.nimi == "Pealeht");
            button3.Visible = (leht.nimi == "Pealeht");
            button4.Visible = (leht.nimi == "Pealeht");
        }

        private void Uuenda()
        {

            while (this.Visible)
            {
                // AJUTINE - KILLIMISE ASI
                //try
                //{
                //    bool bitt = plc.LoeBit("H19.11");
                //    if (bitt)
                //    {
                //        tööta = false;
                //        plc.KirjutaBit("H18.12", false);
                //    }
                //    else
                //    {
                //        float kaunter = plc.LoeFloat("D7856");
                //        if (kaunter < 1) plc.KirjutaBit("H19.11", true);
                //    }
                //}
                //catch (Exception)
                //{
                //}

                //Liivafiltri pump

                

                try
                {
                   
                    aGauge1.Value= plc.LoeFloat("D6560");
                    aGauge1.GaugeLabels.FindByName("GaugeLabel3").Text = plc.LoeFloat("D6560").ToString("0");
                    aGauge2.Value = plc.LoeFloat("DD6580");
                    aGauge2.GaugeLabels.FindByName("GaugeLabel3").Text = plc.LoeFloat("D6580").ToString("0");

                }
                catch (Exception)
                {
                }

                try
                {
                    foreach (Element element in leht.elemendid)
                    {
                        if (tööta) element.Uuenda();
                        if (menüü.vajabUuendamist) break;
                    }
                }
                catch (Exception)
                {
                }

                try
                {
                    menüü.vajabUuendamist = false;
                    foreach (Element element in menüü.elemendid)
                    {
                        if (tööta) element.Uuenda();
                    }
                }
                catch (Exception)
                {
                }

                try
                {
                    if (tööta) Alarmid.getInstance().uuenda();
                }
                catch (Exception)
                {
                }

                try
                {
                    bool revers03 = plc.LoeBit("H36.08");
                    if (revers03)
                    {
                        if (!checkBoxLiigutamine.Checked)
                        {
                            Pump_06PU03.kast.X = -300;
                            Pump_06PU03.kast.Y = -300;
                            Pump_06PU03R.kast.Location = Disabled_06PU03.kast.Location;
                        }
                    }
                    else
                    {
                        if (!checkBoxLiigutamine.Checked)
                        {
                            Pump_06PU03.kast.Location = Disabled_06PU03.kast.Location;
                            Pump_06PU03R.kast.X = -300;
                            Pump_06PU03R.kast.Y = -300;
                        }
                    }
                    bool revers04 = plc.LoeBit("H36.09");
                    if (revers04)
                    {
                        if (!checkBoxLiigutamine.Checked)
                        {
                            Pump_06PU04.kast.X = -300;
                            Pump_06PU04.kast.Y = -300;
                            Pump_06PU04R.kast.Location = Disabled_06PU04.kast.Location;
                        }
                    }
                    else
                    {
                        if (!checkBoxLiigutamine.Checked)
                        {
                            Pump_06PU04.kast.Location = Disabled_06PU04.kast.Location;
                            Pump_06PU04R.kast.X = -300;
                            Pump_06PU04R.kast.Y = -300;
                        }
                    }
                }
                catch (Exception)
                {
                }

                try
                {
                    if ((DateTime.Now - logiaeg).TotalSeconds >= 10)
                    {
                        logiaeg = DateTime.Now;
                        foreach (Leht l in lehed)
                        {
                            foreach (Element element in l.elemendid)
                            {
                                try
                                {
                                    if (element.GetType() == typeof(ElementAI))
                                    {
                                        ElementAI ai = (ElementAI)element;
                                        if (tööta) ai.Logi();
                                    }
                                    else if (element.GetType() == typeof(ElementCustomAI))
                                    {
                                        ElementCustomAI ai = (ElementCustomAI)element;
                                        if (tööta) ai.Logi();
                                    }
                                    else if (element.GetType() == typeof(ElementLoendurAI))
                                    {
                                        ElementLoendurAI ai = (ElementLoendurAI)element;
                                        if (tööta) ai.Logi();
                                    }
                                    else if (element.GetType() == typeof(ElementLogAI))
                                    {
                                        ElementLogAI ai = (ElementLogAI)element;
                                        if (tööta) ai.Logi();
                                    }
                                }
                                catch (Exception)
                                {
                                }
                            }
                        } 
                    }
                }
                catch (Exception)
                {
                }

                System.Threading.Thread.Sleep(50);
            }

        }

        

        private class Loendur
        {
            public int id;
            public string failinimi;
            public ElementAI elementAI;
            public ElementLoendurAI elementLoendurAI;
            public ElementLogAI elementLogAI;
            public ElementValue elementValue;
            public ElementCustomValue elementCustomValue;
            public String väärtus = "";
            public String tänane = "";
            public String tänase_aadress = "";
            public double praeguneVäärtus = 0.0f;
            public double eelmineVäärtus = 0.0f;
            public String vahe = "";
            public Type tüüp;

            public Loendur(int id, string failinimi)
            {
                this.id = id;
                this.failinimi = failinimi;
            }
        }

        private void Loendurid()
        {
            
        //DateTime loenduriaeg = DateTime.Now.Subtract(TimeSpan.FromMinutes(60));
            
            List<Loendur> loendurid = new List<Loendur>() { };
            loendurid.Add(new Loendur(201, "02MF01 Flotaatorieelne vooluhulgalugeja"));
            loendurid.Add(new Loendur(205, "05MF01 Settetahenduse vooluhulgalugeja"));
            loendurid.Add(new Loendur(207, "Pumpla vooluhulgalugeja"));
            loendurid.Add(new Loendur(211, "04MF01 Liigmuda vooluhulgalugeja"));
            loendurid.Add(new Loendur(219, "04MF02 Järve suunduv vooluhulgalugeja"));
            loendurid.Add(new Loendur(238, "06MF01 Permeaadi väljund 1"));
            loendurid.Add(new Loendur(239, "06MF02 Permeaadi väljund 2"));

            foreach (Loendur loendur in loendurid)
            {
                foreach (Leht l in lehed)
                {
                    foreach (Element element in l.elemendid)
                    {
                        if (element.id == loendur.id && element.GetType() == typeof(ElementAI))
                        {
                            loendur.elementAI = (ElementAI)element;
                            loendur.tüüp = typeof(ElementAI);
                        }
                        if (element.id == loendur.id && element.GetType() == typeof(ElementLoendurAI))
                        {
                            loendur.elementLoendurAI = (ElementLoendurAI)element;
                            loendur.tüüp = typeof(ElementLoendurAI);
                        }
                        if (element.id == loendur.id && element.GetType() == typeof(ElementLogAI))
                        {
                            loendur.elementLogAI = (ElementLogAI)element;
                            loendur.tüüp = typeof(ElementLogAI);
                        }
                        if (element.id == loendur.id && element.GetType() == typeof(ElementValue))
                        {
                            loendur.elementValue = (ElementValue)element;
                            loendur.tüüp = typeof(ElementValue);
                        }
                        if (element.id == loendur.id && element.GetType() == typeof(ElementCustomValue))
                        {
                            loendur.elementCustomValue = (ElementCustomValue)element;
                            loendur.tüüp = typeof(ElementCustomValue);
                        }
                    }
                }
            }

            while (this.Visible)
            {

                try
                {
                    //if ((DateTime.Now - loenduriaeg).TotalSeconds >= 3590 && DateTime.Now.Minute == 0) // loendurite logimise intervall sekundites
                    //{
                    //    loenduriaeg = DateTime.Now;

                    

                    if (DateTime.Now.Hour == 04 && DateTime.Now.Minute == 32)
                    {
                        logitud = false;
                    }

                    if (DateTime.Now.Hour == 04 && DateTime.Now.Minute == 30 && logitud == false) // logitakse kell 4:00
                    {
                        
                            foreach (Loendur loendur in loendurid)
                            {
                                loendur.praeguneVäärtus = 0.0;
                                loendur.vahe = "";
                                loendur.väärtus = "";
                                loendur.tänane = "";
                                loendur.tänase_aadress = "";
                            try
                                {
                                    if (loendur.tüüp == typeof(ElementAI)) loendur.väärtus = loendur.elementAI.väärtus;
                                    if (loendur.tüüp == typeof(ElementLoendurAI)) loendur.väärtus = loendur.elementLoendurAI.loendur;
                                    if (loendur.tüüp == typeof(ElementLoendurAI)) loendur.tänane = loendur.elementLoendurAI.tänane;
                                    if (loendur.tüüp == typeof(ElementLoendurAI)) loendur.tänase_aadress = loendur.elementLoendurAI.aadress_tänane_loendur;
                                    if (loendur.tüüp == typeof(ElementValue)) loendur.väärtus = loendur.elementValue.väärtus;
                                    if (loendur.tüüp == typeof(ElementCustomValue)) loendur.väärtus = loendur.elementCustomValue.väärtus;
                                    //loendur.praeguneVäärtus = double.Parse(loendur.väärtus);
                                    //if (loendur.praeguneVäärtus > loendur.eelmineVäärtus && loendur.eelmineVäärtus > 0f) loendur.vahe = (loendur.praeguneVäärtus - loendur.eelmineVäärtus).ToString("0.0");
                                    //loendur.eelmineVäärtus = loendur.praeguneVäärtus;
                                }
                                catch (Exception) { }
                                try
                                {
                                    File.AppendAllText("Loendurid/" + loendur.failinimi + " " + DateTime.Now.ToString("yyyy") + ".csv", DateTime.Now.ToString("yyyy-MM-dd") + "; " + DateTime.Now.ToString("HH:mm:ss") + "; " + loendur.väärtus + "; " + loendur.tänane + Environment.NewLine);
                                    System.Threading.Thread.Sleep(1000);
                                    plc.KirjutaDInt(loendur.tänase_aadress, "0");
                                    logitud = true;
                                }
                                catch (Exception) { }
                            }
                        
                    }

                    System.Threading.Thread.Sleep(1000);
                }
                catch (Exception) { }

            }

        }

        Element mouse_element;
        Element last_mouse_element;
        Point mouse_location;

               
        private void Form1_MouseDown(object sender, MouseEventArgs e)
        {
            try 
            {
                foreach (Element element in menüü.elemendid)
                {
                    if (element.MouseDown(e.Location))
                    {
                        mouse_element = element;
                        mouse_location = e.Location;
                        return;
                    }
                }
                foreach (Element element in leht.elemendid)
                {
                    if (element.MouseDown(e.Location))
                    {
                        mouse_element = element;
                        mouse_location = e.Location;
                    }
                }
                foreach (Leht l in lehed)
                {
                    if (l.MouseDown(e.Location))
                    {
                        leht.Peida();
                        leht = l;
                        leht.Näita();
                        menüü.elemendid.Clear();
                        //button1.Visible = (leht.nimi == "Pealeht");
                        //button2.Visible = (leht.nimi == "Pealeht");
                        //button3.Visible = (leht.nimi == "Pealeht");
                        //button4.Visible = (leht.nimi == "Pealeht");
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private void Form1_MouseHover(object sender, EventArgs e)
        {
            
        }

        private void Form1_MouseMove(object sender, MouseEventArgs e)
        {
            try
            {
                if (mouse_element != null && checkBoxLiigutamine.Checked)
                {
                    mouse_element.Liiguta(new Point(e.Location.X - mouse_location.X, e.Location.Y - mouse_location.Y));
                    mouse_location = e.Location;
                }
                else if (mouse_element != null && !checkBoxLiigutamine.Checked)
                {
                    mouse_element.Lohista(new Point(e.Location.X - mouse_location.X, e.Location.Y - mouse_location.Y), e.Location);
                    mouse_location = e.Location;
                }
                else
                {
                    foreach (Element element in leht.elemendid)
                    {
                        element.MouseHover(e.Location);
                    }
                    foreach (Element element in menüü.elemendid)
                    {
                        element.MouseHover(e.Location);
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private void Form1_MouseUp(object sender, MouseEventArgs e)
        {
            try
            { 
                if (mouse_element != null)
                {
                    if (!checkBoxLiigutamine.Checked) mouse_element.MouseUp(e.Location);
                    if (checkBoxLiigutamine.Checked) SalvestaAsukohad();
                    last_mouse_element = mouse_element;
                    mouse_element = null;
                }
                else
                {
                    menüü.elemendid.Clear();
                }
            }
            catch (Exception)
            {
            }
        }

        private void SalvestaAsukohad()
        {
            try
            { 
                string tulemus = "";
                foreach (Leht l in lehed)
                foreach (Element element in l.elemendid)
                {
                    tulemus += (tulemus == "" ? "" : ";") + element.id.ToString() + "," + element.kast.X + "," + element.kast.Y;
                }
                File.WriteAllText("asukohad.txt", tulemus);
            }
            catch (Exception)
            {
            }
        }

        private void LaeAsukohad()
        {
            try 
            { 
                if (File.Exists("asukohad.txt"))
                {
                    string tulemus = File.ReadAllText("asukohad.txt");
                    string[] jupid = tulemus.Split(';');
                    foreach (string jupp in jupid)
                    {
                        string[] osad = jupp.Split(',');
                        foreach (Leht l in lehed)
                        foreach (Element element in l.elemendid)
                        {
                            if (osad[0].Equals(element.id.ToString()))
                            {
                                element.kast.Location = new Point(Int32.Parse(osad[1]), Int32.Parse(osad[2]));
                                break;
                            }
                        }
                    }

                }
            }
            catch (Exception)
            {
            }
        }

        protected override void OnPaint(PaintEventArgs pe)
        {

            try
            {
                
                // Call the OnPaint method of the base class.
                base.OnPaint(pe);

                // get graphics
                Graphics g = pe.Graphics;

                // set quality
                g.CompositingQuality = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;

                // calculate dpi scaling
                //Element.scale = 1.5f;

                // taust
                g.FillRectangle(new SolidBrush(Color.White), 0, 0, 2560, 1500);

                // ülariba
                g.FillRectangle(new SolidBrush(Color.DarkGray), 0, 0, 2560, 30);

                // kellaaeg
                g.DrawString(DateTime.Now.ToLongTimeString(), new Font("Verdana", 48), new SolidBrush(Color.Black), 2200, 30);

                // lehed koos sisuga
                foreach (Element element in lehed)
                {
                    if (tööta) element.Joonista(g);
                }

                // debug - menüü taust
                if (menüü.elemendid.Count > 0)
                {
                    Element.drawShadow(g, Element.getRectPath(menüü.kast));
                }
                
                // menüü joonistamine
                foreach (Element element in menüü.elemendid)
                {
                    element.Joonista(g);
                }

                // debug
                if (mouse_element != null && checkBoxLiigutamine.Checked)
                {
                    g.DrawString(mouse_element.kast.Location.ToString() + " " + mouse_element.nimi, new Font("Verdana", 20), new SolidBrush(Color.Black), 0, 650);
                }

                // AJUTINE - KILLIMISE ASI
                if (!tööta)
                {
                    g.DrawString("Süsteemi töö peatatud!", new Font("Verdana", 50), new SolidBrush(Color.Red), 100, 300);
                }

                //Random rnd = new Random();
                //g.DrawString(rnd.Next(1, 1000).ToString(), new Font("Verdana", 20), new SolidBrush(Color.Black), 0, 20);
                //g.DrawString(step.ToString(), new Font("Verdana", 20), new SolidBrush(Color.Black), 0, 40);

            }
            catch (Exception)
            {
            }

        }

        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            try 
            { 
                if (checkBoxLiigutamine.Checked && last_mouse_element != null)
                {
                    switch (e.KeyCode)
                    {
                        case Keys.A:
                            last_mouse_element.Liiguta(new Point(-1, 0));
                            SalvestaAsukohad();
                            break;
                        case Keys.D:
                            last_mouse_element.Liiguta(new Point(1, 0));
                            SalvestaAsukohad();
                            break;
                        case Keys.W:
                            last_mouse_element.Liiguta(new Point(0, -1));
                            SalvestaAsukohad();
                            break;
                        case Keys.S:
                            last_mouse_element.Liiguta(new Point(0, 1));
                            SalvestaAsukohad();
                            break;
                    }
                }
            }
            catch (Exception)
            {
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            // väljumise nupp
            Application.Exit();
            uuendamine.Abort();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //System.Diagnostics.Process.Start("notepad.exe"); 
            System.Diagnostics.Process.Start("C:\\Program Files (x86)\\BlueBox\\BlueBoxSoft.exe");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("C:\\Visualiseerimine\\Loendurid");
        }

        private void button4_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Process.Start("C:\\Visualiseerimine\\Logi");
        }

        private void aGauge1_ValueInRangeChanged(object sender, ValueInRangeChangedEventArgs e)
        {

        }

        private void aGauge1_Click(object sender, EventArgs e)
        {
            graafik.SetAI(Filter1_keskmestatud, DateTime.Now.AddDays(-1));
        }

        private void aGauge2_Click(object sender, EventArgs e)
        {
            graafik.SetAI(Filter2_keskmestatud, DateTime.Now.AddDays(-1));
        }
    }
}
