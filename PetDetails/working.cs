using System;
using System.Collections.Generic;
using System.Text;

namespace PetDetails
{
    internal class working(List<PetCharecter> _petList)
    {
        private List<PetCharecter> petList = _petList;
        //public int input { get; set; }


    
     public void petAdd(string species, int perAge, string condition, string personality, string nickName) {
            do
            {
                Console.WriteLine("Please enter a valid species (Cat or Dog):");
                species = Console.ReadLine();
            }
            while (!(species == "Cat" || species == "Dog"));


            Console.WriteLine("Enter pets age");
            perAge = int.Parse(Console.ReadLine());


            do{ Console.WriteLine("Please enter a valid condition (Healty or Sick):");
                condition = Console.ReadLine(); }
            while (!(condition == "Healty" || condition == "Sick")) ;




            do
            {
                Console.WriteLine("Please enter a valid personality (Friendly or Aggressive):");
                personality = Console.ReadLine();
            }
            while (!(personality == "Friendly" || personality == "Aggressive" || personality == "Shy" || personality == "Playfull"));

            Console.WriteLine("Enter pets Nickname:");
            nickName = Console.ReadLine();
            _petList.Add (new PetCharecter(species, perAge, condition, personality, nickName));
        }

           
     public void petDisplay()
        {
            foreach (var pet in petList)
            {
                Console.WriteLine($" id: {pet.id}, Species: {pet.species}, Age: {pet.petAge}, Condition: {pet.condition}," +
                    $" Personality: {pet.personality}, Nick Name: {pet.nickName}");
            }
        }




    }
}
