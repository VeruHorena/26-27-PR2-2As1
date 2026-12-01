namespace dedicnostRozhrani
{
    internal class Program
    {
        static void Main(string[] args)
        {
           List <Zvire> seznamPacientu = new List<Zvire> ();
            Kocka k1 = new Kocka("Mica", 5, 9);
            Ryba r1 = new Ryba("Zlatuska", 1, "sladka");
            Kocka k2 = new Kocka("Cica", 3, 7);
            Ryba r2 = new Ryba("Aloiz", 3, "slana");
            seznamPacientu.Add(k1);
            seznamPacientu.Add (r1);
            seznamPacientu.Add(k2);
            seznamPacientu.Add(r2);
            foreach(Zvire z in seznamPacientu)
            {
                if(z.GetType() == typeof(Kocka))
                ((Kocka) z).operuj();
                else
                ((Ryba)z).operuj();
            }

        }
    }
}
