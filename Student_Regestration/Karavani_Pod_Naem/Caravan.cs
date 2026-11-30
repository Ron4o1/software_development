using System;
using System.Collections.Generic;
using System.Text;

namespace Karavani_Pod_Naem
{
    //1 stupka
    public class Caravan 
    //klasa za harakteristiki na samite karavani
    {
        public int Id { get; set; }
        public string Model { get; set; }
        public int MinGuests { get; set; }
        public int MaxGuests { get; set; }
        public bool IsAvailable { get; set; }

        public Caravan(int id, string model, int minGuests, int maxGuests, bool isAvailable)
        //konstruktora se izpulnqva avtomatichno pri suzdavaneto na obekt ot tip Caravan
        //i mu se predavat stoinosti za vsichkite harakteristiki
        {
            Id = id;
            Model = model;
            MinGuests = minGuests;
            MaxGuests = maxGuests;
            IsAvailable = isAvailable;
        }

        //2 stupka
        public void PrintInfo()
        //printirva informaciqta za karavanite
        {
            Console.WriteLine("Id: " + Id);
            Console.WriteLine("Model: " + Model);
            Console.WriteLine("MinGuests: " + MinGuests);
            Console.WriteLine("MaxGuests: " + MaxGuests);
            Console.WriteLine("IsAvailable: " + IsAvailable);
        }

        //3 stupka
        public bool CanAccommodate(int guests)
        //metoda proverqva dali broq gosti e po-golqm, raven ili po maluk na min/max
        {     
            if (guests >= MinGuests && guests <= MaxGuests)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //4 stupka
        public bool Reserve()
        //proverka dali karavanata e svobodna
        //i ako e, rezervira se i se promenq stoinostta na IsAvailable na false
        {
            if (IsAvailable == true)
            {
                IsAvailable = false;
                return true;
            }
            else
            {
                return false;
            }
        }

        public void Release()
        //osvobojdava karavanata
        //i promenq stoinostta na IsAvailable na true
        {
            IsAvailable = true;
        }

        //dopulnitelna zadacha 1
        public static bool IsValidGuestsRange(int min, int max)
        {
            if (min > 0 && max >= min)
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        public bool ChangeGuestsRange(int newMin, int newMax)
        {
            if (IsValidGuestsRange(newMin, newMax) == false)
            {
                return false;
            }

            MinGuests = newMin;
            MaxGuests = newMax;

            return true;
        }
    }
}
