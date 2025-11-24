using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public class ElementGraafik : Element
    {

        //private ElementAI ai;
        public DateTime origAlgusAeg;
        public DateTime origLõppAeg;
        public DateTime algusAeg;
        public DateTime lõppAeg;
        //private List<Punkt> punktid;
        //private GraphicsPath graafik;
        private int mouse_x = -1;
        private Leht leht;
        private Form1 form;

        private List<ElementAI> kõikAId;
        private List<ElementAI> kuvatavadAId;
        private List<Joon> jooned;
        private List<Ühik> skaalad;

        private bool zoomSees = false;

        private Element buttonTagasi;
        private Element buttonSeadista;

        public ElementGraafik(int id, string nimi, int laius, int kõrgus, Leht leht, Form1 form)
        {
            kast.Location = new Point(50, 120);
            kast.Size = new Size(laius == 0 ? 1000 : laius, kõrgus == 0 ? 500 : kõrgus);

            kõikAId = new List<ElementAI>();
            kuvatavadAId = new List<ElementAI>();

            algusAeg = DateTime.Now.AddDays(1);
            lõppAeg = DateTime.Now;

            buttonSeadista = new ElementButton(0, "Vali kuupäev ja mõõtmised", kast.X + kast.Width - 207, kast.Y, 200, 50, delegate() { seadista(); return true; });

            this.nimi = nimi;
            this.leht = leht;
            this.form = form;
            this.id = id;
        }

        public void SetAI(List<ElementAI> aid, DateTime algus, DateTime lõpp) {

            this.kuvatavadAId = aid;
            this.algusAeg = algus;
            this.lõppAeg = lõpp;

            jooned = new List<Joon>();
            skaalad = new List<Ühik>();

            foreach (ElementAI ai in aid)
            {
                jooned.Add(new Joon(ai, algus, lõpp, kast));
                if (!skaalad.Contains(ai.ühik)) skaalad.Add(ai.ühik);
            }

            form.leht.Peida();
            form.leht = this.leht;
            form.leht.Näita();
            menüü.elemendid.Clear();


        }

        public void SetAI(ElementAI ai, DateTime aeg)
        {
            List<ElementAI> list = new List<ElementAI>();
            list.Add(ai);
            SetAI(list, aeg.AddDays(-6), aeg.AddDays(1));
        }

        private int downX = 0;
        private int upX = 0;

        private class Punkt
        {
            public PointF punkt;
            public string aeg;
            public string väärtus;

            public Punkt(string aeg, string väärtus, PointF punkt)
            {
                this.aeg = aeg;
                this.väärtus = väärtus;
                this.punkt = punkt;
            }
        }

        private class Joon
        {
            public ElementAI ai;
            public GraphicsPath graafik;
            public List<Punkt> punktid;

            public Joon(ElementAI ai, DateTime algus, DateTime lõpp, Rectangle kast)
            {
                this.ai = ai;

                string logs = "";

                for (DateTime aeg = algus.Date; aeg < lõpp; aeg = aeg.AddDays(1))
                try
                {
                    //Console.WriteLine("Loading date " + aeg.ToShortDateString());
                    logs += System.IO.File.ReadAllText("Log/" + ai.seadme_id + "_" + aeg.ToString("yyyyMMdd") + ".txt");
                }
                catch (Exception e)
                {
                }

                // DEBUG
                //logs = "2016-02-09 0:14:42;11,4\n2016-02-09 0:24:42;13,31\n2016-02-09 0:34:40;15,29\n2016-02-09 0:44:03;18,29\n2016-02-09 0:54:06;14,29\n2016-02-09 0:59:05;10,29\n2016-02-09 1:10:05;0,5\n2016-02-09 1:30:05;-0,3\n2016-02-09 1:50:05;25,7\n2016-02-09 2:10:05;17,7\n2016-02-09 2:30:05;15,2";

                string[] jupid = logs.Split(new string[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

                graafik = new GraphicsPath();
                punktid = new List<Punkt>();
                PointF eelmine = new PointF(0, 0);

                double kokkuSekundeid = (lõpp - algus).TotalSeconds;

                int c = 0;

                foreach (String jupp in jupid)
                {
                    try
                    {
                        string[] j = jupp.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);
                        DateTime jupiaeg = DateTime.Parse(j[0]);
                        if (jupiaeg >= algus && jupiaeg <= lõpp)
                        {
                            double vahe = (jupiaeg - algus).TotalSeconds;
                            float väärtus = (j[1] == "N/A" ? 0 : (j[1] == "ERR" ? 0 : float.Parse(j[1])));
                            //float väärtus = (j[1] == "N/A" ? 0 : (j[1] == "ERR" ? 0 : float.Parse(j[1])));
                            if (väärtus > 800.0 || väärtus < -500.0) continue;
                            PointF uus = new PointF((float)(vahe / kokkuSekundeid * kast.Size.Width + kast.Location.X), (float)(kast.Size.Height - ((väärtus - ai.ühik.graafikMiinimum) / (ai.ühik.graafikMaksimum - ai.ühik.graafikMiinimum) * kast.Size.Height) + kast.Location.Y));
                            punktid.Add(new Punkt(j[0], j[1], uus));
                            if (c > 0)
                            {
                                graafik.AddLine(eelmine, uus);
                            }
                            eelmine = uus;
                            c++;
                        }
                    }
                    catch (Exception) { }
                }
            }

        }

        public override void Uuenda()
        {
        }

        public override bool MouseDown(Point location)
        {
            downX = location.X;

            if (buttonTagasi != null) buttonTagasi.MouseDown(location);
            if (buttonSeadista != null) buttonSeadista.MouseDown(location);

            return base.MouseDown(location);
        }

        public override void MouseUp(Point location)
        {
            if (buttonTagasi != null) buttonTagasi.MouseUp(location);
            if (buttonSeadista != null) buttonSeadista.MouseUp(location);
            upX = location.X;
            if (upX - downX > 15) zoom();
            upX = 0;
            downX = 0;
        }

        public override void MouseHover(Point location)
        {
            base.MouseHover(location);
            mouse_x = location.X;
            //upX = location.X;

            if (buttonTagasi != null) buttonTagasi.MouseHover(location);
            if (buttonSeadista != null) buttonSeadista.MouseHover(location);
        }

        public override void Lohista(Point offset, Point location)
        {
            upX = location.X;
        }

        public override void Klikk()
        {
        }

        public override void Joonista(Graphics g)
        {

            StringFormat sf = new StringFormat();

            g.DrawRectangle(new Pen(Color.Black, 1), kast);

            // selectimise joon
            g.FillRectangle(new SolidBrush(Color.FromArgb(30, Color.Green)), new Rectangle(downX, kast.Location.Y, upX - downX, kast.Size.Height));

            if (skaalad != null)
            {
                int c = 1;

                foreach (Ühik skaala in skaalad)
                {

                    g.DrawString(skaala.nimi, new Font("Roboto", 10), new SolidBrush(Color.Black), kast.X - 30 * c, kast.Y - 25);
                    g.DrawString(skaala.graafikMaksimum.ToString("0"), new Font("Roboto", 10), new SolidBrush(Color.Black), kast.X - 30 * c, kast.Y - 8);
                    g.DrawString(skaala.graafikMiinimum.ToString("0"), new Font("Roboto", 10), new SolidBrush(Color.Black), kast.X - 30 * c, kast.Y + kast.Height - 8);

                    foreach (float j in skaala.graafikJooned)
                    {
                        float y = (float)(kast.Size.Height - ((j - skaala.graafikMiinimum) / (skaala.graafikMaksimum - skaala.graafikMiinimum) * kast.Size.Height) + kast.Location.Y);
                        g.DrawLine(new Pen(Color.LightBlue), new PointF(kast.Location.X, y), new PointF(kast.Location.X + kast.Size.Width, y));
                        g.DrawString(j.ToString("0"), new Font("Roboto", 10), new SolidBrush(Color.Black), kast.X - 30 * c, y - 8);
                    }

                    c++;
                }
            }

            if (jooned != null)
            {

                int c = 0;

                foreach (Joon joon in jooned)
                {

                    g.DrawString(joon.ai.nimi + ", " + joon.ai.ühik.nimi, new Font("Roboto", 12), new SolidBrush(joon.ai.graafikuVärv),kast.X + kast.Width, kast.Y + 20*c);

                    //g.DrawLine(new Pen(Color.LightBlue), new Point(kast.Location.X, kast.Location.Y + kast.Size.Height * 2 / 3), new Point(kast.Location.X + kast.Size.Width, kast.Location.Y + kast.Size.Height * 2 / 3));

                    g.DrawPath(new Pen(joon.ai.graafikuVärv, 1), joon.graafik);

                    if (mouse_x >= kast.X && mouse_x < kast.X + kast.Width)
                    {
                        foreach (Punkt punkt in joon.punktid)
                        {
                            if (mouse_x <= punkt.punkt.X)
                            {
                                g.FillEllipse(new SolidBrush(Color.Black), punkt.punkt.X - 2, punkt.punkt.Y - 2, 4, 4);
                                if (joon.ai.ühik.nimi == "Tsükli ID")
                                {
                                    string tsükkel;
                                    switch (punkt.väärtus)
                                    {
                                        case "0":
                                            tsükkel = "F1 peatatud";
                                            break;
                                        case "1":
                                            tsükkel = "F1 ootereziimil";
                                            break;
                                        case "2":
                                            tsükkel = "F1 töös";
                                            break;
                                        case "3":
                                            tsükkel = "F1 pausil";
                                            break;
                                        case "4":
                                            tsükkel = "F1 tagasipesu";
                                            break;
                                        case "5":
                                            tsükkel = "F1 õhueraldus";
                                            break;
                                        case "6":
                                            tsükkel = "F1 keemiline tagasipesu";
                                            break;
                                        case "7":
                                            tsükkel = "F1 keemiline hoolduspesu";
                                            break;
                                        case "8":
                                            tsükkel = "";
                                            break;
                                        case "9":
                                            tsükkel = "F1 teisel pausil";
                                            break;
                                        case "10":
                                            tsükkel = "F2 peatatud";
                                            break;
                                        case "11":
                                            tsükkel = "F2 ootereziimil";
                                            break;
                                        case "12":
                                            tsükkel = "F2 töös";
                                            break;
                                        case "13":
                                            tsükkel = "F2 pausil";
                                            break;
                                        case "14":
                                            tsükkel = "F2 tagasipesu";
                                            break;
                                        case "15":
                                            tsükkel = "F2 õhueraldus";
                                            break;
                                        case "16":
                                            tsükkel = "F2 keemiline tagasipesu";
                                            break;
                                        case "17":
                                            tsükkel = "F2 keemiline hoolduspesu";
                                            break;
                                        case "18":
                                            tsükkel = "";
                                            break;
                                        case "19":
                                            tsükkel = "F2 teisel pausil";
                                            break;
                                        case "20":
                                            tsükkel = "";
                                            break;
                                        case "21":
                                            tsükkel = "F1 keemilise pesu ettevalmistus";
                                            break;
                                        case "22":
                                            tsükkel = "F1 keemilise pesu esmane doseerimine";
                                            break;
                                        case "23":
                                            tsükkel = "F1 keemilise pesu esmane reageerimisaeg";
                                            break;
                                        case "24":
                                            tsükkel = "F1 keemilise pesu täiendav doseerimine";
                                            break;
                                        case "25":
                                            tsükkel = "F1 keemilise pesu täiendav reageerimisaeg";
                                            break;
                                        case "26":
                                            tsükkel = "F1 neutralisatsioon";
                                            break;
                                        case "27":
                                            tsükkel = "F1 keemilise pesu järgne aereerimine";
                                            break;
                                        case "28":
                                            tsükkel = "";
                                            break;
                                        case "29":
                                            tsükkel = "";
                                            break;
                                        case "30":
                                            tsükkel = "";
                                            break;
                                        case "31":
                                            tsükkel = "F2 keemilise pesu ettevalmistus";
                                            break;
                                        case "32":
                                            tsükkel = "F2 keemilise pesu esmane doseerimine";
                                            break;
                                        case "33":
                                            tsükkel = "F2 keemilise pesu esmane reageerimisaeg";
                                            break;
                                        case "34":
                                            tsükkel = "F2 keemilise pesu täiendav doseerimine";
                                            break;
                                        case "35":
                                            tsükkel = "F2 keemilise pesu täiendav reageerimisaeg";
                                            break;
                                        case "36":
                                            tsükkel = "F2 neutralisatsioon";
                                            break;
                                        case "37":
                                            tsükkel = "F2 keemilise pesu järgne aereerimine";
                                            break;
                                        case "38":
                                            tsükkel = "";
                                            break;
                                        case "39":
                                            tsükkel = "";
                                            break;
                                        case "40":
                                            tsükkel = "";
                                            break;
                                        default:
                                            tsükkel = "";
                                            break;
                                    }
                                    g.DrawString(tsükkel + " — " + punkt.aeg, new Font("Roboto", 12), new SolidBrush(Color.Black), punkt.punkt.X, punkt.punkt.Y + 10);
                                }
                                else if (joon.ai.ühik.nimi == "Kemikaali ID")
                                {
                                    string keemia;
                                    switch (punkt.väärtus)
                                    {
                                        case "0":
                                            keemia = "F1 keemilist tagasipesu ei toimu";
                                            break;
                                        case "1":
                                            keemia = "F1 sidrunhappe pesu";
                                            break;
                                        case "2":
                                            keemia = "F1 NaOCl pesu";
                                            break;
                                        case "4":
                                            keemia = "F2 keemilist tagasipesu ei toimu";
                                            break;
                                        case "5":
                                            keemia = "F2 sidrunhappe pesu";
                                            break;
                                        case "6":
                                            keemia = "F2 NaOCl pesu";
                                            break;
                                        default:
                                            keemia = "";
                                            break;
                                    }
                                    g.DrawString(keemia + " — " + punkt.aeg, new Font("Roboto", 12), new SolidBrush(Color.Black), punkt.punkt.X, punkt.punkt.Y + 10);
                                }
                                else
                                {
                                    g.DrawString(punkt.väärtus + " " + joon.ai.ühik.nimi + " — " + punkt.aeg, new Font("Roboto", 12), new SolidBrush(Color.Black), punkt.punkt.X, punkt.punkt.Y + 10);
                                }
                                break;
                            }
                        }
                    
                    }

                    c++;
                }
            }

            if (algusAeg != null)
            {
                g.DrawString(algusAeg.ToString("dd.MM.yyyy HH:mm:ss"), new Font("Roboto", 10), new SolidBrush(Color.Black), kast.X, kast.Y + kast.Height + 10);
                g.DrawString(lõppAeg.ToString("dd.MM.yyyy HH:mm:ss"), new Font("Roboto", 10), new SolidBrush(Color.Black), kast.X + kast.Width - 130, kast.Y + kast.Height + 10);
            }

            if (buttonTagasi != null) buttonTagasi.Joonista(g);
            if (buttonSeadista != null) buttonSeadista.Joonista(g);
            
        }

        private void zoom()
        {
            double kokkuSekundeid = (lõppAeg - algusAeg).TotalSeconds;
            double alates = (double)(downX - kast.Location.X) / kast.Size.Width * kokkuSekundeid;
            double kuni = (double)(upX - kast.Location.X) / kast.Size.Width * kokkuSekundeid;
            DateTime zoomAlgusAeg = algusAeg.AddSeconds(alates);
            DateTime zoomLõppAeg = algusAeg.AddSeconds(kuni);

            if (!zoomSees)
            {
                origAlgusAeg = algusAeg;
                origLõppAeg = lõppAeg;
            }
            zoomSees = true;

            buttonTagasi = new ElementButton(1, "Tagasi", kast.X, kast.Y, 100, 50, delegate() { resetZoom(); return true; });

            SetAI(kuvatavadAId, zoomAlgusAeg, zoomLõppAeg);
        }

        private void resetZoom()
        {
            zoomSees = false;
            buttonTagasi = null;
            SetAI(kuvatavadAId, origAlgusAeg, origLõppAeg);
        }

        private void seadista()
        {
            FormGraafikuValik vorm = new FormGraafikuValik(this, kõikAId, kuvatavadAId, algusAeg, lõppAeg);
            vorm.Show();
        }

        public void addAI(ElementAI ai)
        {
            kõikAId.Add(ai);
        }

       
    }
}
