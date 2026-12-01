namespace opdr17
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Voer een getal in:");
            string invoer = Console.ReadLine();
            int[] sjaak = [1,2,3];
            byte henk = 0;
            
            try
            {
                int waarde = int.Parse(invoer);
                Console.WriteLine(sjaak[waarde]);
                henk = Byte.Parse(invoer);
                if (waarde < 0)
                {
                    Console.WriteLine("je kan geen negatieve getallen plaatsen. probeer het later nog een keer.");
                    Thread.Sleep(1000);
                    Environment.Exit(0);
                }
                int antwoord = int.Parse(invoer);
                Console.WriteLine("aanschouw je gatal wordt verdubbeld!");
                Thread.Sleep(1000);
                Console.WriteLine("Dubbele waarde: " + (waarde * 2));
            }
            catch (FormatException)
            {
                Console.WriteLine("Dat is geen geldig getal.");
            }
            catch (OverflowException)
            {
                Console.WriteLine("Dat getal is te groot.");
            }
            catch (Exception)
            {
                Console.WriteLine("Er ging iets anders mis.");
            }
            Console.ReadLine();
        }
    }
}
