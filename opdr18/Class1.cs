using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using System.Linq;

namespace opdr18
{
    public class klant
    { 
        private int id;
        public string naam { get; }
        public int telefoonnummer { get; }
        private static List<klant> klanten;
        private static object list;

        public klant(int id, string naam, int telefoonnummer)
        {

            this.id = id;
            this.naam = naam;
            this.telefoonnummer = telefoonnummer;

            

        }

        public static List<klant> Initialiseer()
        // Initialiseer betekent een proges starten of op gang gaan brengen of een beginwaarde geven.
        {
            klanten = new List<klant>();
            klanten.Add(new klant (1, "Marijke", 0612345678));
            klanten.Add(new klant (2, "jan", 0612345677));
            klanten.Add( new klant (3, "Tim", 0612345666));
            klanten.Add(  new klant (4, "Matt", 0612345555));
            klanten.Add( new klant (5, "jeff", 0612345677));

            return klanten;

        }

        public string PrintKlant()
        { 
                

            return $"[{id}] {naam} - {telefoonnummer}";

        }
    }
}
