using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Weapon : Item, IEquipable
    {
        public Weapon(string Name, string Descr) : base(Name, Descr)
        {

        }
        public override void ShowInfo()
        {
            base.ShowInfo();
        }
        public void Equip(Character user, Inventory inv)
        {
            user.EquipWeapon(this);
            inv.Remove(this);
        }
    }
}
