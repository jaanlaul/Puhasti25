using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace Puhasti
{
    public abstract class Element
    {
        public PLC plc = PLC.getInstance();
        public Menüü menüü = Menüü.getInstance();

        public System.Drawing.Rectangle kast = new Rectangle();

        public int id = 0;

        public string nimi = "";

        protected bool error = false;

        protected bool hover = false;
        protected bool vajutus = false;
        protected bool valitud = false;

        protected int klikk = 0;

        public static SolidBrush colorBack = new SolidBrush(Color.FromArgb(211, 211, 211));
        public static SolidBrush colorBackHoverOverlay = new SolidBrush(Color.FromArgb(30, 0, 0, 0));
        public static SolidBrush colorBackVajutusOverlay = new SolidBrush(Color.Black);

        public static SolidBrush colorBackError = new SolidBrush(Color.Pink); //Color.Pink //Color.FromArgb(150, 255, 192, 203)
        public static SolidBrush colorBackRun = new SolidBrush(Color.FromArgb(255, 26, 255, 13)); //Color.LightGreen //Color.FromArgb(150, 144, 238, 144)
        public static SolidBrush colorBackManual = new SolidBrush(Color.Yellow); //Color.Yellow //Color.FromArgb(150, 255, 255, 0)

        public static Pen colorBorder = new Pen(Color.FromArgb(153, 153, 153), 1);
        public static Pen colorBorderHover = new Pen(Color.FromArgb(111, 111, 111), 1);
        public static SolidBrush colorBorderError = new SolidBrush(Color.Red);

        public static SolidBrush colorSelection = new SolidBrush(Color.FromArgb(255, 115, 118, 112)); // Color.Black
        public static Pen colorSelectionBorder = new Pen(Color.Black, 1);

        public static SolidBrush colorLabel = new SolidBrush(Color.Black);
        public static SolidBrush colorLabelVajutus = new SolidBrush(Color.White);
        public static SolidBrush colorLabelUnit = new SolidBrush(Color.Black);
        public static SolidBrush colorLabelUnitVajutus = new SolidBrush(Color.White);

        public static SolidBrush colorSymbol = new SolidBrush(Color.FromArgb(111, 111, 111));
        public static SolidBrush colorSymbolRun = new SolidBrush(Color.FromArgb(9, 103, 5));

        public static SolidBrush colorDisabledOverlay = new SolidBrush(Color.FromArgb(120, 211, 211, 211));

        public static Image imageBlurBackground = Image.FromFile("Taust blur tume.png");
        public static Image imageBlurBackgroundHele = Image.FromFile("Taust blur hele.png");

        //public static float scale = 1.0f;

        abstract public void Joonista(Graphics g);
        abstract public void Uuenda();
        abstract public void Klikk();

        public virtual bool MouseDown(Point location)
        {
            vajutus = kast.Contains(location);
            if (!vajutus) valitud = false;
            return vajutus;
        }

        public virtual void MouseHover(Point location)
        {
            hover = kast.Contains(location);
        }

        public virtual void MouseUp(Point location)
        {
            vajutus = false;
            valitud = kast.Contains(location);
            if (valitud) this.Klikk();
        }

        public virtual void Liiguta(Point offset)
        {
            kast.Location = new Point(kast.Location.X + offset.X, kast.Location.Y + offset.Y);
        }

        public virtual void Lohista(Point offset, Point location)
        {

        }

        public static string TeeBitiAadress(int sõna, int bitt, int offset)
        {
            int uus = bitt + offset;
            int sõnu = uus / 16;
            int bitte = uus - sõnu * 16;
            return (sõna + sõnu).ToString() + "." + bitte.ToString();
        }

        protected void AnimKlikkStart()
        {
            //klikk = 15;
        }

        protected void AnimKlikkRender(Graphics g)
        {
            if (klikk > 0)
            {
                //g.FillRectangle(new SolidBrush(Color.FromArgb(klikk * 16, Color.Black)), kast);
                //klikk--;
            }
        }

        protected void setError()
        {
            if (!error)
            {
                plc.errorCount++;
                if (plc.errorCount >= 5) error = true;
            }
        }

        protected void resetError()
        {
            error = false;
            plc.errorCount = 0;
        }

        public void SetError(bool error)
        {
            this.error = error;
        }

        public override string ToString()
        {
            return nimi;
        }

        public void drawStandardEllipse(bool sees, bool man, bool veateade, Graphics g)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddEllipse(kast);
            drawShadow(g, path);

            if (valitud)
            {
                g.FillEllipse(colorSelection, kast.Location.X - 5, kast.Location.Y - 5, kast.Size.Width + 10, kast.Size.Height + 10);
                GraphicsPath path2 = new GraphicsPath();
                Rectangle kast2 = new Rectangle(kast.Location.X - 4, kast.Location.Y - 4, kast.Size.Width + 8, kast.Size.Height + 8);
                path2.AddEllipse(kast2);
                drawShadow(g, path2);
                g.SetClip(path2);
                g.DrawImage(imageBlurBackground, kast2, kast2, GraphicsUnit.Pixel);
                g.ResetClip();
            }

            if (veateade) g.FillEllipse(colorBorderError, kast.Location.X - 3, kast.Location.Y - 3, kast.Size.Width + 6, kast.Size.Height + 6);

            g.SetClip(path);
            g.DrawImage(imageBlurBackgroundHele, kast, kast, GraphicsUnit.Pixel);
            g.ResetClip();

            if (man)
            {
                g.FillEllipse(colorBackManual, kast);
                g.FillEllipse(error ? colorBackError : (sees ? colorBackRun : colorBack), kast.Location.X + 3, kast.Location.Y + 3, kast.Size.Width - 6, kast.Size.Height - 6);
            }
            else
            {
                if (sees || error) g.FillEllipse(error ? colorBackError : colorBackRun, kast);
            }

            if (hover || valitud) g.FillEllipse(colorBackHoverOverlay, kast);

            g.DrawEllipse(hover || valitud ? colorBorderHover : colorBorder, kast);

            if (vajutus && !valitud) g.FillEllipse(colorBackVajutusOverlay, kast);
        }

        public void drawStandardRectangle(bool sees, bool man, bool veateade, Graphics g)
        {
            drawShadow(g, getRectPath(kast));

            if (valitud)
            {
                //g.FillRectangle(colorSelection, kast.Location.X - 5, kast.Location.Y - 5, kast.Size.Width + 10, kast.Size.Height + 10);
                //g.DrawRectangle(colorSelectionBorder, kast.Location.X - 5, kast.Location.Y - 5, kast.Size.Width + 10, kast.Size.Height + 10);
                Rectangle kast2 = new Rectangle(kast.Location.X - 5, kast.Location.Y - 5, kast.Size.Width + 10, kast.Size.Height + 10);
                drawShadow(g, getRectPath(new Rectangle(kast.Location.X - 4, kast.Location.Y - 4, kast.Size.Width + 8, kast.Size.Height + 8)));
                g.DrawImage(imageBlurBackground, kast2, kast2, GraphicsUnit.Pixel);
            }

            if (veateade) g.FillRectangle(colorBorderError, kast.Location.X - 3, kast.Location.Y - 3, kast.Size.Width + 6, kast.Size.Height + 6);

            g.DrawImage(imageBlurBackgroundHele, kast, kast, GraphicsUnit.Pixel);
            
            if (man)
            {
                g.FillRectangle(colorBackManual, kast);
                g.FillRectangle(error ? colorBackError : (sees ? colorBackRun : colorBack), kast.Location.X + 3, kast.Location.Y + 3, kast.Size.Width - 6, kast.Size.Height - 6);
            }
            else
            {
                if (sees || error) g.FillRectangle(error ? colorBackError : colorBackRun, kast);
            }

            if (hover || valitud) g.FillRectangle(colorBackHoverOverlay, kast);

            g.DrawRectangle(hover || valitud ? colorBorderHover : colorBorder, kast);

            if (vajutus && !valitud) g.FillRectangle(colorBackVajutusOverlay, kast);
        }

        public void drawRedRectangle(bool sees, bool man, bool veateade, Graphics g)
        {
            drawShadow(g, getRectPath(kast));

            if (valitud)
            {
                Rectangle kast2 = new Rectangle(kast.Location.X - 5, kast.Location.Y - 5, kast.Size.Width + 10, kast.Size.Height + 10);
                drawShadow(g, getRectPath(new Rectangle(kast.Location.X - 4, kast.Location.Y - 4, kast.Size.Width + 8, kast.Size.Height + 8)));
                g.DrawImage(imageBlurBackground, kast2, kast2, GraphicsUnit.Pixel);
            }

            if (veateade) g.FillRectangle(colorBorderError, kast.Location.X - 3, kast.Location.Y - 3, kast.Size.Width + 6, kast.Size.Height + 6);

            g.DrawImage(imageBlurBackgroundHele, kast, kast, GraphicsUnit.Pixel);

            if (man)
            {
                g.FillRectangle(colorBackManual, kast);
                g.FillRectangle(error ? colorBackError : (sees ? colorBorderError : colorBack), kast.Location.X + 3, kast.Location.Y + 3, kast.Size.Width - 6, kast.Size.Height - 6);
            }
            else
            {
                if (sees || error) g.FillRectangle(error ? colorBackError : colorBorderError, kast);
            }

            if (hover || valitud) g.FillRectangle(colorBackHoverOverlay, kast);

            g.DrawRectangle(hover || valitud ? colorBorderHover : colorBorder, kast);

            if (vajutus && !valitud) g.FillRectangle(colorBackVajutusOverlay, kast);
        }

        public void drawYellowRectangle(bool sees, bool man, bool veateade, Graphics g)
        {
            drawShadow(g, getRectPath(kast));

            if (valitud)
            {
                Rectangle kast2 = new Rectangle(kast.Location.X - 5, kast.Location.Y - 5, kast.Size.Width + 10, kast.Size.Height + 10);
                drawShadow(g, getRectPath(new Rectangle(kast.Location.X - 4, kast.Location.Y - 4, kast.Size.Width + 8, kast.Size.Height + 8)));
                g.DrawImage(imageBlurBackground, kast2, kast2, GraphicsUnit.Pixel);
            }

            if (veateade) g.FillRectangle(colorBorderError, kast.Location.X - 3, kast.Location.Y - 3, kast.Size.Width + 6, kast.Size.Height + 6);

            g.DrawImage(imageBlurBackgroundHele, kast, kast, GraphicsUnit.Pixel);

            if (man)
            {
                g.FillRectangle(colorBackManual, kast);
                g.FillRectangle(error ? colorBackError : (sees ? colorBackManual : colorBack), kast.Location.X + 3, kast.Location.Y + 3, kast.Size.Width - 6, kast.Size.Height - 6);
            }
            else
            {
                if (sees || error) g.FillRectangle(error ? colorBackError : colorBackManual, kast);
            }

            if (hover || valitud) g.FillRectangle(colorBackHoverOverlay, kast);

            g.DrawRectangle(hover || valitud ? colorBorderHover : colorBorder, kast);

            if (vajutus && !valitud) g.FillRectangle(colorBackVajutusOverlay, kast);
        }

        public void drawMenuRectangle(bool allowClick, Graphics g)
        {
            //g.FillRectangle(new SolidBrush(Color.Black), kast);
            g.DrawImage(imageBlurBackground, kast, kast, GraphicsUnit.Pixel);
            if (hover && allowClick) g.FillRectangle(new SolidBrush(Color.FromArgb(80, 0, 0, 0)), kast);
            if (vajutus && allowClick) g.FillRectangle(new SolidBrush(Color.LightGray), kast);
            //g.DrawRectangle(new Pen(Color.Black, 1), kast);
        }

        public SolidBrush getColorLabel()
        {
            return (vajutus && !valitud ? colorLabelVajutus : colorLabel);
        }

        public SolidBrush getColorLabelUnit()
        {
            return (vajutus && !valitud ? colorLabelUnitVajutus : colorLabelUnit);
        }

        public static void drawShadow(Graphics G, GraphicsPath GP)
        {
            Color c = Color.FromArgb(200, 100, 100, 100);
            int d = 4;
            Color[] colors = getColorVector(c, Color.FromArgb(0, 100, 100, 100), d).ToArray();
            for (int i = 0; i < d; i++)
            {
                G.TranslateTransform(1f, 0.75f);                // <== shadow vector!
                using (Pen pen = new Pen(colors[i], 1.75f))  // <== pen width (*)
                    G.DrawPath(pen, GP);
            }
            G.ResetTransform();
        }


        private static List<Color> getColorVector(Color fc, Color bc, int depth)
        {
            List<Color> cv = new List<Color>();
            float dAlp = 1f * (bc.A - fc.A) / depth;
            float dRed = 1f * (bc.R - fc.R) / depth;
            float dGreen = 1f * (bc.G - fc.G) / depth;
            float dBlue = 1f * (bc.B - fc.B) / depth;
            for (int d = 1; d <= depth; d++)
                cv.Add(Color.FromArgb((int)(fc.A + dAlp * d), (int)(fc.R + dRed * d),
                  (int)(fc.G + dGreen * d), (int)(fc.B + dBlue * d)));
            return cv;
        }

        public static GraphicsPath getRectPath(Rectangle R)
        {
            byte[] fm = new byte[3];
            for (int b = 0; b < 3; b++) fm[b] = 1;
            List<Point> points = new List<Point>();
            points.Add(new Point(R.Left, R.Bottom));
            points.Add(new Point(R.Right, R.Bottom));
            points.Add(new Point(R.Right, R.Top));
            return new GraphicsPath(points.ToArray(), fm);
        }

        public static Rectangle alignTextRect(Rectangle rect)
        {
            return new Rectangle(rect.X, rect.Y + 2, rect.Width, rect.Height);
        }

    }
}
