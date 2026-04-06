using lab7.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab7
{
    [Couple("Student", 0.7, "Girl")]
    [Couple("Botan", 0.3, "SmartGirl")]
    public class Girl : Human
    {
        public Girl(string name) : base(name) { }

        public override Gender Gender => Gender.Female;

        public string GirlName()
        {
            return GenerateChildName();
        }

        public string LastName { get; set; }

    }
}
