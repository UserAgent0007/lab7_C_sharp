using lab7.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace lab7
{
    public class Book : IHasName
    {
        public string Name { get; set; }

        public Book(string name)
        {
            Name = name;
        }

        public override string ToString()
        {
            return $"{GetType().Name}({Name})";
        }
    }
}
