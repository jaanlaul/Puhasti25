using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class ElementOnOffTextDelegate : Element
    {
        private float fontSize;
        private string aadress;
        private bool showIfOff;
        private bool väärtus2 = false;
        private Color värv;
        private Func<Element, bool> updateHandler;
        public string nimi;

        public ElementOnOffTextDelegate(int id, float fontSize, string aadress, bool showIfOff, Color värv, Func<Element, bool> updateHandler) //
        {
            this.id = id;
            kast.Location = new Point(100, 100);
            this.nimi = nimi;
            this.fontSize = fontSize;
            this.aadress = aadress;
            this.showIfOff = showIfOff;
            this.värv = värv;
            this.updateHandler = updateHandler;
        }

        public override void Uuenda()
        {
            try
            {
                väärtus2 = plc.LoeBit(aadress);
                resetError();
                if (updateHandler != null) updateHandler(this);
                Size suurus = MenuText.MeasureString(nimi, new Font("Roboto", fontSize), 500).ToSize();
                //kast.Size = new Size(suurus.Width + 10, suurus.Height);
                kast.Size = new Size(200, suurus.Height);
            }
            catch (Exception ex)
            {
                setError();
            }
            
        }

        public override void Joonista(Graphics g)
        {
            if (väärtus2 && !showIfOff || !väärtus2 && showIfOff)
            {
                StringFormat sf = new StringFormat();
                sf.Alignment = StringAlignment.Center;
                sf.LineAlignment = StringAlignment.Center;

                if (error) g.FillRectangle(colorBackError, kast);

                g.DrawString(nimi, new Font("Roboto", fontSize), new SolidBrush(värv), kast, sf);
            }
        }

        public override void Klikk()
        {
            menüü.elemendid.Clear();
        }

    }
}
