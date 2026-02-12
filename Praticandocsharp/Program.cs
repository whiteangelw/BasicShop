using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Praticandocsharp
{
    public class ItemList
    {
        public string ItemName { get; private set; }
        public int ItemPrice { get; private set; }
        public int ItemDamage { get; private set; }

        public ItemList(string itemName, int itemPrice, int itemDamage)
        {
            ItemName = itemName;
            ItemPrice = itemPrice;
            ItemDamage = itemDamage;
        }
    }

    public class ShopItems
    {
        public List<ItemList> items = new List<ItemList>();

        public ShopItems()
        {
            items.Add(new ItemList("sword", 100, 60));
            items.Add(new ItemList("spear", 80, 80));
            items.Add(new ItemList("dagger", 80, 30));
        }

        public void ShowItems()
        {
            Console.WriteLine("=== Shop list ===");

            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                Console.WriteLine($"{i + 1}. {item.ItemName}  R$ {item.ItemPrice}  {item.ItemDamage} damage");
            }

            Console.WriteLine("\n=== Enter a number ===");
            string input = Console.ReadLine();
            HandleNumber(input);
        }

        public void HandleNumber(string input)
        {
            if (int.TryParse(input, out int choice)) 
            {
                if (choice >= 1 && choice <= items.Count)
                {
                    ItemList selectedItem = items[choice - 1];
                    Console.WriteLine($"\nYou bought: {selectedItem.ItemName} for R$ {selectedItem.ItemPrice}!");
                }
                else
                {
                    Console.WriteLine("\nInvalid number. Try one from the list.");
                }
            }
            else
            {
                Console.WriteLine("\nInvalid input. Type only numbers.");
            }
        }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            ShopItems shop = new ShopItems();
            shop.ShowItems();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
