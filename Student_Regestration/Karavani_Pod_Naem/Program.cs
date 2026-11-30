using System.Collections.Generic;
namespace Karavani_Pod_Naem
{
    internal class Program
    {
        //1 stupka
        static void Main(string[] args)
        {

            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true); //purvata karavana
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true); //vtorata karavana
            Caravan caravan3 = new Caravan(3, "Adventure", 2, 6, true);

            //5 stupka
            List<Caravan> caravans = new List<Caravan>();
            caravans.Add(caravan1);
            caravans.Add(caravan2);
            caravans.Add(caravan3);

            //7 stupka
            List<Caravan> availableCaravans = GetAvailableCaravans(caravans);

            if (availableCaravans.Count == 0)
            {
                Console.WriteLine("Няма свободни каравани.");
            }
            else
            {
                Console.WriteLine("Свободни каравани:");

                foreach (Caravan caravan in availableCaravans)
                {
                    caravan.PrintInfo();
                    Console.WriteLine();
                }
            }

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

            //Console.WriteLine("Първа резервация:");

            //bool reservation1 = caravan1.Reserve();

            //Console.WriteLine("Успешна резервация: " + reservation1);

            //caravan1.PrintInfo();

            //Console.WriteLine();

            //Console.WriteLine("Втора резервация:");

            //bool reservation2 = caravan1.Reserve();

            //Console.WriteLine("Успешна резервация: " + reservation2);

            //caravan1.PrintInfo();

            //Console.WriteLine();

            //Console.WriteLine("Освобождаване на караваната:");

            //caravan1.Release();

            //caravan1.PrintInfo();

            //Console.WriteLine();

            //Console.WriteLine("Втора каравана:");
            //caravan2.PrintInfo();

            //5 stupka
            //Console.WriteLine("Въведи Id на каравана:");
            //int id = 1;

            //6 stupka
            Console.WriteLine("Въведи Id на каравана:");

            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Невалиден формат");
            }
            else if (id <= 0)
            {
                Console.WriteLine("Id трябва да е положително");
            }
            else
            {
                Caravan? found = FindById(caravans, id);

                if (found == null)
                {
                    Console.WriteLine("Няма каравана с такова Id");
                }
                else
                {
                    found.PrintInfo();

                    Console.WriteLine("Въведи брой гости:");

                    if (!int.TryParse(Console.ReadLine(), out int guests))
                    {
                        Console.WriteLine("Невалиден формат");
                    }
                    else if (guests <= 0)
                    {
                        Console.WriteLine("Броят гости трябва да е положителен");
                    }
                    else
                    {
                        bool suitable = found.CanAccommodate(guests);

                        if (suitable)
                        {
                            Console.WriteLine("Караваната е подходяща!");
                        }
                        else
                        {
                            Console.WriteLine("Караваната не е подходяща!");
                        }
                    }
                }
            }
        }

        //5 stupka
        static Caravan? FindById(List<Caravan> caravans, int id)
        //metod, koito tursq karavana po ID v spisuka s karavani
        {
            foreach (Caravan caravan in caravans)
            {
                if (caravan.Id == id)
                {
                    return caravan;
                }
            }

            return null;
        }

        //7 stupka
        static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
        //vrushta soisuka kato e svoboden
        {
            List<Caravan> availableCaravans = new List<Caravan>();

            foreach (Caravan caravan in caravans)
            {
                if (caravan.IsAvailable == true)
                {
                    availableCaravans.Add(caravan);
                }
            }

            return availableCaravans;
        }
    }
}
