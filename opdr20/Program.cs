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
                    //Console.WriteLine("het doet het voor nu");
                    break;
                }
                else
                {
                    double cijfer;
                    if (double.TryParse(invoer, out cijfer))
                    {
                        if (cijfer >= 1 && cijfer <= 10)
                        {
                            invoerGeschiedenis.Add(cijfer);
                        }
                        else
                        {
                            Console.WriteLine("alsjeblieft kies een getal tussen 1 en 10.");
                        }
                        
                    }
                    else
                    {
                        Console.WriteLine("probeer een andere getal");
                    }
                }
            }


            
            foreach (double getal in invoerGeschiedenis)
            {
                Console.WriteLine("dit is het gemmidelde getal dat je had ingevoerd");
                Thread.Sleep(1000);
                Console.WriteLine(invoerGeschiedenis.Average());
                break;
            }

            foreach (double getal in invoerGeschiedenis)
            {
                Thread.Sleep(1000);
                Console.WriteLine("je grootste getal was.");
                Console.WriteLine(invoerGeschiedenis.Max());
                Thread.Sleep(1500);
                Console.WriteLine("je kleintste getal was");
                Console.WriteLine(invoerGeschiedenis.Min());
                break;
            }
            Console.WriteLine("de rij van hoog naar laag");
            Thread.Sleep(1000);
            foreach (double getal in invoerGeschiedenis.OrderByDescending(g=> g))
            {

                Thread.Sleep(200);
                Console.WriteLine(getal);
                
            }

            foreach (double getal in invoerGeschiedenis.Where(cijfer => cijfer > 5.5)) ;
            {
                Console.WriteLine("zo veel getallen zijn een voldoende");
                Console.WriteLine(invoerGeschiedenis.Count(cijfer => cijfer >= 5.5));
                
                

            }
        }
    }
}
