using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal interface IEquipable
    {
        void Equip(Character user, Inventory inv);
    }
}
