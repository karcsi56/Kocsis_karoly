using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1.feladat
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[] szamok = new int{10};
            Random rnd = new Random();
            for (int i = 0; i < szamok.Length; i++)
            {
                szamok[i] = rnd.Next(0,101);
            }
            Console.WriteLine($"A szomok tömbei:{string.Join(" ",szamok)}");
            Console.ReadKey();

            int parosSzamok = 0;
            int paratlanSzamok = 0;
            if (parosSzamok % 2 == 0)
            {
                parosSzamok++;
            }
            else if (szamok % 2 == 0)
            {
                paratlanSzamok++;
            }
        }

        
    }
}
