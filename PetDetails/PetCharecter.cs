using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace PetDetails
{
    internal class PetCharecter
    {
        public static int petId = 0;
        public int id { get; set; }
        public string species { get; set; }
        public int petAge { get; set; }
        public string condition { get; set; }
        public string personality{ get; set; }
        public string nickName { get; set; }

        public PetCharecter( string species, int petAge, string condition, string personality, string nickName)
        {
            id=petId++;
            this.species = species;
            this.petAge = petAge;
            this.condition = condition;
            this.personality = personality;
            this.nickName = nickName;
        }

     
      

    }
}
