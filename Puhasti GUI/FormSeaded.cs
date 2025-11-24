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
    public partial class FormSeaded : Form
    {
        PLC plc;
        bool isLoading = true;
        public FormSeaded()
        {
            InitializeComponent();
            // plc instance'i tegemine
            plc = new PLC_FINS();
            //plc = PLC.getInstance();
            //plc = new PLC_Dummy();
            //PLC.setInstance(plc);
            
        }

        
        //private void buttonSulge_Click(object sender, EventArgs e)
        //{
        //    this.Close();
        //}

        private void FormSeaded_Load(object sender, EventArgs e)
        {
            this.Show();
            this.Update();

            try
            {

                textBox1.Text = plc.LoeFloat("D6302").ToString("0.00");
                textBox2.Text = plc.LoeFloat("D6304").ToString("0.00");
                textBox3.Text = plc.LoeFloat("D6444").ToString();
                textBox4.Text = plc.LoeFloat("D6446").ToString();
                textBox5.Text = plc.LoeFloat("D6448").ToString();
                textBox6.Text = plc.LoeFloat("D6450").ToString();
                textBox7.Text = plc.LoeFloat("D6452").ToString();
                textBox8.Text = plc.LoeFloat("D6454").ToString();
                textBox9.Text = plc.LoeFloat("D6362").ToString("0.0");
                textBox10.Text = plc.LoeFloat("D6330").ToString("0.0");
                textBox11.Text = plc.LoeFloat("D6336").ToString("0.0");
                textBox12.Text = plc.LoeFloat("D6334").ToString("0.0");
                textBox13.Text = plc.LoeFloat("D6416").ToString("0.0");
                textBox14.Text = plc.LoeFloat("D6418").ToString("0.0");
                textBox15.Text = plc.LoeFloat("D6338").ToString();
                textBox16.Text = plc.LoeFloat("D6340").ToString();
                textBox17.Text = plc.LoeFloat("D6394").ToString();
                textBox18.Text = plc.LoeFloat("D6344").ToString("0.0");
                textBox19.Text = plc.LoeFloat("D6382").ToString();
                textBox20.Text = plc.LoeFloat("D6384").ToString();
                textBox21.Text = plc.LoeFloat("D6378").ToString("0.0");
                textBox22.Text = (plc.LoeDInt("D3400") / 10).ToString("0");
                textBox23.Text = (plc.LoeDInt("D3436") / 10).ToString("0");
                textBox24.Text = (plc.LoeDInt("D3406") / 10).ToString("0");
                textBox25.Text = plc.LoeFloat("D6476").ToString("0");
                textBox26.Text = (plc.LoeDInt("D3412") / 10).ToString("0");
                textBox27.Text = plc.LoeFloat("D6478").ToString("0");
                textBox28.Text = (plc.LoeDInt("D3418") / 10).ToString("0");
                textBox29.Text = plc.LoeFloat("D6316").ToString();

                textBox30.Text = plc.LoeFloat("D6312").ToString("0.0");
                textBox31.Text = plc.LoeFloat("D6314").ToString("0.0");
                textBox32.Text = plc.LoeFloat("D6322").ToString("0.0");
                textBox33.Text = plc.LoeFloat("D6324").ToString("0.0");
                textBox34.Text = plc.LoeFloat("D6490").ToString("0.0");
                textBox35.Text = plc.LoeFloat("D6420").ToString();
                textBox36.Text = plc.LoeFloat("D6422").ToString();
                textBox37.Text = plc.LoeFloat("D6604").ToString("0"); //uus
                textBox38.Text = plc.LoeFloat("D6600").ToString("0"); //uus
                textBox39.Text = plc.LoeFloat("D6386").ToString("0.0");
                textBox40.Text = plc.LoeFloat("D6388").ToString("0.0");
                textBox41.Text = plc.LoeFloat("D6390").ToString("0.0");
                textBox42.Text = plc.LoeFloat("D6332").ToString("0.0");
                textBox43.Text = plc.LoeFloat("D6436").ToString("0.0");
                textBox44.Text = (plc.LoeFloat("D6424") / 60).ToString();
                textBox45.Text = (plc.LoeFloat("D6424") % 60).ToString();
                textBox46.Text = plc.LoeFloat("D6426").ToString("0.0");
                textBox47.Text = plc.LoeFloat("D6428").ToString("0.0");
                textBox48.Text = plc.LoeFloat("D6430").ToString("0.0");
                textBox49.Text = plc.LoeFloat("D6432").ToString("0.0");
                textBox50.Text = plc.LoeFloat("D6440").ToString();
                textBox51.Text = plc.LoeFloat("D6306").ToString("0.0");
                textBox52.Text = plc.LoeFloat("D6326").ToString("0.0");
                textBox53.Text = plc.LoeFloat("D6372").ToString();
                textBox58.Text = plc.LoeFloat("D6458").ToString();
                textBox54.Text = plc.LoeFloat("D6392").ToString("0.0");
                textBox55.Text = plc.LoeFloat("D6308").ToString("0.0");
                textBox56.Text = plc.LoeFloat("D6310").ToString("0.0");
                textBox57.Text = plc.LoeFloat("D6344").ToString("0.0");

                textBox59.Text = plc.LoeInt("D1420").ToString("0");
                textBox60.Text = plc.LoeFloat("D6480").ToString("0");
                textBox61.Text = plc.LoeInt("D1421").ToString("0");
                textBox62.Text = plc.LoeFloat("D6466").ToString("0.00");
                textBox63.Text = plc.LoeFloat("D6464").ToString("0.00");
                textBox64.Text = plc.LoeFloat("D6500").ToString("0");
                textBox65.Text = (plc.LoeDInt("D3424") / 10).ToString("0");
                textBox66.Text = plc.LoeFloat("D6462").ToString("0.00");
                textBox67.Text = plc.LoeFloat("D6460").ToString("0.00");
                textBox68.Text = plc.LoeFloat("D6492").ToString("0.0");
                textBox69.Text = (plc.LoeDInt("D3430") / 10).ToString("0");
                textBox70.Text = plc.LoeFloat("D6482").ToString("0");
                textBox71.Text = plc.LoeFloat("D6468").ToString("0");
                textBox72.Text = plc.LoeFloat("D6470").ToString("0");
                textBox73.Text = plc.LoeFloat("D6474").ToString("0");
                textBox74.Text = plc.LoeFloat("D6472").ToString("0");
                textBox75.Text = (plc.LoeDInt("D3454") / 10).ToString("0");
                textBox76.Text = (plc.LoeDInt("D3448") / 10).ToString("0");
                textBox77.Text = (plc.LoeDInt("D3460") / 10).ToString("0");
                textBox78.Text = (plc.LoeDInt("D3466") / 10).ToString("0");
                textBox79.Text = plc.LoeInt("D1430").ToString("0");
                textBox80.Text = (plc.LoeDInt("D3442") / 10).ToString("0");
                textBox81.Text = plc.LoeFloat("D6486").ToString("0.0");
                textBox82.Text = plc.LoeInt("D1432").ToString("0");
                textBox85.Text = plc.LoeInt("D1433").ToString("0");
                textBox86.Text = plc.LoeFloat("D6488").ToString("0.0");
                textBox87.Text = plc.LoeFloat("D6496").ToString("0");
                textBox88.Text = plc.LoeFloat("D6498").ToString("0");

                textBox89.Text = plc.LoeFloat("D6374").ToString("0.0");
                textBox90.Text = plc.LoeFloat("D6592").ToString("0.0");
                textBox91.Text = plc.LoeFloat("D6598").ToString("0.0");
                textBox92.Text = plc.LoeFloat("D6376").ToString("0.0");
                textBox93.Text = plc.LoeFloat("D6602").ToString("0"); //uus
                textBox94.Text = plc.LoeFloat("D6606").ToString("0"); //uus

                checkBox1.Checked = plc.LoeBit("H36.12");
                checkBox2.Checked = plc.LoeBit("H41.15");
                checkBox3.Checked = plc.LoeBit("H36.13");
                checkBox4.Checked = plc.LoeBit("H42.0");
                //checkBox5.Checked = plc.LoeBit("H36.14");
                checkBox6.Checked = plc.LoeBit("H42.1");
                checkBox7.Checked = plc.LoeBit("H42.2");
                checkBox8.Checked = plc.LoeBit("H42.3");
                checkBox9.Checked = plc.LoeBit("H42.4");
                checkBox10.Checked = plc.LoeBit("H41.14");
                checkBox11.Checked = plc.LoeBit("H42.8");
                checkBox12.Checked = plc.LoeBit("H42.14");
                checkBox13.Checked = plc.LoeBit("H42.13");
                checkBox14.Checked = plc.LoeBit("H42.12");
                checkBox15.Checked = plc.LoeBit("H42.11");
                checkBox16.Checked = plc.LoeBit("H42.10");
                checkBox17.Checked = plc.LoeBit("H42.9");
                //radioButton1.Checked = plc.LoeBit("H36.15");
                //radioButton2.Checked = plc.LoeBit("H37.00");

                //string proov = plc.LoeFloat("D6448").ToString();
                //label39.Text = "X-JOG " + proov + "Speed (mm/s)";

                System.Threading.Thread.Sleep(200);

            }
            catch (Exception) { }

            isLoading = false;

        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            textBox1.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6302", textBox1.Text);
                textBox1.BackColor = Color.White;
            }
        }

        private void textBox2_KeyDown(object sender, KeyEventArgs e)
        {
            textBox2.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6304", textBox2.Text);
                textBox2.BackColor = Color.White;
            }
        }
        private void textBox3_KeyDown(object sender, KeyEventArgs e)
        {
            textBox3.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6444", textBox3.Text);
                textBox3.BackColor = Color.White;
            }
        }
        private void textBox4_KeyDown(object sender, KeyEventArgs e)
        {
            textBox4.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6446", textBox4.Text);
                textBox4.BackColor = Color.White;
            }
        }
        private void textBox5_KeyDown(object sender, KeyEventArgs e)
        {
            textBox5.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6448", textBox5.Text);
                textBox5.BackColor = Color.White;
            }
        }
        private void textBox6_KeyDown(object sender, KeyEventArgs e)
        {
            textBox6.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6450", textBox6.Text);
                textBox6.BackColor = Color.White;
            }
        }
        private void textBox7_KeyDown(object sender, KeyEventArgs e)
        {
            textBox7.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6452", textBox7.Text);
                textBox7.BackColor = Color.White;
            }
        }
        private void textBox8_KeyDown(object sender, KeyEventArgs e)
        {
            textBox8.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6454", textBox8.Text);
                textBox8.BackColor = Color.White;
            }
        }
        private void textBox9_KeyDown(object sender, KeyEventArgs e)
        {
            textBox9.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6362", textBox9.Text);
                textBox9.BackColor = Color.White;
            }
        }
        private void textBox10_KeyDown(object sender, KeyEventArgs e)
        {
            textBox10.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6330", textBox10.Text);
                textBox10.BackColor = Color.White;
            }
        }
        private void textBox11_KeyDown(object sender, KeyEventArgs e)
        {
            textBox11.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6336", textBox11.Text);
                textBox11.BackColor = Color.White;
            }
        }
        private void textBox12_KeyDown(object sender, KeyEventArgs e)
        {
            textBox12.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6334", textBox12.Text);
                textBox12.BackColor = Color.White;
            }
        }
        private void textBox13_KeyDown(object sender, KeyEventArgs e)
        {
            textBox13.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6416", textBox13.Text);
                textBox13.BackColor = Color.White;
            }
        }
        private void textBox14_KeyDown(object sender, KeyEventArgs e)
        {
            textBox14.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6418", textBox14.Text);
                textBox14.BackColor = Color.White;
            }
        }
        private void textBox15_KeyDown(object sender, KeyEventArgs e)
        {
            textBox15.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6338", textBox15.Text);
                textBox15.BackColor = Color.White;
            }
        }
        private void textBox16_KeyDown(object sender, KeyEventArgs e)
        {
            textBox16.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6340", textBox16.Text);
                textBox16.BackColor = Color.White;
            }
        }
        private void textBox17_KeyDown(object sender, KeyEventArgs e)
        {
            textBox17.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6394", textBox17.Text);
                textBox17.BackColor = Color.White;
            }
        }
        private void textBox18_KeyDown(object sender, KeyEventArgs e)
        {
            textBox18.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6344", textBox18.Text);
                textBox18.BackColor = Color.White;
                textBox57.Text = plc.LoeFloat("D6344").ToString("0.0");
            }
        }
        private void textBox19_KeyDown(object sender, KeyEventArgs e)
        {
            textBox19.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6382", textBox19.Text);
                textBox19.BackColor = Color.White;
            }
        }
        private void textBox20_KeyDown(object sender, KeyEventArgs e)
        {
            textBox20.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6384", textBox20.Text);
                textBox20.BackColor = Color.White;
            }
        }
        private void textBox21_KeyDown(object sender, KeyEventArgs e)
        {
            textBox21.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6378", textBox21.Text);
                textBox21.BackColor = Color.White;
            }
        }
        private void textBox22_KeyDown(object sender, KeyEventArgs e)
        {
            textBox22.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3400", (Int32.Parse(textBox22.Text) * 10).ToString());
                textBox22.BackColor = Color.White;
            }
        }
        //private void textBox23_KeyDown(object sender, KeyEventArgs e)
        //{
        //    textBox23.BackColor = Color.Cyan;
        //    if (e.KeyCode == Keys.Enter)
        //    {
        //        plc.KirjutaDInt("D3404", (Int32.Parse(textBox23.Text) * 600).ToString());
        //        textBox23.BackColor = Color.White;
        //    }
        //}
        private void textBox24_KeyDown(object sender, KeyEventArgs e)
        {
            textBox24.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3406", (Int32.Parse(textBox24.Text) * 10).ToString());
                textBox24.BackColor = Color.White;
            }
        }
        private void textBox25_KeyDown(object sender, KeyEventArgs e)
        {
            textBox25.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6476", textBox25.Text);
                textBox25.BackColor = Color.White;
            }
        }
        private void textBox26_KeyDown(object sender, KeyEventArgs e)
        {
            textBox26.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3412", (Int32.Parse(textBox26.Text) * 10).ToString());
                textBox26.BackColor = Color.White;
            }
        }
        private void textBox27_KeyDown(object sender, KeyEventArgs e)
        {
            textBox27.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6478", textBox27.Text);
                textBox27.BackColor = Color.White;
            }
        }
        private void textBox28_KeyDown(object sender, KeyEventArgs e)
        {
            textBox28.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3418", (Int32.Parse(textBox28.Text) * 10).ToString());
                textBox28.BackColor = Color.White;
            }
        }
        private void textBox29_KeyDown(object sender, KeyEventArgs e)
        {
            textBox29.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6316", textBox29.Text);
                textBox29.BackColor = Color.White;
            }
        }
        private void textBox30_KeyDown(object sender, KeyEventArgs e)
        {
            textBox30.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6312", textBox30.Text);
                textBox30.BackColor = Color.White;
            }
        }
        private void textBox31_KeyDown(object sender, KeyEventArgs e)
        {
            textBox31.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6314", textBox31.Text);
                textBox31.BackColor = Color.White;
            }
        }
        private void textBox32_KeyDown(object sender, KeyEventArgs e)
        {
            textBox32.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6322", textBox32.Text);
                textBox32.BackColor = Color.White;
            }
        }
        private void textBox33_KeyDown(object sender, KeyEventArgs e)
        {
            textBox33.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6324", textBox33.Text);
                textBox33.BackColor = Color.White;
            }
        }
        private void textBox34_KeyDown(object sender, KeyEventArgs e)
        {
            textBox34.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6490", textBox34.Text);
                textBox34.BackColor = Color.White;
            }
        }
        private void textBox35_KeyDown(object sender, KeyEventArgs e)
        {
            textBox35.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6420", textBox35.Text);
                textBox35.BackColor = Color.White;
            }
        }
        private void textBox36_KeyDown(object sender, KeyEventArgs e)
        {
            textBox36.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6422", textBox36.Text);
                textBox36.BackColor = Color.White;
            }
        }
        private void textBox37_KeyDown(object sender, KeyEventArgs e) //uus
        {
            textBox37.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6604", textBox37.Text);
                textBox37.BackColor = Color.White;
            }
        }
        private void textBox38_KeyDown(object sender, KeyEventArgs e) //uus
        {
            textBox38.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6600", textBox38.Text);
                textBox38.BackColor = Color.White;
            }
        }
        private void textBox39_KeyDown(object sender, KeyEventArgs e)
        {
            textBox39.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6386", textBox39.Text);
                textBox39.BackColor = Color.White;
            }
        }
        private void textBox40_KeyDown(object sender, KeyEventArgs e)
        {
            textBox40.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6388", textBox40.Text);
                textBox40.BackColor = Color.White;
            }
        }
        private void textBox41_KeyDown(object sender, KeyEventArgs e)
        {
            textBox41.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6390", textBox41.Text);
                textBox41.BackColor = Color.White;
            }
        }
        private void textBox42_KeyDown(object sender, KeyEventArgs e)
        {
            textBox42.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6332", textBox42.Text);
                textBox42.BackColor = Color.White;
            }
        }
        private void textBox43_KeyDown(object sender, KeyEventArgs e)
        {
            textBox43.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6436", textBox43.Text);
                textBox43.BackColor = Color.White;
            }
        }
        private void textBox44_KeyDown(object sender, KeyEventArgs e)
        {
            textBox44.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6424", textBox44.Text);
                textBox44.BackColor = Color.White;
            }
        }
        private void textBox45_KeyDown(object sender, KeyEventArgs e)
        {
            textBox45.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("", textBox45.Text);
                textBox45.BackColor = Color.White;
            }
        }
        private void textBox46_KeyDown(object sender, KeyEventArgs e)
        {
            textBox46.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6426", textBox46.Text);
                textBox46.BackColor = Color.White;
            }
        }
        private void textBox47_KeyDown(object sender, KeyEventArgs e)
        {
            textBox47.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6428", textBox47.Text);
                textBox47.BackColor = Color.White;
            }
        }
        private void textBox48_KeyDown(object sender, KeyEventArgs e)
        {
            textBox48.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6430", textBox48.Text);
                textBox48.BackColor = Color.White;
            }
        }
        private void textBox49_KeyDown(object sender, KeyEventArgs e)
        {
            textBox49.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6432", textBox49.Text);
                textBox49.BackColor = Color.White;
            }
        }
        private void textBox50_KeyDown(object sender, KeyEventArgs e)
        {
            textBox50.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6440", textBox50.Text);
                textBox50.BackColor = Color.White;
            }
        }
        private void textBox51_KeyDown(object sender, KeyEventArgs e)
        {
            textBox51.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6306", textBox51.Text);
                textBox51.BackColor = Color.White;
            }
        }
        private void textBox52_KeyDown(object sender, KeyEventArgs e)
        {
            textBox52.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6326", textBox52.Text);
                textBox52.BackColor = Color.White;
            }
        }
        private void textBox53_KeyDown(object sender, KeyEventArgs e)
        {
            textBox53.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6372", textBox53.Text);
                textBox53.BackColor = Color.White;
            }
        }
        private void textBox54_KeyDown(object sender, KeyEventArgs e)
        {
            textBox54.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6392", textBox54.Text);
                textBox54.BackColor = Color.White;
            }
        }
        private void textBox55_KeyDown(object sender, KeyEventArgs e)
        {
            textBox55.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6308", textBox55.Text);
                textBox55.BackColor = Color.White;
            }
        }
        private void textBox56_KeyDown(object sender, KeyEventArgs e)
        {
            textBox56.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6310", textBox56.Text);
                textBox56.BackColor = Color.White;
            }
        }

        
        private void button1_Click(object sender, EventArgs e)
        {
            plc.KirjutaBit("4029.01", false);
            plc.KirjutaBit("4029.02", false);
            plc.KirjutaBit("4029.03", false);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            plc.KirjutaBit("4029.01", false);
            plc.KirjutaBit("4029.02", false);
            plc.KirjutaBit("4029.03", false);
        }

        private void textBox58_KeyDown(object sender, KeyEventArgs e)
        {
            textBox58.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6458", textBox58.Text);
                textBox58.BackColor = Color.White;
            }
        }

        private void label137_Click(object sender, EventArgs e)
        {

        }

        private void textBox65_KeyDown(object sender, KeyEventArgs e)
        {
            textBox65.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3424", (Int32.Parse(textBox65.Text) * 10).ToString());
                textBox65.BackColor = Color.White;
            }
        }

        private void textBox69_KeyDown(object sender, KeyEventArgs e)
        {
            textBox69.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3430", (Int32.Parse(textBox69.Text) * 10).ToString());
                textBox69.BackColor = Color.White;
            }
        }

        private void textBox70_KeyDown(object sender, KeyEventArgs e)
        {
            textBox70.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6482", textBox70.Text);
                textBox70.BackColor = Color.White;
            }
        }

        private void textBox59_KeyDown(object sender, KeyEventArgs e)
        {
            textBox59.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaInt("D1420", textBox59.Text);
                textBox59.BackColor = Color.White;
            }
        }

        private void textBox61_KeyDown(object sender, KeyEventArgs e)
        {
            textBox61.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaInt("D1421", textBox61.Text);
                textBox61.BackColor = Color.White;
            }
        }

        private void textBox64_KeyDown(object sender, KeyEventArgs e)
        {
            textBox64.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6500", textBox64.Text);
                textBox64.BackColor = Color.White;
            }
        }

        private void textBox60_KeyDown(object sender, KeyEventArgs e)
        {
            textBox60.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6480", textBox60.Text);
                textBox60.BackColor = Color.White;
            }
        }

        private void textBox62_KeyDown(object sender, KeyEventArgs e)
        {
            textBox62.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6466", textBox62.Text);
                textBox62.BackColor = Color.White;
            }
        }

        private void textBox63_KeyDown(object sender, KeyEventArgs e)
        {
            textBox63.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6464", textBox63.Text);
                textBox63.BackColor = Color.White;
            }
        }

        private void textBox66_KeyDown(object sender, KeyEventArgs e)
        {
            textBox66.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6462", textBox66.Text);
                textBox66.BackColor = Color.White;
            }
        }

        private void textBox67_KeyDown(object sender, KeyEventArgs e)
        {
            textBox67.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6460", textBox67.Text);
                textBox67.BackColor = Color.White;
            }
        }

        private void textBox71_KeyDown(object sender, KeyEventArgs e)
        {
            textBox71.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6468", textBox71.Text);
                textBox71.BackColor = Color.White;
            }
        }

        private void textBox72_KeyDown(object sender, KeyEventArgs e)
        {
            textBox72.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6470", textBox72.Text);
                textBox72.BackColor = Color.White;
            }
        }

        private void textBox73_KeyDown(object sender, KeyEventArgs e)
        {
            textBox73.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6474", textBox73.Text);
                textBox73.BackColor = Color.White;
            }
        }

        private void textBox74_KeyDown(object sender, KeyEventArgs e)
        {
            textBox74.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6472", textBox74.Text);
                textBox74.BackColor = Color.White;
            }
        }

        private void textBox23_KeyDown(object sender, KeyEventArgs e)
        {
            textBox23.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3436", (Int32.Parse(textBox23.Text) * 10).ToString());
                textBox23.BackColor = Color.White;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox1.Checked == true)
            {
                plc.KirjutaBit("H36.12", true);
            }
            else
            {
                plc.KirjutaBit("H36.12", false);
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox3.Checked == true)
            {
                plc.KirjutaBit("H36.13", true);
            }
            else
            {
                plc.KirjutaBit("H36.13", false);
            }
        }

        //private void checkBox5_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (isLoading) return;
        //    if (checkBox5.Checked == true)
        //    {
        //        plc.KirjutaBit("H36.14", true);
        //    }
        //    else
        //    {
        //        plc.KirjutaBit("H36.14", false);
        //    }
        //}

        private void label156_Click(object sender, EventArgs e)
        {

        }

        private void label154_Click(object sender, EventArgs e)
        {

        }

        private void textBox80_KeyDown(object sender, KeyEventArgs e)
        {
            textBox80.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3442", (Int32.Parse(textBox80.Text) * 10).ToString());
                textBox80.BackColor = Color.White;
            }
        }

        private void textBox76_KeyDown(object sender, KeyEventArgs e)
        {
            textBox76.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3448", (Int32.Parse(textBox76.Text) * 10).ToString());
                textBox76.BackColor = Color.White;
            }
        }

        private void textBox75_KeyDown(object sender, KeyEventArgs e)
        {
            textBox75.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3454", (Int32.Parse(textBox75.Text) * 10).ToString());
                textBox75.BackColor = Color.White;
            }
        }

        private void textBox77_KeyDown(object sender, KeyEventArgs e)
        {
            textBox77.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3460", (Int32.Parse(textBox77.Text) * 10).ToString());
                textBox77.BackColor = Color.White;
            }
        }

        private void textBox78_KeyDown(object sender, KeyEventArgs e)
        {
            textBox78.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaDInt("D3466", (Int32.Parse(textBox78.Text) * 10).ToString());
                textBox78.BackColor = Color.White;
            }
        }

        private void textBox79_KeyDown(object sender, KeyEventArgs e)
        {
            textBox79.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaInt("D1430", textBox79.Text);
                textBox79.BackColor = Color.White;
            }
        }
        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox2.Checked == true)
            {
                plc.KirjutaBit("H41.15", true);
            }
            else
            {
                plc.KirjutaBit("H41.15", false);
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox4.Checked == true)
            {
                plc.KirjutaBit("H42.0", true);
            }
            else
            {
                plc.KirjutaBit("H42.0", false);
            }
        }

        private void checkBox6_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox6.Checked == true)
            {
                plc.KirjutaBit("H42.1", true);
            }
            else
            {
                plc.KirjutaBit("H42.1", false);
            }
        }

        private void checkBox7_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox7.Checked == true)
            {
                plc.KirjutaBit("H42.2", true);
            }
            else
            {
                plc.KirjutaBit("H42.2", false);
            }
        }

        private void checkBox8_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox8.Checked == true)
            {
                plc.KirjutaBit("H42.3", true);
            }
            else
            {
                plc.KirjutaBit("H42.3", false);
            }
        }

        private void checkBox9_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox9.Checked == true)
            {
                plc.KirjutaBit("H42.4", true);
            }
            else
            {
                plc.KirjutaBit("H42.4", false);
            }
        }

        private void checkBox10_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox10.Checked == true)
            {
                plc.KirjutaBit("H41.14", true);
            }
            else
            {
                plc.KirjutaBit("H41.14", false);
            }
        }

        private void checkBox17_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox17.Checked == true)
            {
                plc.KirjutaBit("H42.9", true);
            }
            else
            {
                plc.KirjutaBit("H42.9", false);
            }
        }

        private void checkBox16_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox16.Checked == true)
            {
                plc.KirjutaBit("H42.10", true);
            }
            else
            {
                plc.KirjutaBit("H42.10", false);
            }
        }

        private void checkBox15_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox15.Checked == true)
            {
                plc.KirjutaBit("H42.11", true);
            }
            else
            {
                plc.KirjutaBit("H42.11", false);
            }
        }

        private void checkBox14_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox14.Checked == true)
            {
                plc.KirjutaBit("H42.12", true);
            }
            else
            {
                plc.KirjutaBit("H42.12", false);
            }
        }

        private void checkBox13_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox13.Checked == true)
            {
                plc.KirjutaBit("H42.13", true);
            }
            else
            {
                plc.KirjutaBit("H42.13", false);
            }
        }

        private void checkBox12_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox12.Checked == true)
            {
                plc.KirjutaBit("H42.14", true);
            }
            else
            {
                plc.KirjutaBit("H42.14", false);
            }
        }

        private void checkBox11_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoading) return;
            if (checkBox11.Checked == true)
            {
                plc.KirjutaBit("H42.8", true);
            }
            else
            {
                plc.KirjutaBit("H42.8", false);
            }
        }

        private void textBox82_KeyDown(object sender, KeyEventArgs e)
        {
            textBox82.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaInt("D1432", textBox82.Text);
                textBox82.BackColor = Color.White;
            }
        }

        private void textBox85_KeyDown(object sender, KeyEventArgs e)
        {
            textBox85.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaInt("D1433", textBox85.Text);
                textBox85.BackColor = Color.White;
            }
        }

        private void textBox81_KeyDown(object sender, KeyEventArgs e)
        {
            textBox81.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6486", textBox81.Text);
                textBox81.BackColor = Color.White;
            }
        }

        private void textBox86_KeyDown(object sender, KeyEventArgs e)
        {
            textBox86.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6488", textBox86.Text);
                textBox86.BackColor = Color.White;
            }
        }

        //private void radioButton1_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (radioButton1.Checked == true)
        //    {
        //        plc.KirjutaBit("H36.15", true);
        //    }
        //    else
        //    {
        //        plc.KirjutaBit("H36.15", false);
        //    }
        //}

        //private void radioButton2_CheckedChanged(object sender, EventArgs e)
        //{
        //    if (radioButton2.Checked == true)
        //    {
        //        plc.KirjutaBit("H37.00", true);
        //    }
        //    else
        //    {
        //        plc.KirjutaBit("H37.00", false);
        //    }
        //}

        private void textBox68_KeyDown(object sender, KeyEventArgs e)
        {
            textBox68.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6492", textBox68.Text);
                textBox68.BackColor = Color.White;
            }
        }

       private void textBox87_KeyDown(object sender, KeyEventArgs e)
        {
            textBox87.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6496", textBox87.Text);
                textBox87.BackColor = Color.White;
            }
        }

        private void textBox88_KeyDown(object sender, KeyEventArgs e)
        {
            textBox88.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6498", textBox88.Text);
                textBox88.BackColor = Color.White;
            }
        }

        private void textBox89_KeyDown(object sender, KeyEventArgs e)
        {
            textBox89.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6374", textBox89.Text);
                textBox89.BackColor = Color.White;
            }
        }

        private void textBox90_KeyDown(object sender, KeyEventArgs e)
        {
            textBox90.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6592", textBox90.Text);
                textBox90.BackColor = Color.White;
            }
        }

        private void textBox91_KeyDown(object sender, KeyEventArgs e)
        {
            textBox91.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6598", textBox91.Text);
                textBox91.BackColor = Color.White;
            }
        }

        private void textBox92_KeyDown(object sender, KeyEventArgs e)
        {
            textBox92.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6376", textBox92.Text);
                textBox92.BackColor = Color.White;
            }
        }

        private void textBox93_KeyDown(object sender, KeyEventArgs e) //uus
        {
            textBox93.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6602", textBox93.Text);
                textBox93.BackColor = Color.White;
            }
        }

        private void textBox94_KeyDown(object sender, KeyEventArgs e) //uus
        {
            textBox94.BackColor = Color.Cyan;
            if (e.KeyCode == Keys.Enter)
            {
                plc.KirjutaFloat("D6606", textBox94.Text);
                textBox94.BackColor = Color.White;
            }
        }

       
    }
}
