using System;
using System.Collections.Generic;
using System.Text;

namespace dedicnostRozhrani
{
    internal class Kocka:Zvire,IOsetreni
    {
        private int pocetZivotu;

        public Kocka(string jmeno, int vek, int pocetZivotu) : base(jmeno, vek)
        {
            this.pocetZivotu = pocetZivotu;
        }

        public int PocetZivotu { get => pocetZivotu; set => pocetZivotu = value; }

        public void operuj()
        {
            Console.WriteLine("Operuju kocku.");
        }

        public void udelejUltrazvuk()
        {
            Console.WriteLine("Probiha ultrazvuk kocky.");
        }
    }
}
