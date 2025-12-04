using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Armor : Item, IEquipable
    {
        public Armor(string Name, string Descr) : base(Name, Descr)
        {

        }
        public override void ShowInfo()
        {
            base.ShowInfo();
        }
        public void Equip(Character user, Inventory inv)
        {
            user.EquipArmor(this);
            inv.Remove(this);
        }
    }
}
