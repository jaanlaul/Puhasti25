using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementOnOffPilt : Element
    {

        private string aadress;
        private Image pilt_on;
        private Image pilt_off;

        private bool väärtus = false;

        public ElementOnOffPilt(int id, string nimi, string aadress, string pilt_on, string pilt_off)
        {
            if (pilt_on != null) this.pilt_on = Image.FromFile(pilt_on);
            if (pilt_off != null) this.pilt_off = Image.FromFile(pilt_off);

            kast.Location = new Point(100, 100);

            if (this.pilt_on != null)
            {
                kast.Size = new Size(this.pilt_on.Width, this.pilt_on.Height);
            }
            else if (this.pilt_off != null)
            {
                kast.Size = new Size(this.pilt_off.Width, this.pilt_off.Height);
            }
            else
            {
                kast.Size = new Size(100, 100);
            }

            this.nimi = nimi;
            this.aadress = aadress;

            this.id = id;
        }

        public override void Uuenda()
        {
            try
            {
                väärtus = plc.LoeBit(aadress);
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

            //drawStandardRectangle(false, false, false, g);

            if (pilt_on != null && väärtus) g.DrawImage(pilt_on, kast);
            if (pilt_off != null && !väärtus) g.DrawImage(pilt_off, kast);

            if (error) g.FillRectangle(colorBackError, kast);

            AnimKlikkRender(g);

        }

        public override void Klikk()
        {
            menüü.elemendid.Clear();
            menüü.elemendid.Add(new MenuText(nimi));
            menüü.arvutaAsukohad(kast);

            AnimKlikkStart();
            
        }

    }
}
