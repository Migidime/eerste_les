using System;
using System.Collections.Generic;
using System.Globalization;
namespace opdr18
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //Console.WriteLine($"{klant.Initialiseer}.");
            foreach (klant k in klant.Initialiseer()) {
                Console.WriteLine(k.PrintKlant());
            }

            
        
        }
            

        
    }
}
