using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal interface IUsable
    {
        void Use(Character user, Inventory inv);
    }
}
