using lab7.Attributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace lab7.Ennumerators
{
    public class CoupleEnumerator : IEnumerator<CoupleAttribute>
    {
        private readonly CoupleAttribute[] _items;
        private int _position = -1;

        public CoupleEnumerator(CoupleAttribute[] items)
        {
            _items = items ?? Array.Empty<CoupleAttribute>();
        }

        public bool MoveNext()
        {
            _position++;
            return _position < _items.Length;
        }

        public void Reset()
        {
            _position = -1;
        }

        public CoupleAttribute Current => _items[_position];

        object IEnumerator.Current => Current;

        public void Dispose() { }
    }
}
