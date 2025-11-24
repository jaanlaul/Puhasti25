using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Puhasti
{
    class AlarmiRidaSMS
    {
        private FlowLayoutPanel panel;
        private ControlAlarmiRida control;
        private string nimi;
        private int number;

        private CheckBox[] checkboxid = new CheckBox[5];
        private bool[] lubatud = new bool[5];
        private string[] aadress = new string[5];
        private int viivitus;
        private string aadressViivitus;

        public AlarmiRidaSMS(string nimi, int number, FlowLayoutPanel panel)
        {
            this.nimi = nimi;
            this.number = number;
            this.panel = panel;

            control = new ControlAlarmiRida();
            control.label1.Text = nimi;
            checkboxid[0] = control.checkBox1;
            checkboxid[1] = control.checkBox2;
            checkboxid[2] = control.checkBox3;
            checkboxid[3] = control.checkBox4;
            checkboxid[4] = control.checkBox5;

            for (int i = 0; i < 5; i++ )
            {
                aadress[i] = "H" + Element.TeeBitiAadress(24 + (2 * i), 0, number);
                try
                {
                    lubatud[i] = PLC.getInstance().LoeBit(aadress[i]);
                }
                catch (Exception)
                {
                    try // proovi teist korda veel
                    {
                        lubatud[i] = PLC.getInstance().LoeBit(aadress[i]);
                    }
                    catch (Exception)
                    {
                        lubatud[i] = false;
                        checkboxid[i].BackColor = Color.Pink;
                    }
                }
                checkboxid[i].Checked = lubatud[i];
            }

            aadressViivitus = "D" + (3264 + number * 2);
            try
            {
                viivitus = PLC.getInstance().LoeDInt(aadressViivitus);
            }
            catch (Exception)
            {
                try // proovi teist korda veel
                {
                    viivitus = PLC.getInstance().LoeDInt(aadressViivitus);
                }
                catch (Exception)
                {
                    viivitus = 0;
                    control.textBox1.BackColor = Color.Pink;
                }
            }
            control.textBox1.Text = viivitus.ToString();

            panel.Controls.Add(control);
        }

        public bool salvesta()
        {
            bool tulemus = true;
            
            // salvesta checkboxid
            for (int i = 0; i < 5; i++)
            {
                if (lubatud[i] != checkboxid[i].Checked)
                {
                    try
                    {
                        PLC.getInstance().KirjutaBit(aadress[i], checkboxid[i].Checked);
                        lubatud[i] = checkboxid[i].Checked;
                        checkboxid[i].Checked = lubatud[i];
                        checkboxid[i].BackColor = SystemColors.Control;
                    }
                    catch (Exception)
                    {
                        checkboxid[i].BackColor = Color.Pink;
                        tulemus = false;
                    }
                }
            }

            // salvesta viivitus
            try
            {
                int uusViivitus = int.Parse(control.textBox1.Text);
                if (viivitus != uusViivitus)
                {
                    PLC.getInstance().KirjutaDInt(aadressViivitus, uusViivitus.ToString());
                    viivitus = uusViivitus;
                    control.textBox1.Text = viivitus.ToString();
                    control.BackColor = SystemColors.Control;
                }
            }
            catch (Exception)
            {
                control.textBox1.BackColor = Color.Pink;
                tulemus = false;
            }

            // tulemus
            return tulemus;
        }

    }
}
