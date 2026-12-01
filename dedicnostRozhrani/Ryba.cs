using System;
using System.Collections.Generic;
using System.Text;

namespace dedicnostRozhrani
{
    internal class Ryba:Zvire,IOsetreni
    {
        private string typVody;

        public Ryba(string jmeno, int vek, string typVody):base(jmeno,vek)
        {
            this.typVody = typVody;
        }

        public string TypVody { get => typVody; set => typVody = value; }

        public void operuj()
        {
            Console.WriteLine("Ted operujeme rybicku.");
        }

        public void udelejUltrazvuk()
        {
            Console.WriteLine("Ted probiha ultrazvuk rybicky.");
        }
    }
}
