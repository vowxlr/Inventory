using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Gem: Item, ISellable
    {
        private int price;
        public Gem(string Name, string Description, int Price) : base(Name, Description) 
        {
            this.price = Price;
        }
        public int Price { get { return price; } }
        public override void ShowInfo()
        {
            base.ShowInfo();
        }
        public void Sell(Character user, Inventory inv)
        {
            user.AddGold(price);
            inv.Remove(this);
        }
    }
}
