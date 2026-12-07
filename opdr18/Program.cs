using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
namespace opdr18
{
    internal class Program
    {

        static void Main(string[] args)
        {

            //Console.WriteLine($"{klant.Initialiseer}.");
           // foreach (klant k in klant.Initialiseer().OrderBy(k => k.naam)) {
            {
                
                
                // Console.WriteLine(k.PrintKlant());
           // }
            foreach (klant k in klant.Initialiseer())
            {
                    Where + k.telefoonnummer .StartsWith(0612345);

                    Console.WriteLine(k.PrintKlant());
            }


        }

        

    }
}
