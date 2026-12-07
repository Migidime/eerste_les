namespace opdr15
{
    internal class Program
    {
        public static int Optellen(int getal1, int getal2)
        {
            return getal1 + getal2;
        }
        static void Main(string[] args)
        {

            Console.WriteLine("kies 2 getallen");
            int getal1 = int.Parse(Console.ReadLine());
            int getal2 = int.Parse(Console.ReadLine());


            int optellen = Optellen(getal1, getal2);

            sayhellogetal(optellen);
            Console.ReadLine();
        }






        static void sayhellogetal(int antwoord)
        {
            Console.WriteLine($"het antwoord is {antwoord}.");
        }




    }
}

