using lab7.Attributes;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab7
{
    [Couple("Girl", 0.7, "Girl")]
    [Couple("PrettyGirl", 1.0, "PrettyGirl")]
    [Couple("SmartGirl", 0.5, "Girl")]
    public class Student : Human
    {
        public Student(string name) : base(name) { }

        public override Gender Gender => Gender.Male;


        public string StudentName()
        {
            return GenerateChildName();
        }
    }
}
