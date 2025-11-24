using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class MenuSlider : Element
    {
        private string aadress = "";
        private int väärtus = 0;
        private int koefitsent = 1;
        private int miinimum;
        private int maksimum;
        private int max;
        private int slaider = 0;

        public MenuSlider(string nimi, string aadress, int miinimum, int max, int koefitsent)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(250, 30);
            this.nimi = nimi;
            this.aadress = aadress;
            this.miinimum = miinimum;
            this.maksimum = maksimum;
            this.max = max;
            this.koefitsent = koefitsent;
            
        }

        public override void Uuenda()
        {
            try
            {
                väärtus = plc.LoeInt(aadress);
                resetError();
            }
            catch (Exception ex)
            {
                setError();
            }
        }

        public override void Joonista(Graphics g)
        {
            maksimum = max * koefitsent;
            drawMenuRectangle(true, g);

            int uus_väärtus = väärtus + slaider;
            if (uus_väärtus > maksimum && slaider != 00) uus_väärtus = maksimum ;
            if (uus_väärtus < miinimum && slaider != 00) uus_väärtus = miinimum;

            float täituvus = (float)uus_väärtus / ((float)maksimum  - (float)miinimum);
            if (täituvus < 0) täituvus = 0;
            if (täituvus > 1) täituvus = 1;

            g.FillRectangle(new SolidBrush(slaider == 0 ? Color.DarkGray : Color.LightGreen), kast.X + 4, kast.Y + 4, kast.Width * täituvus - 8, kast.Height - 8);

            StringFormat sf = new StringFormat();
            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(nimi + ": " + (uus_väärtus / koefitsent).ToString(), new Font("Roboto", 12), new SolidBrush(vajutus ? Color.Black : Color.White), alignTextRect(kast), sf);

            AnimKlikkRender(g);

        }

        public override void Lohista(Point offset, Point location)
        {
            maksimum = max * koefitsent;
            int ühik = (maksimum - miinimum) / kast.Width;
            slaider += (offset.X * ühik);
        }

        public override void Klikk()
        {
            maksimum = max * koefitsent;
            int uus_väärtus = väärtus + slaider;
            if (uus_väärtus > maksimum) uus_väärtus = maksimum;
            if (uus_väärtus < miinimum) uus_väärtus = miinimum;

            //int korrigeeritud_väärtus = uus_väärtus * koefitsent;

            try
            {
                plc.KirjutaInt(aadress, uus_väärtus.ToString());
                resetError();
            }
            catch (Exception)
            {
                setError();
            }
            slaider = 0;

            AnimKlikkStart();
            this.Uuenda();
        }

        public override void MouseUp(Point location)
        {
            vajutus = false;
            valitud = kast.Contains(location);
            this.Klikk();
            //this.Uuenda();
        }

    }
}
