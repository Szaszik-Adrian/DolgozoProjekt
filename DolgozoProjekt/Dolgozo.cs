using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DolgozoProjekt
{
    public class Dolgozo
    {
        public string Vezeteknev;
        public string Keresztnev;
        public string Nem;
        public int Eletkor;
        public int Fizetes;

        public Dolgozo(string sor)
        {
            string[] adatok = sor.Split(' ');

            Vezeteknev = adatok[0];
            Keresztnev = adatok[1];
            Nem = adatok[2];
            Eletkor = int.Parse(adatok[3]);
            Fizetes = int.Parse(adatok[4]);
            // az "Ft" az adatok[5], azt nem használjuk
        }
        public string TeljesNev()
        {
            return Vezeteknev + " " + Keresztnev;
        }
    }
}
