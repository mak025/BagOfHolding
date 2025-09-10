using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BagOfHolding
{
    public class Key : GameItem
    {
        private int _size;
        public int Size
        {
            get { return _size; }
            private set { _size = value; }
        }
        public Key(string name, int size) : base(name)
        {
            _size = size;
        }
        public override string ToString()
        {
            return $"{base.ToString()}, Size: {_size}";
        }
    }
}
