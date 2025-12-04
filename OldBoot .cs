using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class OldBoot : Item, IDiscardable
    {
        public OldBoot(string Name, string Description) : base(Name, Description)
        {

        }
        public override void ShowInfo()
        {
            base.ShowInfo();
        }
        public void Discard(Character user, Inventory inv)
        {
            inv.Remove(this);
            Console.WriteLine("Предмет удалён из инвентаря");
        }
    }
}
