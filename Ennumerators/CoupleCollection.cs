using lab7.Attributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace lab7.Ennumerators
{
    public class CoupleCollection : IEnumerable<CoupleAttribute>
    {
        private readonly CoupleAttribute[] _items;

        public CoupleCollection(CoupleAttribute[] items)
        {
            _items = items ?? Array.Empty<CoupleAttribute>();
        }

        public IEnumerator<CoupleAttribute> GetEnumerator()
        {
            return new CoupleEnumerator(_items);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
