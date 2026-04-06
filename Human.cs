using lab7.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab7
{
    public abstract class Human : IHasName
    {
        private static readonly Random rnd = new();
        public string Name { get; set; }
        public abstract Gender Gender { get; }

        protected Human(string name)
        {
            Name = name;
        }
        protected string GenerateChildName()
        {
            string[] maleNames = { "Іван", "Петро", "Степан", "Андрій" };
            string[] femaleNames = { "Анна", "Оксана", "Марія", "Юлія" };

            if (Gender == Gender.Male)
                return maleNames[rnd.Next(maleNames.Length)];
            else
                return femaleNames[rnd.Next(femaleNames.Length)];
        }

        public override string ToString()
        {
            return $"{GetType().Name}({Name})";
        }
    }
}
