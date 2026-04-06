using lab7.Attributes;
using lab7.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab7
{
    [Couple("Girl", 0.7, "SmartGirl")]
    [Couple("PrettyGirl", 1.0, "PrettyGirl")]
    [Couple("SmartGirl", 0.8, "Book")]
    public class Botan : Human
    {
        public Botan(string name) : base(name) { }

        public override Gender Gender => Gender.Male;

        public string BotanName()
        {
            return GenerateChildName();
        }
        public string LastName { get; set; }

    }
}
