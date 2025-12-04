using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal interface IDiscardable
    {
        void Discard(Character user, Inventory inv);
    }
}
