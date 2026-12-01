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
            Console.WriteLine("--- Vsichki karavani ---");
            foreach (var c in caravans)
            {
                c.PrintInfo();
                Console.WriteLine();
            }

            //---------dopulnitelnata zadacha-----------------------
            Console.WriteLine("--- Test na dopulnitelnata zadacha (ChangeGuestsRange) ---");
            Console.WriteLine("Predi promqnata:");
            caravan1.PrintInfo();
            Console.WriteLine();
            
            // Izvikvane na instancionniya metod za promqna na diapazona
            bool isChanged = caravan1.ChangeGuestsRange(3, 6);
            Console.WriteLine($"Uspeshna li e promqnata na diapazona? {isChanged}");

            Console.WriteLine("Sled promqnata:");
            caravan1.PrintInfo();
            Console.WriteLine();
            //------------------------------------------------------

            Caravan? found = null;

            // 2 - proverkata za vuvedenoto id
            while (true)
            {
                Console.WriteLine("Vuvedi Id na karavana (ili vuvedi 0 za izhod):");
                string idInput = Console.ReadLine();

                if (!int.TryParse(idInput, out int searchId))
                {
                    Console.WriteLine("Nevaliden format. Opitay otnovo.\n");
                    continue; // Vryshta na nachaloto na cykula
                }

                if (searchId == 0)
                {
                    break; // Izhod ot programata, ako potrebitelyat iska
                }

                if (searchId < 0)
                {
                    Console.WriteLine("Id trqbva da e polojitelno chislo. Opitay otnovo.\n");
                    continue;
                }

                found = FindById(caravans, searchId);

                if (found == null)
                {
                    Console.WriteLine("Nyama karavana s takova Id. Opitay otnovo.\n");
                    continue;
                }
                else
                {
                    // Namirame q - izlizame ot cykula za tursene
                    break;
                }
            }

            // Ako sme namerili karavana (a ne sme izlezli s 0)
            if (found != null)
            {
                Console.WriteLine("\nNamerena karavana:");
                found.PrintInfo();
                Console.WriteLine();

                // Cykul za povtorenie na gostite, ako sa vavedeni greshno
                while (true)
                {
                    Console.WriteLine("Vuvedi broi gosti:");
                    string guestsInput = Console.ReadLine();

                    if (!int.TryParse(guestsInput, out int guests))
                    {
                        Console.WriteLine("Nevaliden format. Opitay otnovo.\n");
                        continue;
                    }

                    if (guests <= 0)
                    {
                        Console.WriteLine("Broqt gosti trqbva da e polojitelno chislo. Opitay otnovo.\n");
                        continue;
                    }

                    // Proverka dali karavanata e podhodjashta
                    bool canAccommodate = found.CanAccommodate(guests);

                    if (canAccommodate)
                    {
                        Console.WriteLine("Karavanata e podhodjashta za tozi broi gosti.");

                        bool isReserved = found.Reserve();
                        if (isReserved)
                        {
                            Console.WriteLine("Rezervaciyata e uspeshna!");
                        }
                        else
                        {
                            Console.WriteLine("Karavanata veche e rezervirana.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Karavanata NE e podhodjashta za tozi broi gosti.");
                    }

                    break; // Izliza ot cykula sled uspeshna proverka na gostite
                }
            }

            // 5 stupka
            // izvajda samo praznite karavani
            Console.WriteLine("\n--- Svobodni kaравани ---");
            List<Caravan> availableCaravans = GetAvailableCaravans(caravans);

            if (availableCaravans.Count == 0)
            {
                Console.WriteLine("Nqma svobodni kaравани.");
            }
            else
            {
                foreach (var c in availableCaravans)
                {
                    c.PrintInfo();
                    Console.WriteLine();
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