using System;
using System.Collections.Generic;
using System.Text;

namespace opdr18
{
    public class klant
    { 
        private int id;
        private string naam;
        private int telefoonnummer;
        private static List<klant> klanten;
        private static object list;

        public klant(int id, string naam, int telefoonnummer)
        {

           

            

        }

        public static void Initialiseer()
        // Initialiseer betekent een proges starten of op gang gaan brengen of een beginwaarde geven.
        {
            klanten = new List<klant>();
            new klant (1, "Marijke", 0612345678);
            new klant (2, "jan", 0612345677);
            new klant (3, "Tim", 0612345666);
            new klant (4, "Matt", 0612345555);
            new klant (5, "jeff", 0612345677);
        }
    }
}
