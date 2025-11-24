using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class MenuKeypad : Element
    {
        private string aadress = "";

        private float miinimum;
        private float maksimum;

        private int uus = 0;
        private int komakohti = 0;
        private bool koma = false;
        private bool miinus = false;
        private float koef;

        ElementParam.Tüüp tüüp;

        private List<Nupp> nupud = new List<Nupp>();

        public MenuKeypad(string nimi, string aadress, float miinimum, float maksimum, ElementParam.Tüüp tüüp, float koef, Rectangle isandKast)
        {
            int x = isandKast.X + isandKast.Width + 10 + 250 < 2560 ? isandKast.X + isandKast.Width + 10 : isandKast.X - 10 - 250;
            int y = isandKast.Y - 5;

            kast.Location = new Point(x, y);
            kast.Size = new Size(260, 440);

            this.nimi = nimi;
            this.aadress = aadress;
            this.miinimum = miinimum;
            this.maksimum = maksimum;
            this.tüüp = tüüp;
            this.koef = koef;

            nupud.Add(new Nupp(0, "1", this));
            nupud.Add(new Nupp(1, "2", this));
            nupud.Add(new Nupp(2, "3", this));
            nupud.Add(new Nupp(3, "4", this));
            nupud.Add(new Nupp(4, "5", this));
            nupud.Add(new Nupp(5, "6", this));
            nupud.Add(new Nupp(6, "7", this));
            nupud.Add(new Nupp(7, "8", this));
            nupud.Add(new Nupp(8, "9", this));
            nupud.Add(new Nupp(9, "-", this));
            nupud.Add(new Nupp(10, "0", this));
            if (tüüp == ElementParam.Tüüp.Float || koef != 1f) nupud.Add(new Nupp(11, ",", this));
            nupud.Add(new Nupp(12, "<-", this));
            nupud.Add(new Nupp(13, "X", this));
            nupud.Add(new Nupp(14, "OK", this));
        }

        public override void Uuenda()
        {
        }

        public override void Joonista(Graphics g)
        {
            drawMenuRectangle(false, g);

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Near;
            g.DrawString("Uus väärtus: " + Väärtus().ToString(), new Font("Roboto", 15), error ? new SolidBrush(Color.Pink) : new SolidBrush(Color.White), kast, sf);

            foreach (Nupp nupp in nupud)
            {
                nupp.Joonista(g);
            }

        }

        public override void Klikk()
        {
            
        }

        public override bool MouseDown(Point location)
        {
            foreach (Nupp nupp in nupud)
            {
                nupp.MouseDown(location);
            }
            return base.MouseDown(location);
        }

        public override void MouseUp(Point location)
        {
            foreach (Nupp nupp in nupud)
            {
                nupp.MouseUp(location);
            }
        }

        public override void Liiguta(Point offset)
        {
            base.Liiguta(offset);
            foreach (Nupp nupp in nupud)
            {
                nupp.Liiguta(offset);
            }
        }

        public void Keypad(int key_id)
        {
            if (key_id < 9)
            {
                uus = uus * 10 + key_id + 1;
                if (koma) komakohti++;
            }
            if (key_id == 9) miinus = !miinus;
            if (key_id == 10)
            {
                uus = uus * 10;
                if (koma) komakohti++;
            }
            if (key_id == 11)
            {
                koma = true;
            }
            if (key_id == 12)
            {
                uus = uus / 10;
                if (koma) komakohti--;
                if (komakohti < 0)
                {
                    komakohti = 0;
                    koma = false;
                }
            }
            if (key_id == 13)
            {
                uus = 0;
                koma = false;
                komakohti = 0;
                miinus = false;
            }
            if (key_id == 14)
            {
                try
                {
                    if (tüüp == ElementParam.Tüüp.Float)
                    {
                        plc.KirjutaFloat(aadress, (Väärtus() / koef).ToString());
                    }
                    else if (tüüp == ElementParam.Tüüp.Int16)
                    {
                        plc.KirjutaInt(aadress, Math.Round(Väärtus() / koef).ToString());
                    }
                    else if (tüüp == ElementParam.Tüüp.Int32)
                    {
                        plc.KirjutaDInt(aadress, Math.Round(Väärtus() / koef).ToString());
                    }
                    resetError();
                }
                catch (Exception ex)
                {
                    setError();
                }
                
            }
        }

        private float Väärtus()
        {
            float tulemus = uus / (float)Math.Pow(10, komakohti) * (miinus ? -1 : 1);
            if (tulemus > maksimum) tulemus = maksimum;
            if (tulemus < miinimum) tulemus = miinimum;
            return tulemus;
        }

        private class Nupp : Element
        {
            MenuKeypad isand;

            public Nupp (int id, string nimi, MenuKeypad isand) {
                this.isand = isand;
                kast.Location = new Point(isand.kast.X + (id % 3 * 80) + 10, isand.kast.Y + (id / 3 * 80) + 30);
                kast.Size = new Size(80, 80);
                this.nimi = nimi;
                this.id = id;
            }

            public override void Uuenda()
            {
            }

            public override void MouseUp(Point location)
            {
                vajutus = false;
                bool val = kast.Contains(location);
                if (val) this.Klikk();
            }

            public override void Joonista(Graphics g)
            {

                StringFormat sf = new StringFormat();

                if (valitud) g.FillRectangle(new SolidBrush(Color.Black), kast.Location.X - 5, kast.Location.Y - 5, kast.Size.Width + 10, kast.Size.Height + 10);
                g.FillRectangle(new SolidBrush(vajutus ? Color.Black : Color.LightGray), kast);
                g.DrawRectangle(new Pen((hover ? Color.Black : Color.DarkGray), 1), kast);

                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;
                g.DrawString(nimi, new Font("Roboto", 25), new SolidBrush(Color.Black), kast, sf);

                AnimKlikkRender(g);
            }

            public override void Klikk()
            {
                isand.Keypad(id);

                AnimKlikkStart();
            }
        }

    }
}
