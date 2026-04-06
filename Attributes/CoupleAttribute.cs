using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Attributes
{

    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class CoupleAttribute : Attribute
    {
        public string Pair { get; init; }
        public double Probability { get; init; }
        public string ChildType { get; init; }

        public CoupleAttribute(string pair, double probability, string childType)
        {
            Pair = pair;
            Probability = probability;
            ChildType = childType;
        }
    }
}
