using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public class Alarm
    {
        private int id;
        private string tekst;
        private string aadress;
        private bool alarm = false;

        public Alarm(int id, string tekst, string aadress)
        {
            this.id = id;
            this.tekst = tekst;
            this.aadress = aadress;
        }

        public void setAlarm()
        {
            alarm = true;
        }

        public void uuenda()
        {
            try
            {
                bool alarmUus = PLC.getInstance().LoeBit(aadress);
                if (alarmUus && !alarm || !alarmUus && alarm)
                {
                    // loe heaks juhuks teist korda uuesti
                    alarmUus = PLC.getInstance().LoeBit(aadress);
                }
                if (alarmUus && !alarm)
                {
                    salvesta(true);
                    Alarmid.getInstance().lugemataAlarme++;
                }
                else if (!alarmUus && alarm)
                {
                    salvesta(false);
                }
                alarm = alarmUus;
            }
            catch (Exception) { }
        }

        private void salvesta(bool tekkis)
        {
            try
            {
                File.AppendAllText("Alarm/" + DateTime.Now.ToString("yyyyMMdd") + ".txt", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + ";" + id + ";" + tekst + ";" + (tekkis ? "TEKKIS" : "KADUS") + Environment.NewLine, Encoding.UTF8);
                Alarmid.getInstance().vajaUuendadaFormi(DateTime.Now.AddMilliseconds(200));
            }
            catch (Exception) { }
        }

        public string getStringKuiOnAlarm()
        {
            if (alarm) return tekst + Environment.NewLine;
            else return "";
        }

    }
}
