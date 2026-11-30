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
    }
}
