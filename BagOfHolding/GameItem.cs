using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BagOfHolding
{
    public abstract class GameItem
    {
        private string _name;
        private static int _nextItemID = 0;
        private int _itemID;
        public string Name
        {
            get { return _name; }
            private set { _name = value; }
        }
        public int ItemID
        {
            get { return _itemID; }
            private set { _itemID = value; }
        }

        public GameItem()
        {
            _name = "Unknown Item";
            _itemID = _nextItemID++;
        }
        public GameItem(string name)
        {
            _name = name;
            _itemID = _nextItemID++;
        }
        public override string ToString()
        {
            return $"{_name} (ID: {ItemID})";
        }
    }
}
