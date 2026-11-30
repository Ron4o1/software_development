namespace Karavani_Pod_Naem
{
    internal class Program
    {
        //1 stupka
        static void Main(string[] args)
        {
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true); //purvata karavana
            Console.WriteLine("Първа каравана:");
            Console.WriteLine("Id: " + caravan1.Id);
            Console.WriteLine("Model: " + caravan1.Model);
            Console.WriteLine("MinGuests: " + caravan1.MinGuests);
            Console.WriteLine("MaxGuests: " + caravan1.MaxGuests);
            Console.WriteLine("IsAvailable: " + caravan1.IsAvailable);

            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true); //vtorata karavana
            Console.WriteLine("Втора каравана:");
            Console.WriteLine("Id: " + caravan2.Id);
            Console.WriteLine("Model: " + caravan2.Model);
            Console.WriteLine("MinGuests: " + caravan2.MinGuests);
            Console.WriteLine("MaxGuests: " + caravan2.MaxGuests);
            Console.WriteLine("IsAvailable: " + caravan2.IsAvailable);

            Console.WriteLine();
        }
    }
}
