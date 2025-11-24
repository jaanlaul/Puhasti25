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
    public partial class FormSMS : Form
    {
        PLC plc;
        private List<AlarmiRidaSMS> alarmid = new List<AlarmiRidaSMS>();

        private TextBox[] textboxid = new TextBox[5];
        private string[] telNumbrid = new string[5];
        private string[] aadressTelNumber = new string[5];

        private bool testimiseAlarmSees = false;

        public FormSMS()
        {
            InitializeComponent();
            plc = new PLC_FINS();
        }

        private void FormAlarmid_Load(object sender, EventArgs e)
        {
            timer1.Interval = 100;
            timer1.Enabled = true;
            
        }

        private void prepareAlarms()
        {
            // alarmid
            alarmid.Add(new AlarmiRidaSMS("Mudarohk on lainud ule piiri! Mudapumbad seisavad!", 0, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Pumpla ylemine nivoo", 1, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Pumpla pump 1 alarm", 2, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Pumpla pump 2 alarm", 3, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Rennis on vesi", 4, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Porandal on vesi", 5, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Flotaatori toitepumba alarm", 6, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Uhtlustusmahuti ulemine ujuk", 7, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Flotaatori haire", 8, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("PH piirvaartus normist valjas", 9, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("3. aeratsioonimahuti tasapind liiga korge", 10, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Aeratsioonipuhur 1 alarm", 11, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Aeratsioonipuhur 2 alarm", 12, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Tagastusmudapump 1 alarm", 13, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Tagastusmudapump 2 alarm", 14, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Tagastusmudapump 3 alarm", 15, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Liivapuunise haire", 16, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Filtratsioonialarm", 17, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Koagulant on otsakorral", 18, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Rst kilbi temperatuur korge", 19, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Puhasti PLC yhendus Pumpla PLCga katkenud", 20, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Puhasti PLC yhendus Veejaama PLCga katkenud", 21, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Aeratsioonipuhur 3 (selektor) alarm", 22, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Filter 1 rõhupiirang", 23, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Filter 2 rõhupiirang", 24, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Polümeri ettevalmistuse alarm", 25, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("ProfiBus mooduli häire", 26, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Pöördklapi alarm", 27, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Filter 1 alarm", 28, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Filter 2 alarm", 29, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("   (reserveeritud) 12", 30, panelAlarmid));
            alarmid.Add(new AlarmiRidaSMS("Testimise alarm", 31, panelAlarmid));


            // tel numbri kastid
            textboxid[0] = textBox1;
            textboxid[1] = textBox2;
            textboxid[2] = textBox3;
            textboxid[3] = textBox4;
            textboxid[4] = textBox5;

            // tel numbri kastide sisu
            for (int i = 0; i < 5; i++)
            {
                try
                {
                    aadressTelNumber[i] = "D" + (10610 + i * 25);
                    //telNumbrid[i] = PLC.getInstance().LoeString(aadressTelNumber[i], 25);
                    telNumbrid[i] = plc.LoeString(aadressTelNumber[i], 25);
                    textboxid[i].Text = telNumbrid[i];
                }
                catch (Exception)
                {
                    try // proovi teist korda veel
                    {
                        aadressTelNumber[i] = "D" + (10610 + i * 25);
                        //telNumbrid[i] = PLC.getInstance().LoeString(aadressTelNumber[i], 25);
                        telNumbrid[i] = plc.LoeString(aadressTelNumber[i], 25);
                        textboxid[i].Text = telNumbrid[i];
                    }
                    catch (Exception)
                    {
                        telNumbrid[i] = "";
                        textboxid[i].BackColor = Color.Pink;
                    }
                }
            }

            // testimise nupp
            try
            {
                //testimiseAlarmSees = PLC.getInstance().LoeBit("H23.15");
                testimiseAlarmSees = plc.LoeBit("H23.15");
                if (testimiseAlarmSees) buttonTest.BackColor = Color.LightGreen;
            }
            catch (Exception)
            {
            }
        }

        private void buttonSalvesta_Click(object sender, EventArgs e)
        {
            // SAVE
            bool tulemus = true;

            // alarmide linnukesed ja viivitused
            foreach (AlarmiRidaSMS alarm in alarmid)
            {
                if (!alarm.salvesta()) tulemus = false;
            }

            // telefoninumbrid
            for (int i = 0; i < 5; i++)
            {
                if (!telNumbrid[i].Equals(textboxid[i].Text))
                {
                    try
                    {
                        //PLC.getInstance().KirjutaString(aadressTelNumber[i], 25, textboxid[i].Text.Trim());
                        plc.KirjutaString(aadressTelNumber[i], 25, textboxid[i].Text.Trim());
                        telNumbrid[i] = textboxid[i].Text.Trim();
                        textboxid[i].BackColor = SystemColors.Control;
                    }
                    catch (Exception)
                    {
                        textboxid[i].BackColor = Color.Pink;
                        tulemus = false;
                    }
                }
            }

            // kui kõik ok, siis sulge
            if (tulemus) this.Close();
        }

        private void buttonTühista_Click(object sender, EventArgs e)
        {
            // CANCEL
            this.Close();
        }

        private void buttonTest_Click(object sender, EventArgs e)
        {
            // TEST ALARM
            try
            {
                //PLC.getInstance().KirjutaBit("H23.15", !testimiseAlarmSees);
                plc.KirjutaBit("H23.15", !testimiseAlarmSees);
                testimiseAlarmSees = !testimiseAlarmSees;
                buttonTest.BackColor = testimiseAlarmSees ? Color.LightGreen : SystemColors.Control;
            }
            catch (Exception)
            {
                buttonTest.BackColor = Color.Pink;
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            prepareAlarms();
            timer1.Enabled = false;
            label8.Visible = false;
        }

        private void panelAlarmid_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
