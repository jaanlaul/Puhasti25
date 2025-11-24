using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Puhasti
{
    public partial class FormGraafikuValik : Form
    {

        List<ElementAI> kõik;
        List<ElementAI> kuvatavad;
        ElementGraafik graafik;

        public FormGraafikuValik(ElementGraafik graafik, List<ElementAI> kõik, List<ElementAI> kuvatavad, DateTime algus, DateTime lõpp)
        {
            InitializeComponent();

            this.kõik = kõik;
            this.kuvatavad = kuvatavad;
            this.graafik = graafik;

            this.monthCalendar1.SelectionStart = algus;
            this.monthCalendar1.SelectionEnd = lõpp;

            UuendaKõiki();
            UuendaKuvatavaid();

        }

        private void UuendaKõiki()
        {
            listBox1.Items.Clear();

            foreach(ElementAI ai in kõik)
            {
                listBox1.Items.Add(ai);
            }
        }

        private void UuendaKuvatavaid()
        {
            listBox2.Items.Clear();

            foreach (ElementAI ai in kuvatavad)
            {
                listBox2.Items.Add(ai);
            }
        }

        private void set()
        {
            graafik.SetAI(kuvatavad, monthCalendar1.SelectionStart, monthCalendar1.SelectionEnd);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem != null)
            {
                if (!kuvatavad.Contains(listBox1.SelectedItem))
                {
                    kuvatavad.Add((ElementAI)listBox1.SelectedItem);
                    UuendaKuvatavaid();
                    set();
                }
            }
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            set();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (listBox2.SelectedItem != null)
            {
                if (kuvatavad.Contains(listBox2.SelectedItem))
                {
                    kuvatavad.Remove((ElementAI)listBox2.SelectedItem);
                    UuendaKuvatavaid();
                    set();
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            kuvatavad.Clear();
            UuendaKuvatavaid();
            set();
        }

        private void listBox1_DoubleClick(object sender, EventArgs e)
        {
            button1_Click(sender, e);
        }

        private void listBox2_DoubleClick(object sender, EventArgs e)
        {
            button2_Click(sender, e);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            set();
        }

        private void FormGraafikuValik_Load(object sender, EventArgs e)
        {

        }
    }
}
