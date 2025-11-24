using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    class PLC_Dummy : PLC
    {

        private Random rnd = new Random();

        public override int LoeInt(string Aadress)
        {
            return 12;
            return rnd.Next(10000);
        }

        public override bool LoeBit(string Aadress)
        {
            return false; // (rnd.Next(100) >= 50);
        }

        public override float LoeFloat(string Aadress)
        {
            return 15.6f;
            return rnd.Next(10000) / 100;
        }

        public override int LoeDInt(string Aadress)
        {
            return rnd.Next(1000000);
        }

        public override string LoeString(string Aadress, int Pikkus)
        {
            return "Text...";
        }

        public override bool KirjutaInt(string Aadress, string Väärtus)
        {
            Console.WriteLine("KirjutaInt: " + Aadress + ", " + Väärtus.ToString());
            return true;
        }

        public override bool KirjutaBit(string Aadress, bool Väärtus)
        {
            Console.WriteLine("KirjutaBit: " + Aadress + ", " + Väärtus.ToString());
            return true;
        }

        public override bool KirjutaFloat(string Aadress, string Väärtus)
        {
            Console.WriteLine("KirjutaFloat: " + Aadress + ", " + Väärtus);
            return true;
        }

        public override bool KirjutaDInt(string Aadress, string Väärtus)
        {
            Console.WriteLine("KirjutaDInt: " + Aadress + ", " + Väärtus.ToString());
            return true;
        }

        public override bool KirjutaString(string Aadress, int Pikkus, string Väärtus)
        {
            return true;
        }



    }
}
