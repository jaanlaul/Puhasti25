using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puhasti
{
    public class Ühik
    {
        public string nimi;
        public float graafikMiinimum = 0.0f;
        public float graafikMaksimum = 100.0f;
        public float[] graafikJooned = {};

        public Ühik(string nimi, float graafikMiinimum, float graafikMaksimum)
        {
            this.nimi = nimi;
            this.graafikMaksimum = graafikMaksimum;
            this.graafikMiinimum = graafikMiinimum;
        }

        public Ühik(string nimi) : this (nimi, 0.0f, 100.0f) { }
    }
}
