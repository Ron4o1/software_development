using System.Collections.Generic;
namespace Karavani_Pod_Naem
{
    internal class Program
    {
        // 1 stupka 3-te obekta
        static void Main(string[] args)
        {
            Caravan caravan1 = new Caravan(1, "Family", 2, 5, true);
            Caravan caravan2 = new Caravan(2, "Mini", 1, 2, true);
            Caravan caravan3 = new Caravan(3, "Adventure", 2, 6, true);

            // 2 stupka
            List<Caravan> caravans = new List<Caravan>();
            //suzdava spisuk s karavanite

            caravans.Add(caravan1);
            caravans.Add(caravan2);
            caravans.Add(caravan3);

            // 3 stupka
            Console.WriteLine("Всички каравани:");
            //pokazva informaciqta za vsichkite karavani

            foreach (Caravan caravan in caravans)
            {
                caravan.PrintInfo();
                Console.WriteLine();
            }

            // 4 stupka`razboti s vuvejdaneto na ID-tata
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
                // 5 stupka
                Caravan? found = FindById(caravans, id);
                //tursi karavanite po ID

                if (found == null)
                {
                    Console.WriteLine("Няма каравана с такова Id");
                }
                else
                {
                    found.PrintInfo();

                    // 6 stupka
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
                        // 7 stupka
                        bool suitable = found.CanAccommodate(guests);
                        //proverqva dori karavanata e svobodna

                        if (suitable)
                        {
                            Console.WriteLine("Караваната е подходяща!");

                            //8 stupka
                            bool reserved = found.Reserve();
                            //rezervira 

                            if (reserved)
                            {
                                Console.WriteLine("Караваната е резервирана успешно!");
                            }
                            else
                            {
                                Console.WriteLine("Караваната вече е резервирана!");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Караваната не е подходяща!");
                        }
                    }
                }
            }

            Console.WriteLine();
            Console.WriteLine("Свободни каравани:");

            List<Caravan> availableCaravans =
                GetAvailableCaravans(caravans);

            if (availableCaravans.Count == 0)
            {
                Console.WriteLine("Няма свободни каравани.");
            }
            else
            {
                foreach (Caravan caravan in availableCaravans)
                {
                    caravan.PrintInfo();
                    Console.WriteLine();
                }
            }

            //dopulnitelna zadach
            Console.WriteLine();
            Console.WriteLine("Проверка на диапазона за гости:");

            // Извикваме статичния метод чрез класа
            bool validRange = Caravan.IsValidGuestsRange(3, 6);

            Console.WriteLine("Валиден диапазон: " + validRange);

            // Извикваме инстанционния метод чрез конкретен обект
            bool changedRange = caravan1.ChangeGuestsRange(3, 6);

            if (changedRange)
            {
                Console.WriteLine("Диапазонът е променен успешно!");
            }
            else
            {
                Console.WriteLine("Невалиден диапазон!");
            }

            Console.WriteLine("Нова информация за каравана 1:");
            caravan1.PrintInfo();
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
