using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Food : Item, IUsable, IStackable
    {
        private int count = 0;
        private int points = 10;
        public Food(string Name, string Description) : base(Name, Description)
        {

        }
        public int Count { get { return count; } }
        public override void ShowInfo()
        {
            Console.WriteLine("Название предмета: " + name + " x" + count);
            Console.WriteLine("Описание предсмета:");
            Console.WriteLine(descr);
        }
        public void Use(Character user, Inventory inv)
        {
            user.AddEnergy(points);
            if (count > 1)
            {
                RemoveOne();
            }
            else
            {
                inv.Remove(this);
            }
        }
        public void AddOne()
        {
            count++;
        }
        public void RemoveOne()
        {
            count--;
        }
    }
}
