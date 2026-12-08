using System.Collections.Generic;
using System.Linq;
namespace opdr20
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<double> invoerGeschiedenis = new List<double>();

            Console.WriteLine("voer alleen getallen in en als je wilt stoppen schrijf 'stop'.");
            while (true)
            { 
                string? invoer = Console.ReadLine();
                if (invoer == "stop")
                {
                    Console.WriteLine("het doet het voor nu");
                    break;
                }
                else
                {
                    double cijfer;
                    if (double.TryParse(invoer, out cijfer))
                    {
                        invoerGeschiedenis.Add(cijfer);
                    }
                    else
                    {
                        Console.WriteLine("probeer een andere getal");
                    }
                }
            }


            foreach (double getal in invoerGeschiedenis)
            {
                Console.WriteLine(getal);
            }
            foreach (double getal in invoerGeschiedenis)
            {
                Console.WriteLine("dit is het gemmidelde getal die jij allemaal hebt ingevoerd");
                Thread.Sleep(1500);
                Console.WriteLine(invoerGeschiedenis.Average());
            }


        }
    }
}
