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




                //foreach (klant k in klant.Initialiseer().Where(k => k.telefoonnummer.ToString().StartsWith("612345")))
                //{
                //    Console.WriteLine(k.PrintKlant());
                //}



                //int aantal = klant.Initialiseer().Count();
                //Console.WriteLine(aantal);

                klant eerste = klant.Initialiseer().First();
                Console.WriteLine(eerste.PrintKlant());

            }



        }
    }
}
