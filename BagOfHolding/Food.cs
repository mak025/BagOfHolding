using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BagOfHolding
{
    public class Food : GameItem
    {
        private int _energy;
        public int Energy
        {
            get { return _energy; }
            private set { _energy = value; }
        }
        public Food(string name, int energy) : base(name)
        {
            _energy = energy;
        }   
        public override string ToString()
        {
            return $"{base.ToString()}, Energy: {_energy}";
        }
    }
}
