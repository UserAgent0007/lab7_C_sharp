using lab7.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab7
{
    [Couple("Student", 1.0, "PrettyGirl")]
    [Couple("Botan", 0.1, "PrettyGirl")]
    public class PrettyGirl : Human
    {
        public PrettyGirl(string name) : base(name) { }

        public override Gender Gender => Gender.Female;
        public string PrettyGirlName()
        {
            return GenerateChildName();
        }
    }
}
