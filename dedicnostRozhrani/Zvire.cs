using System;
using System.Collections.Generic;
using System.Text;

namespace dedicnostRozhrani
{
    internal abstract class Zvire:IOsetreni
    {
        private string jmeno;
        private int vek;

        public string Jmeno { get => jmeno; set => jmeno = value; }
        public int Vek { get => vek; set => vek = value; }

        protected virtual void VydejZvuk()
        {
            Console.WriteLine("Erarni zvuk.");
        }

        public void operuj()
        {
            Console.WriteLine("nic se nedeje");
        }

        public void udelejUltrazvuk()
        {
            Console.WriteLine("nic se nedeje");
        }

        public Zvire(string jmeno, int vek)
        {
            this.jmeno = jmeno;
            this.vek = vek;
        }
    }
}
