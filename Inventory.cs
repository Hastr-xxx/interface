using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal class Inventory
    {
        public int maxItem = 7;
        public List<Item> listItems;
        
        public Inventory()
        {
            listItems = new List<Item>();
        }

        public List<Item> ListItems
        { get { return listItems; } }

        public void Add(Item item)
        {
            if (listItems == null)
            {
                listItems.Add(item);
            }
            else if (listItems.Count <  maxItem)
            {
                listItems.Add(item);
            }
            else
            {
                Console.WriteLine("Инвентарь полон!");
            }
        }

        public void RemoveAt(int index)
        {
            if (index < 0 || index >= maxItem)
            {
                Console.WriteLine("Вы вышли за рамки списка");
            }
            else
            {
                listItems.RemoveAt(index);
            }
        }

        public Item GetItem(int index)
        {
            if (index < 0 || index >= maxItem || listItems[index] == null)
            {
                Console.WriteLine("Вы вышли за рамки списка");
            }
            return listItems[index];
        }

        public void ShowInventory()
        {
            for (int i = 0; i < listItems.Count; i++)
            {
                if (listItems[i] != null)
                {
                    Console.Write($"[{i}] ");
                    listItems[i].ShowInfo();
                }
            }
        }
    }
}
