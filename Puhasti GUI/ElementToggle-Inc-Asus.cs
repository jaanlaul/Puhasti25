using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FINS_Test
{
    class ElementToggle : Element
    {

        private PLC plc;

        private string aadress;
        private string tekst;

        private bool väärtus = false;
        private bool error = false;

        public ElementToggle(string nimi, string tekst, string aadress, int x, int y)
        {
            kast.Location = new Point(x, y);
            kast.Size = new Size(150, 30);

            this.nimi = nimi;
            this.aadress = aadress;
            this.tekst = tekst;
        }

        public override void Uuenda(PLC plc)
        {

            this.plc = plc;

            try
            {
                väärtus = plc.LoeBit(aadress);
                error = false;
            }
            catch (InvalidDataException ex)
            {
                error = true;
            }

        }

        public override void Joonista(Graphics g)
        {
            g.FillRectangle(new SolidBrush((error ? Color.Pink : (väärtus ? Color.LightGreen : Color.LightGray))), kast);
            g.DrawRectangle(new Pen((hover ? Color.Black : Color.LightGray), 1), kast);
            g.DrawString(tekst, new Font("Roboto", 15), new SolidBrush(Color.Black), kast);
        }

        public override void Klikk()
        {
            if (plc != null)
            {
                plc.KirjutaBit(aadress, !väärtus);
            }
        }

    }
}
