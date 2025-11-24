using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public abstract class PLC
    {
        private static PLC instance;

        public int errorCount = 0;

        public static PLC getInstance()
        {
            if (instance == null)
            {
                //instance = new PLC_Dummy();
                //instance = new PLC_FINS2();
                instance = new PLC_FINS();
            }
            return instance;
        }

        public static void setInstance(PLC plc)
        {
            instance = plc;
        }

        public abstract int LoeInt(string Aadress);

        public abstract bool LoeBit(string Aadress);

        public abstract float LoeFloat(string Aadress);

        public abstract int LoeDInt(string Aadress);

        public abstract string LoeString(string Aadress, int Pikkus);

        public abstract bool KirjutaInt(string Aadress, string Väärtus);

        public abstract bool KirjutaBit(string Aadress, bool Väärtus);

        public abstract bool KirjutaFloat(string Aadress, string Väärtus);

        public abstract bool KirjutaDInt(string Aadress, string Väärtus);

        public abstract bool KirjutaString(string Aadress, int Pikkus, string Väärtus);

    }
}
