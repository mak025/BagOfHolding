using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BagOfHolding
{
    public class Weapon : GameItem
    {
        private int _damage;
        public int Damage
        {
            get { return _damage; }
            private set { _damage = value; }
        }
        public Weapon(string name, int damage) : base(name)
        {
            _damage = damage;
        }
        public override string ToString()
        {
            return $"{base.ToString()}, Damage: {_damage}";
        }
    }
}
