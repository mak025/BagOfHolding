namespace BagOfHolding
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Bag of Holding Demo");

            // Instantiates a Bag of Holding for all GameItems
            Console.WriteLine("Creating a Bag of Holding for all GameItems...");
            BagOfHolding<GameItem> allItemsBag = new BagOfHolding<GameItem>();
            allItemsBag.AddItem(new Weapon("Sword", 10));
            allItemsBag.AddItem(new Food("Apple", 5));
            allItemsBag.AddItem(new Key("Dungeon Key", 3));
            Console.WriteLine($"Total items in allItemsBag: {allItemsBag.ItemCount()}");
            allItemsBag.GetAllItems();
            allItemsBag.get(2);
            allItemsBag.get(1);

        }
    }
}
