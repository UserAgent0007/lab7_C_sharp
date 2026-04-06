using lab7.Attributes;
using lab7.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab7
{
    [Couple("Student", 0.2, "Girl")]
    [Couple("Botan", 0.5, "Book")]
    public class SmartGirl : Human
    {
        public SmartGirl(string name) : base(name) { }

        public override Gender Gender => Gender.Female;
        public string SmartGirlName()
        {
            return GenerateChildName();
        }
    }
}
