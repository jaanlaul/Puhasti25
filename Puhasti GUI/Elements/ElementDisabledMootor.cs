using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementDisabledMootor : Element
    {
        private ElementMootor.Tüüp tüüp;
        public bool sees = false;
        private string aadressSees;

        public ElementDisabledMootor(int id, string nimi, ElementMootor.Tüüp tüüp)
        {
            kast.Location = new Point(100, 100);
            kast.Size = new Size(40, 40);

            this.nimi = nimi;
            this.id = id;
            this.tüüp = tüüp;
        }

        public ElementDisabledMootor(int id, string nimi, ElementMootor.Tüüp tüüp, string aadressSees)
            : this(id, nimi, tüüp)
        {
            this.aadressSees = aadressSees;
        }

        public override void Uuenda()
        {
            if (aadressSees != null)
                try
                {
                    sees = plc.LoeBit(aadressSees);
                    resetError();
                }
                catch (Exception ex)
                {
                    setError();
                }
        }

        public override void Joonista(Graphics g)
        {
            valitud = false;
            vajutus = false;
            hover = false;

            drawStandardEllipse(sees, false, false, g);
            
            ElementMootor.drawElementSymbol(kast, tüüp, sees, 0f, false, false, g);

            g.FillEllipse(colorDisabledOverlay, kast);

        }

        public override void Klikk()
        {
        }

    }
}
