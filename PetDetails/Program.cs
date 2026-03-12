namespace PetDetails
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<PetCharecter> petList = new List<PetCharecter>();
            petList.Add(new PetCharecter("Dog", 3, "Healthy", "Friendly", "Bob"));
            petList.Add(new PetCharecter("Cat", 2, "Sick", "Shy", "Chase"));
            petList.Add(new PetCharecter("Cat", 1, "Healthy", "Playful", "Casper"));


            working work= new working(petList);
            





        }


    }
}

