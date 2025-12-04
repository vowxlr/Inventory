using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Menu
    {
        protected bool close = false;
        public Menu(Character user, Inventory inv)
        {

        }
        public bool Close { get  { return close; } }
        public void MenuD(Character user, Inventory inv)
        {
            while(close == false)
            {
                inv.ShowInventory();
                Console.WriteLine(" ");
                Console.WriteLine("-------------------");
                Console.WriteLine("#Выберите действие: ");
                Console.WriteLine("1 — Использовать предмет");
                Console.WriteLine("2 — Экипировать предмет");
                Console.WriteLine("3 — Продать предмет");
                Console.WriteLine("4 — Выбросить предмет");
                Console.WriteLine("5 — Добавить предмет (который уже есть в инвентаре)");
                Console.WriteLine("0 — Выход");
                Console.WriteLine("-------------------");
                string n = Console.ReadLine().Trim();
                if(int.TryParse(n, out int numb) && (int.Parse(n) >= 0) && (int.Parse(n) <= 5))
                {
                    switch(numb)
                    {
                        case 0:
                            close = true;
                            break;

                        case 1:
                            Item it1 = GetIt(inv);
                            if (it1 is IUsable uit1)
                            {
                                uit1.Use(user, inv);
                            }
                            else
                            {
                                Console.WriteLine($"Предмет '{it1.Name}' не юзабельный");
                            }
                                break;

                        case 2:
                            Item it2 = GetIt(inv);
                            if (it2 is IEquipable uit2)
                            {
                                uit2.Equip(user, inv);
                            }
                            else
                            {
                                Console.WriteLine($"Предмет '{it2.Name}' нельзя экипировать");
                            }
                            break;

                        case 3:
                            Item it3 = GetIt(inv);
                            if (it3 is ISellable uit3)
                            {
                                uit3.Sell(user, inv);
                            }
                            else
                            {
                                Console.WriteLine($"Предмет '{it3.Name}' нельзя продать");
                            }
                            break;

                        case 4:
                            Item it4 = GetIt(inv);
                            if (it4 is IDiscardable uit4)
                            {
                                uit4.Discard(user, inv);
                            }
                            else
                            {
                                Console.WriteLine($"Предмет '{it4.Name}' нельзя выбрость");
                            }
                            break;
                        case 5:
                            Item it5 = GetIt(inv);
                            inv.Add(it5);
                            break;
                    }
                }
            }
        }
        public Item GetIt(Inventory inv)
        {
            while(true)
            {
                Console.WriteLine("Введите индекс предмета: ");
                string n = Console.ReadLine().Trim();
                if(int.TryParse(n, out int numb) && (int.Parse(n) >= 0) && int.Parse(n) < inv.Items.Count)
                {
                    if(inv.GetItem(numb) != null)
                    {
                        return inv.GetItem(numb);
                    }
                }
            }
        }
    }
}
