using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Inventory
    {
        private List<Item> items;
        private int capacity;
        public Inventory()
        {
            items = new List<Item>();
            capacity = 10;
        }
        public int Capacity { get { return capacity; } }
        public List<Item> Items { get { return items; } }
        public void Add(Item item)
        {
            if(items.Count < capacity)
            {
                if ((item is IStackable iitem) && Items.Contains(item))
                {
                    iitem.AddOne();
                }
                else if((item is IStackable iiitem) && Items.Contains(item) == false)
                {
                    items.Add(item);
                    iiitem.AddOne();
                }
                else
                {
                    items.Add(item);
                }
            }
            else
            {
                Console.WriteLine("Инвентарь полон");
            }
        }
        public void RemoveAt(int idx)
        {
            if (items[idx] != null)
            {
                items.RemoveAt(idx);
                Console.WriteLine("Предмет успешно удалён!");
            }
            else
            {
                Console.WriteLine("Эта ячейка пуста");
            }
        }
        public Item GetItem(int idx)
        {
            if(items[idx] != null)
            {
                return items[idx];
            }
            else
            {
                return null;
            }
        }
        public void ShowInventory()
        {
            Console.WriteLine(" ");
            Console.WriteLine("-------------------");
            Console.WriteLine("#Ваш инвентарь: ");
            int i = 0;
            foreach (Item item in items)
            {
                Console.Write(i + ") ");
                item.ShowInfo();
                i++;
            }
            Console.WriteLine("-------------------");
        }
        public void Remove(Item item)
        {
            items.Remove(item);
        }
        public int IsIdx()
        {
            while(true)
            {
                string num = Console.ReadLine().Trim();
                if (int.TryParse(num, out int idx) && ((Math.Abs(int.Parse(num))) <= capacity))
                {
                    return Math.Abs(idx);
                }
            }
        }
    }
}
