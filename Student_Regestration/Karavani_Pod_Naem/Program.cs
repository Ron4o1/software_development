using System;
using System.Collections.Generic;
namespace Karavani_Pod_Naem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //1 - suzdavane na obekti ot tip Caravan
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            Caravan caravan3 = new Caravan(3, "Adventure", 3, 6, true);

            List<Caravan> caravans = new List<Caravan> { caravan1, caravan2, caravan3 };

            // 1 - pokazvane na vsichki karavani
            Console.WriteLine("--- Всички каравани ---");
            foreach (var c in caravans)
            {
                c.PrintInfo();
                Console.WriteLine();
            }

            // 2 - proverkata za vuvedenoto id
            Console.WriteLine("\nВъведи Id на каравана:");
            string idInput = Console.ReadLine();

            if (!int.TryParse(idInput, out int searchId))
            {
                Console.WriteLine("Невалиден формат");
            }
            else if (searchId <= 0)
            {
                Console.WriteLine("Id трябва да е положително");
            }
            else
            {
                Caravan? found = FindById(caravans, searchId);

                if (found == null)
                {
                    Console.WriteLine("Няма каравана с такова Id");
                }
                else
                {
                    Console.WriteLine("Намерена каравана:");
                    found.PrintInfo();

                    // 3 - proverka za broq gosti i rezervaciq
                    Console.WriteLine("\nВъведи брой гости:");
                    string guestsInput = Console.ReadLine();

                    if (!int.TryParse(guestsInput, out int guests))
                    {
                        Console.WriteLine("Невалиден формат");
                    }
                    else if (guests <= 0)
                    {
                        Console.WriteLine("Броят гости трябва да е положително число");
                    }
                    else
                    {
                        bool canAccommodate = found.CanAccommodate(guests);
                        //proverqva dori karavanata e validna za broq gosti i ako e, pravi rezervaciq

                        if (canAccommodate)
                        {
                            Console.WriteLine("Караваната е подходяща за този брой гости.");

                            // 4 - rezervaciqta
                            bool isReserved = found.Reserve();
                            if (isReserved)
                            {
                                Console.WriteLine("Резервацията е успешна!");
                            }
                            else
                            {
                                Console.WriteLine("Караваната вече е резервирана.");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Караваната НЕ е подходяща за този брой гости.");
                        }
                    }
                }
            }

            // 5 stupka
            // izvajda samo praznite karavani
            Console.WriteLine("\n--- Свободни каравани ---");
            List<Caravan> availableCaravans = GetAvailableCaravans(caravans);

            if (availableCaravans.Count == 0)
            {
                Console.WriteLine("Няма свободни каравани.");
            }
            else
            {
                foreach (var c in availableCaravans)
                {
                    c.PrintInfo();
                }
            }
        }

        //5 stupka
        static Caravan? FindById(List<Caravan> caravans, int id)
        {
            foreach (var caravan in caravans)
            {
                if (caravan.Id == id)
                {
                    return caravan;
                }
            } 
            return null;
        }

        // 7 stupka
        //filtrirane bez da promqna obekta
        static List<Caravan> GetAvailableCaravans(List<Caravan> caravans)
        {
            List<Caravan> available = new List<Caravan>();
            foreach (var caravan in caravans)
            {
                if (caravan.IsAvailable)
                {
                    available.Add(caravan);
                }
            }
            return available;
        }
    }
}