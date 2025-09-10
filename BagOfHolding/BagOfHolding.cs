using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BagOfHolding
{
    public class BagOfHolding<T> where T : GameItem
    {
        private List<T> _items;
        public List<T> Items
        {
            get { return _items; }
            private set { _items = value; }
        }
        public BagOfHolding()
        {
            _items = new List<T>();
        }
        public void AddItem(T item)
        {
            _items.Add(item);
        }
        public T get (int ItemID) 
        {
            foreach (T item in _items) 
            {
                if (item.ItemID == ItemID) 
                {
                    return item;
                }
            }
            return null;
        }
        public void GetAllItems() 
        {
            foreach (T item in _items) 
            {
                Console.WriteLine(item.ToString());
            }
        }
        public int ItemCount() 
        {
            return _items.Count;
        }
    }
}
