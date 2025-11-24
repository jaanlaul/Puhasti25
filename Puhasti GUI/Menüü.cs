using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public class Menüü
    {
        private static Menüü instance;

        public List<Element> elemendid = new List<Element>();

        public Rectangle kast = new Rectangle(0, 0, 0, 0);

        public bool vajabUuendamist = false;

        public static Menüü getInstance()
        {
            if (instance == null)
            {
                instance = new Menüü();
            }
            return instance;
        }

        public void arvutaAsukohad(Rectangle isandKast)
        {
            int x = isandKast.X + isandKast.Width + 10 + 250 < 2560 ? isandKast.X + isandKast.Width + 10 : isandKast.X - 10 - 250;
            int y = isandKast.Y - 5;
            kast.Location = new Point(x + 1, y + 1);
            int height = 0;
            int width = 250;

            foreach (Element element in elemendid)
            {
                element.kast.X = x;
                element.kast.Y = y;
                y += element.kast.Height;
                height += element.kast.Height;
                width = element.kast.Width;
            }

            if (y > 1440)
            {
                int yOffset = 1440 - y;
                foreach (Element element in elemendid)
                {
                    element.Liiguta(new Point(0, yOffset));
                }
                kast.Location = new Point(x, kast.Location.Y + yOffset);
            }

            kast.Size = new Size(width - 2, height - 2);

        }

    }
}
