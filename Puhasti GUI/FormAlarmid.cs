using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Puhasti
{
    public partial class FormAlarmid : Form
    {
        public FormAlarmid()
        {
            InitializeComponent();
        }

        private bool kuvaUusimaid = true;
        private bool changing = false;

        private void FormAlarmid_Load(object sender, EventArgs e)
        {
            laeAlarmidegaPäevad();
            uuenda();
        }

        private void laeAlarmidegaPäevad()
        {
            try
            {
                string[] fileEntries = Directory.GetFiles("Alarm");
                DateTime aeg;

                foreach (string fileName in fileEntries)
                {
                    try
                    {
                        aeg = DateTime.ParseExact(fileName.Substring(6, 8), "yyyyMMdd", null);
                        monthCalendar1.AddBoldedDate(aeg);
                    }
                    catch (Exception) { }
                }

                monthCalendar1.UpdateBoldedDates();
            }
            catch (Exception)
            {

            }
        }

        public void uuenda()
        {
            if (kuvaUusimaid)
            {
                changing = true;
                monthCalendar1.SelectionStart = DateTime.Now.AddDays(-1);
                changing = true;
                monthCalendar1.SelectionEnd = DateTime.Now;
            }

            DateTime algus = monthCalendar1.SelectionStart;
            DateTime lõpp = monthCalendar1.SelectionEnd;

            buttonLoetud.Enabled = (Alarmid.getInstance().lugemataAlarme > 0);

            string logs = "";

            for (DateTime aeg = algus.Date; aeg < lõpp; aeg = aeg.AddDays(1))
                try
                {
                    logs += System.IO.File.ReadAllText("Alarm/" + aeg.ToString("yyyyMMdd") + ".txt");
                }
                catch (Exception e) { }

            string[] jupid = logs.Split(new string[] { "\n", "\r\n" }, StringSplitOptions.RemoveEmptyEntries);

            dataGridAlarmid.Rows.Clear();

            foreach (String jupp in jupid)
            {
                string[] j = jupp.Split(new string[] { ";" }, StringSplitOptions.RemoveEmptyEntries);

                DateTime jupiaeg = DateTime.Parse(j[0]);
                string id = j[1];
                string tekst = j[2];
                bool tekkis = j[3].Equals("TEKKIS");

                if (jupiaeg >= algus && jupiaeg <= lõpp)
                {
                    if (tekkis)
                    {
                        dataGridAlarmid.Rows.Add(id, tekst, jupiaeg.ToString("dd.MM.yyyy HH:mm:ss"), "");
                    }
                    else
                    {
                        bool leitud = false;
                        for (int i = dataGridAlarmid.Rows.Count - 1; i >= 0; i--)
                        {
                            if (dataGridAlarmid.Rows[i].Cells[0].Value.Equals(id) && dataGridAlarmid.Rows[i].Cells[3].Value.Equals(""))
                            {
                                dataGridAlarmid.Rows[i].Cells[3].Value = jupiaeg.ToString("dd.MM.yyyy HH:mm:ss");
                                leitud = true;
                                break;
                            }
                        }
                        if (!leitud)
                        {
                            dataGridAlarmid.Rows.Add(id, tekst, "", jupiaeg.ToString("dd.MM.yyyy HH:mm:ss"));
                        }
                    }
                }
            }

            
        }

        private void monthCalendar1_DateChanged(object sender, DateRangeEventArgs e)
        {
            
            if (!changing)
            {
                kuvaUusimaid = false;
                uuenda();
            }
            changing = false;

        }

        private void buttonSulge_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void buttonLoetud_Click(object sender, EventArgs e)
        {
            buttonLoetud.Enabled = false;
            Alarmid.getInstance().lugemataAlarme = 0;
        }
    }
}
