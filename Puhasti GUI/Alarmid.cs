using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public class Alarmid
    {
        private static Alarmid instance;

        public List<Alarm> alarmid = new List<Alarm>();

        public string aktiivsedAlarmid = "";

        private FormAlarmid form;

        public int lugemataAlarme = 0;
        private bool vormiUuendamiseVajadus = false;
        private DateTime vormiUuendamiseAeg;

        public static Alarmid getInstance()
        {
            if (instance == null)
            {
                instance = new Alarmid();
            }
            return instance;
        }

        public Alarmid()
        {
            alarmid.Add(new Alarm(100 + 0, "Mudarohk on lainud ule piiri! Mudapumbad seisavad!", "H22.0"));
            alarmid.Add(new Alarm(100 + 1, "Pumpla ylemine nivoo", "H22.1"));
            alarmid.Add(new Alarm(100 + 2, "Pumpla pump 1 alarm", "H22.2"));
            alarmid.Add(new Alarm(100 + 3, "Pumpla pump 2 alarm", "H22.3"));
            alarmid.Add(new Alarm(100 + 4, "Rennis on vesi", "H22.4"));
            alarmid.Add(new Alarm(100 + 5, "Porandal on vesi", "H22.5"));
            alarmid.Add(new Alarm(100 + 6, "Flotaatori toitepumba alarm", "H22.6"));
            alarmid.Add(new Alarm(100 + 7, "Uhtlustusmahuti ulemine ujuk", "H22.7"));
            alarmid.Add(new Alarm(100 + 8, "Flotaatori haire", "H22.8"));
            alarmid.Add(new Alarm(100 + 9, "PH piirvaartus normist valjas", "H22.9"));
            alarmid.Add(new Alarm(100 + 10, "3. aeratsioonimahuti tasapind liiga korge", "H22.10"));
            alarmid.Add(new Alarm(100 + 11, "Aeratsioonipuhur 1 alarm", "H22.11"));
            alarmid.Add(new Alarm(100 + 12, "Aeratsioonipuhur 2 alarm", "H22.12"));
            alarmid.Add(new Alarm(100 + 13, "Tagastusmudapump 1 alarm", "H22.13"));
            alarmid.Add(new Alarm(100 + 14, "Tagastusmudapump 2 alarm", "H22.14"));
            alarmid.Add(new Alarm(100 + 15, "Tagastusmudapump 3 alarm", "H22.15"));
            alarmid.Add(new Alarm(100 + 16, "Liivapuunise haire", "H23.0"));
            alarmid.Add(new Alarm(100 + 17, "Filtratsioonialarm", "H23.1"));
            alarmid.Add(new Alarm(100 + 18, "Koagulant on otsakorral", "H23.2"));
            alarmid.Add(new Alarm(100 + 19, "Rst kilbi temperatuur korge", "H23.3"));
            alarmid.Add(new Alarm(100 + 20, "Puhasti PLC yhendus Pumpla PLCga katkenud", "H23.4"));
            alarmid.Add(new Alarm(100 + 21, "Puhasti PLC yhendus Veejaama PLCga katkenud", "H23.5"));
            alarmid.Add(new Alarm(100 + 22, "Aeratsioonipuhur 3 (selektor) alarm", "H23.6"));
            alarmid.Add(new Alarm(100 + 23, "Filter 1 rõhupiirang", "H23.7"));
            alarmid.Add(new Alarm(100 + 24, "Filter 2 rõhupiirang", "H23.8"));
            alarmid.Add(new Alarm(100 + 25, "Polümeri ettevalmistuse alarm", "H23.9"));
            alarmid.Add(new Alarm(100 + 26, "ProfiBus mooduli häire", "H23.10"));
            alarmid.Add(new Alarm(100 + 27, "Pöördklapi alarm", "H23.11"));
            alarmid.Add(new Alarm(100 + 28, "Filter 1 alarm", "H23.12"));
            alarmid.Add(new Alarm(100 + 29, "Filter 2 alarm", "H23.13"));
            alarmid.Add(new Alarm(100 + 30, "   (reserveeritud) 12", "H23.14"));
            alarmid.Add(new Alarm(100 + 31, "SMSi saatmise testimise alarm", "H23.15"));

            alarmid.Add(new Alarm(100 + 32, "ProfiBus Masteri ALARM", "H34.6"));
            alarmid.Add(new Alarm(100 + 33, "ProfiBus Slave 1 ALARM", "H34.7"));
            alarmid.Add(new Alarm(100 + 34, "ProfiBus Slave 2 ALARM", "H34.8"));
            alarmid.Add(new Alarm(100 + 35, "ProfiBus Slave 3 ALARM", "H34.9"));
            alarmid.Add(new Alarm(100 + 36, "ProfiBus Slave 4 ALARM", "H34.10"));
            alarmid.Add(new Alarm(100 + 37, "ProfiBus Slave 5 ALARM", "H34.11"));
            alarmid.Add(new Alarm(100 + 38, "ProfiBus Slave 6 ALARM", "H34.12"));
            alarmid.Add(new Alarm(100 + 39, "ProfiBus Slave 7 ALARM", "H34.13"));
            alarmid.Add(new Alarm(100 + 40, "ProfiBus Slave 8 ALARM", "H34.14"));
            alarmid.Add(new Alarm(100 + 41, "ProfiBus Slave 9 ALARM", "H34.15"));
            alarmid.Add(new Alarm(100 + 42, "ProfiBus Slave 10 ALARM", "H35.0"));
            alarmid.Add(new Alarm(100 + 43, "ProfiBus Slave 11 ALARM", "H35.1"));
            alarmid.Add(new Alarm(100 + 44, "ProfiBus Slave 12 ALARM", "H35.2"));
            alarmid.Add(new Alarm(100 + 45, "ProfiBus Slave 13 ALARM", "H35.3"));
            alarmid.Add(new Alarm(100 + 46, "ProfiBus Slave 14 ALARM", "H35.4"));
            alarmid.Add(new Alarm(100 + 47, "ProfiBus Slave 15 ALARM", "H35.5"));
            alarmid.Add(new Alarm(100 + 48, "ProfiBus Slave 16 ALARM", "H35.6"));
            alarmid.Add(new Alarm(100 + 49, "ProfiBus Slave 17 ALARM", "H35.7"));
            
            alarmid.Add(new Alarm(100 + 55, "Ühendus pumpla PLC-ga kadunud", "H21.05"));
            alarmid.Add(new Alarm(100 + 56, "STOPP lüliti on sees", "H18.13"));
            alarmid.Add(new Alarm(100 + 57, "05MIX01 sukelseguri mootoris on niiskus", "H36.04"));
            alarmid.Add(new Alarm(100 + 58, "05MIX02 sukelseguri mootoris on niiskus", "H36.05"));
            alarmid.Add(new Alarm(100 + 58, "Koagulandi avariinivoo", "4024.05"));
            alarmid.Add(new Alarm(100 + 57, "Tase liiga madal ringluspumpade käitamiseks", "4041.07"));
            alarmid.Add(new Alarm(100 + 58, "Filtri 1 tasapind liiga kõrge", "4041.03"));
            alarmid.Add(new Alarm(100 + 59, "Filtri 2 tasapind liiga kõrge", "4041.04"));
            alarmid.Add(new Alarm(100 + 60, "Permeaadimahuti tasapind liiga madal keemilise tagasipesu jätkamiseks", "4041.08"));

            alarmid.Add(new Alarm(100 + 61, "03PUK03 (sag-muund integr) Dosaatorpump vedelale polümerile ALARM", "4012.12"));
            alarmid.Add(new Alarm(100 + 62, "03PUK04 (sag-muund integr) Koagulandi pump ALARM", "4014.02"));
            alarmid.Add(new Alarm(100 + 63, "03PUK05 (sag-muund) Polümeri etteandepump ALARM", "4075.05"));
            alarmid.Add(new Alarm(100 + 64, "03MIX01 (mootor) Polümeri segaja 1 ALARM", "4075.06"));
            alarmid.Add(new Alarm(100 + 65, "03MIX02 (mootor) Polümeri segaja 2 ALARM", "4075.07"));
            alarmid.Add(new Alarm(100 + 66, "03DOS01 (sag-muund) Polümeri dosaatorkruvi ALARM", "4075.08"));
            alarmid.Add(new Alarm(100 + 67, "03VM01   (reserveeritud) Polümeri veeklapp ALARM", "4075.09"));
            alarmid.Add(new Alarm(100 + 68, "03ML05 polümeri LL ALARM", "4043.02"));
            alarmid.Add(new Alarm(100 + 69, "03ML07 plümer HH", "4043.01"));

        }

        public void uuenda()
        {
            string uuedAlarmid = "";
            foreach (Alarm alarm in alarmid)
            {
                alarm.uuenda();
                uuedAlarmid += alarm.getStringKuiOnAlarm();
            } 
            aktiivsedAlarmid = uuedAlarmid;
        }

        public void kuvaVorm()
        {
            form = new FormAlarmid();
            form.Show();
        }

        public void vajaUuendadaFormi(DateTime aeg)
        {
            vormiUuendamiseAeg = aeg;
            vormiUuendamiseVajadus = true;
        }

        public void uuendaVormiKuiVaja()
        {
            if (vormiUuendamiseVajadus)
            {
                if (DateTime.Now >= vormiUuendamiseAeg)
                {
                    try
                    {
                        if (form != null)
                        {
                            form.uuenda();
                        }
                    }
                    catch (Exception exception)
                    {
                        Console.WriteLine(exception.ToString());
                    }
                    vormiUuendamiseVajadus = false;
                }
            }

        }
    }
}
