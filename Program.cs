using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите имя персонажа: ");
            string name = Console.ReadLine().Trim();
            Character User = new Character(name);

            Armor armor = new Armor("Броня", "Снижает урон на 30%");
            Weapon weapon= new Weapon("Веник свежей крапивы", "Наносит фиксированный урон. С шансом 50% накладывает на врага переодический урон 'ай-яй-яй' на 3 хода");
            HealthPotion healpotion = new HealthPotion("Зелье здоровья", "Восстанавливает 10 единиц здоровья");
            Food food = new Food("Пачка сухариков", "Восстанавливает 10 единиц энергии");
            Gem gem = new Gem("Камень", "Просто камень. Дорогой", 100);
            OldBoot oldboot = new OldBoot("Старый ботинок", "Найден на улице");
            MagicRing ring = new MagicRing("Картофельное колечко", "После тспользования накладывает на врага статус 'голодный' на 3 хода", 150);

            Item itarmor = armor;
            Item itweapon = weapon;
            Item ithealpotion = healpotion;
            Item itfood = food;
            Item itgem = gem;
            Item itoldboot = oldboot;
            Item itring = ring;

            Inventory inv = new Inventory();
            inv.Add(itarmor);
            inv.Add(itweapon);
            inv.Add(ithealpotion);
            inv.Add(itfood);
            inv.Add(itgem);
            inv.Add(itoldboot);
            inv.Add(itring);

            Menu menu = new Menu(User, inv);
            menu.MenuD(User, inv);
        }
    }
}
