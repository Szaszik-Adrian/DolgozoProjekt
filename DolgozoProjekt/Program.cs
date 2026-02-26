using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DolgozoProjekt
{
    public class Program
    {
        static void Main(string[] args)
        {
            List<Dolgozo> dolgozok = new List<Dolgozo>();
            string[] sorok = File.ReadAllLines("adatok.txt");
            foreach (string sor in sorok)
            {
                dolgozok.Add(new Dolgozo(sor));
            }
            Console.WriteLine("3. feladat: Dolgozók száma: " + dolgozok.Count);

            int osszeg25Alatt = dolgozok
                .Where(d => d.Eletkor < 25)
                .Sum(d => d.Fizetes);

            Console.WriteLine("4. feladat: 25 év alattiak összfizetése: " + osszeg25Alatt + " Ft");

            Dolgozo maxFizetesu = dolgozok
                .OrderByDescending(d => d.Fizetes)
                .First();

            Console.WriteLine("5. feladat: A legnagyobb fizetésű dolgozó adatai:");
            Console.WriteLine("A dolgozó neve: " + maxFizetesu.TeljesNev());
            Console.WriteLine("Neme: " + maxFizetesu.Nem);
            Console.WriteLine("Életkora: " + maxFizetesu.Eletkor);
            Console.WriteLine("Fizetése: " + maxFizetesu.Fizetes + " Ft");

            Console.Write("6. feladat: Kérem adjon meg egy összeget: ");
            int beker = int.Parse(Console.ReadLine());
            bool van = dolgozok.Any(d => d.Fizetes > beker);

            if (van)
            {
                Console.WriteLine("Van olyan dolgozó, akinek a fizetése " + beker + " Ft felett van");
            }
            else
            {
                Console.WriteLine("Nincs olyan dolgozó, akinek a fizetése " + beker + " Ft felett van");
            }

            Console.ReadKey();
        }
    }
}
