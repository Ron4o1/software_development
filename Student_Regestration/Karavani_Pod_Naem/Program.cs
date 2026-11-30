namespace Karavani_Pod_Naem
{
    internal class Program
    {
        //1 stupka
        static void Main(string[] args)
        {
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true); //purvata karavana
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true); //vtorata karavana
            
            //2 satupka
            Console.WriteLine("Първа каравана:");
            caravan1.PrintInfo();//namirva informaciqta za caravan1
                                 //i avtomatichno q izvejda chrez PrintInfo()

            //Console.WriteLine("Първа каравана:");
            //Console.WriteLine("Id: " + caravan1.Id);
            //Console.WriteLine("Model: " + caravan1.Model);
            //Console.WriteLine("MinGuests: " + caravan1.MinGuests);
            //Console.WriteLine("MaxGuests: " + caravan1.MaxGuests);
            //Console.WriteLine("IsAvailable: " + caravan1.IsAvailable);

            //Console.WriteLine();

            //Console.WriteLine("Втора каравана:");
            //Console.WriteLine("Id: " + caravan2.Id);
            //Console.WriteLine("Model: " + caravan2.Model);
            //Console.WriteLine("MinGuests: " + caravan2.MinGuests);
            //Console.WriteLine("MaxGuests: " + caravan2.MaxGuests);
            //Console.WriteLine("IsAvailable: " + caravan2.IsAvailable);

            Console.WriteLine();

            Console.WriteLine("Втора каравана:");
            caravan2.PrintInfo();

            //3 stupka
            Console.WriteLine("Проверка на броя гости:");

            bool result1 = caravan1.CanAccommodate(2);
            Console.WriteLine("2 гости: " + result1);

            bool result2 = caravan1.CanAccommodate(5);
            Console.WriteLine("5 гости: " + result2);

            bool result3 = caravan1.CanAccommodate(1);
            Console.WriteLine("1 гост: " + result3);

            bool result4 = caravan2.CanAccommodate(3);
            Console.WriteLine("3 гости: " + result4);

            //4 stupka

            Console.WriteLine("Първа резервация:");

            bool reservation1 = caravan1.Reserve();

            Console.WriteLine("Успешна резервация: " + reservation1);

            caravan1.PrintInfo();

            Console.WriteLine();

            Console.WriteLine("Втора резервация:");

            bool reservation2 = caravan1.Reserve();

            Console.WriteLine("Успешна резервация: " + reservation2);

            caravan1.PrintInfo();

            Console.WriteLine();

            Console.WriteLine("Освобождаване на караваната:");

            caravan1.Release();

            caravan1.PrintInfo();

            Console.WriteLine();

            Console.WriteLine("Втора каравана:");
            caravan2.PrintInfo();

        }
    }
}
