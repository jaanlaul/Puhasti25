using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class MenuToggle : Element
    {
        private string aadress;
        private string tekst;
        private string seadme_nimi;
        private bool väärtus = false;

        private Color colorSees = Color.LightGreen;

        private Func<PLC, bool> klikk_handler;
        private Func<PLC, bool> väärtus_handler;

        public MenuToggle(string nimi, string tekst, string aadress, string seadme_nimi, Func<PLC, bool> väärtus_handler, Func<PLC, bool> klikk_handler)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(250, 30);

            this.nimi = nimi;
            this.aadress = aadress;
            this.seadme_nimi = seadme_nimi;
            this.tekst = tekst;
            this.klikk_handler = klikk_handler;
            this.väärtus_handler = väärtus_handler;
        }

        public MenuToggle(string nimi, string tekst, string aadress, string seadme_nimi, Func<PLC, bool> väärtus_handler, Func<PLC, bool> klikk_handler, Color colorSees)
            : this(nimi, tekst, aadress, seadme_nimi, väärtus_handler, klikk_handler)
        {
            this.colorSees = colorSees;;
        }

        public override void Uuenda()
        {

            try
            {
                if (väärtus_handler != null)
                {
                    väärtus = väärtus_handler(plc);
                }
                else
                {
                    väärtus = plc.LoeBit(aadress);
                }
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

            drawMenuRectangle(true, g);

            Rectangle datakast = new Rectangle(kast.X + 4, kast.Y + 4, 66, 22);
            g.FillRectangle(new SolidBrush((error ? Color.Pink : väärtus ? colorSees : Color.DarkGray)), datakast);

            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(tekst, new Font("Roboto", 12), new SolidBrush(Color.Black), alignTextRect(datakast), sf);

            Rectangle tekstikast = new Rectangle(kast.X + 74, kast.Y + 2, 190, 26);

            sf.Alignment = StringAlignment.Near;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(nimi, new Font("Roboto", 11), new SolidBrush(vajutus ? Color.Black : Color.White), alignTextRect(tekstikast), sf);

            AnimKlikkRender(g);
        }

        public void SetKlikkHandler(Func<PLC, bool> klikk_handler) {
            this.klikk_handler = klikk_handler;
        }

        public override void Klikk()
        {
            if (plc != null)
            {
                try
                {
                    if (klikk_handler != null)
                    {
                        klikk_handler(plc);
                        File.AppendAllText("Logi/" + DateTime.Now.ToString("yyyyMMdd") + ".txt", DateTime.Now.ToString("yyyy-MM-dd  HH:mm:ss") + "; " + seadme_nimi + "; " + nimi + "; " + tekst + ";" + Environment.NewLine, Encoding.UTF8);
                    }
                    else
                    {
                        plc.KirjutaBit(aadress, !väärtus);
                    }
                    resetError();
                }
                catch (Exception ex)
                {
                    setError();
                }
            }

            AnimKlikkStart();
            menüü.vajabUuendamist = true;
            this.Uuenda();


        }

    }
}
