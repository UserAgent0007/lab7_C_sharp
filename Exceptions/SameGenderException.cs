using System;
using System.Collections.Generic;
using System.Text;

namespace lab7.Exceptions
{
    public class SameGenderException : Exception
    {
        public SameGenderException(string message) : base(message) { }
    }
}
