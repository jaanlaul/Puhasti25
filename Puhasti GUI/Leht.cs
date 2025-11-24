using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public class Leht : Element
    {

        public List<Element> elemendid = new List<Element>();
        private bool näita = false;
        private int jrk;
        private string pildi_path = null;
        private Func<Graphics, bool> paintHandler;

        private Image pilt;

        public Leht(string nimi, string pildi_path, int jrk)
        {
            kast.Location = new Point(jrk * 160, 0);
            kast.Size = new Size(160, 30);

            this.nimi = nimi;
            this.pildi_path = pildi_path;
            this.jrk = jrk;

            if (pildi_path != null) pilt = Image.FromFile(pildi_path);
        }

        public Leht(string nimi, string pildi_path, int jrk, Func<Graphics, bool> paintHandler)
            : this(nimi, pildi_path, jrk)
        {
            this.paintHandler = paintHandler;
        }

        public void Lisa(Element element)
        {
            elemendid.Add(element);
        }

        public List<Element> Elemendid()
        {
            return elemendid;
        }

        public override void Uuenda()
        {

        }

        public void Näita()
        {
            näita = true;
        }

        public void Peida()
        {
            näita = false;
        }

        public override void Joonista(Graphics g)
        {

            StringFormat sf = new StringFormat();

            g.FillRectangle(new SolidBrush(näita ? Color.White : Color.DarkGray), kast);

            sf.Alignment = StringAlignment.Center;
            sf.LineAlignment = StringAlignment.Center;
            g.DrawString(nimi, new Font("Roboto", 15), new SolidBrush(näita ? Color.Black : Color.White), Element.alignTextRect(kast), sf);

            if (näita)
            {
                // joonista taustapilt
                if (pilt != null) g.DrawImage(pilt, 0, 30, pilt.Width, pilt.Height);

                // vajadusel kutsu välja lisa-joonistus-funktsioon
                if (paintHandler != null)
                {
                    try
                    {
                        paintHandler(g);
                    }
                    catch (Exception) { }
                }

                // joonista elemendid
                foreach (Element element in elemendid)
                {
                    element.Joonista(g);
                }
            }

        }

        public override void Klikk()
        {
            
        }

    }
}
