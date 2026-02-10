namespace gitorai
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Diszno> disznok = FileManager.ReadFile("disznok2.csv");
      


            foreach (Diszno item in disznok)
            {
                Console.WriteLine(item);
            }

            Console.WriteLine("--------------------------------------");

            Diszno legidosebb = disznok[0];
            foreach (Diszno item in disznok)
            {
                if (legidosebb.age < item.age)
                {
                    legidosebb = item;
                }
            }
            Console.WriteLine($"A legidosebb malac neve: {legidosebb.name}");
            Console.WriteLine("--------------------------------------");

            Diszno legnehezebb = disznok[0];
            foreach (Diszno item in disznok)
            {
                if (legnehezebb.weight < item.weight)
                {
                    legnehezebb = item;
                }
            }
            Console.WriteLine($"A legnehezebb malac neve: {legnehezebb.name}");
            Console.WriteLine("--------------------------------------");


            foreach (Diszno item in disznok)
            {
                if (item.gender == "kan")
                {
                    Console.WriteLine(item.ToString());
                }
                
            }
            Console.WriteLine("--------------------------------------");


            //leghooooooooooooooosszaaab
            Diszno leghosz = disznok[0];
            foreach (Diszno item in disznok)
            {
                if (leghosz.name.Length < item.name.Length)
                {
                    leghosz = item;
                }
            }
            Console.WriteLine($"A leghosszab nevu malac neve: {leghosz.name}");
            Console.WriteLine("--------------------------------------");


            //ennyi lany vanmmmm
            int lanyok = 0;
            foreach (Diszno item in disznok)
            {
                if (item.gender != "kan")
                {
                    lanyok++;
                }
            }
            Console.WriteLine($"ennyi lany disznaj van: {lanyok}");
            Console.WriteLine("--------------------------------------");

            //atlaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaaag

            int fiuk = 0;
            foreach (Diszno item in disznok)
            {
                if (item.gender == "kan")
                {
                    fiuk++;
                }
            }

            double fiuossz = 0;
            foreach (Diszno item in disznok)
            {
                if (item.gender == "kan")
                {
                    fiuossz += item.weight;
                }
            }
            Console.WriteLine($"fiu diszok atlag suja: {fiuossz/fiuk} kg");
            Console.WriteLine("--------------------------------------");


            //lanyatlagggg eletkor
            double lanyatlag = 0;
            foreach (Diszno item in disznok)
            {
                if (item.gender != "kan")
                {
                    lanyatlag += item.age;
                }
            }
            Console.WriteLine($"lany diszok atlag eletkora: {lanyatlag / lanyok}");
            Console.WriteLine("--------------------------------------");

            //paroszsamu etetes etetes etetes
            foreach (Diszno item in disznok)
            {
                if (item.name.Length % 2 == 0 )
                {
                    item.Feed();
                }
            }


            //10.

            double evesatlag = 0;
            foreach (Diszno item in disznok)
            {
                if (item.age >= 2)
                {
                    evesatlag++;
                }
            }

            double asd = 0;
            foreach (Diszno item in disznok)
            {
                if (item.age >= 2)
                {
                    asd += item.weight;
                }
            }

            Console.WriteLine($"2ves diszok atlag suja: {asd/evesatlag} kg");
            Console.WriteLine("--------------------------------------");


            //11.
            foreach (Diszno item in disznok)
            {
                if (item.weight > (asd/evesatlag))
                {
                    Console.WriteLine(item);
                }
            }
            Console.WriteLine("--------------------------------------");

            //12
            Console.WriteLine($"{fiuk} kan van");
            Console.WriteLine($"{lanyok} koca van");

            //13

            double lanyasulytlag = 0;
            foreach (Diszno item in disznok)
            {
                if (item.gender != "kan")
                {
                    lanyasulytlag += item.weight;
                }
            }

            if ((fiuossz / fiuk) > (lanyasulytlag / lanyok))
            {
                Console.WriteLine("a fiuk atlag sulya a nagyobb");
            }
            else
            {
                Console.WriteLine("a lanyoke a nagyobb");
            }

            //14-es



        }
    }
    
}
