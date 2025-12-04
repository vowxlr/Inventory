using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    abstract class Item
    {
        protected string name;
        protected string descr;
        public Item(string Name, string Discr)
        {
            this.name = Name;
            this.descr = Discr;
        }
        public string Name { get { return name; } }
        public string Descr { get { return descr; } }
        public virtual void ShowInfo()
        {
            Console.WriteLine("Название предмета: " + name);
            Console.WriteLine("Описание предсмета:");
            Console.WriteLine(descr);
        }
    }
}
