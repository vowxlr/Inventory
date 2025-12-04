using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp11
{
    internal class Character
    {
        private string name;
        private int curHp;
        private int maxHp = 100;
        private int curEnergy;
        private int maxEnergy = 100;
        private int cntGold;
        private Weapon weapon;
        private Armor armor;
        private MagicRing ring;
        private Item item;

        public Character(string Name)
        {
            this.name = Name;
        }
        public string Name { get { return name; } }
        public int CurHp { get { return curHp; } }
        public int MaxHp { get { return maxHp; } }
        public int CurEnergy { get { return curEnergy; } }
        public int MaxEnergy { get { return maxEnergy; } }
        public int CntGold { get { return cntGold; } }
        public Weapon Weapon { get { return weapon; } }
        public Armor Armor { get { return armor; } }
        public MagicRing Ring { get { return ring; } }

        public void AddHealth(int value)
        {
            if ((curHp + value) > maxHp)
            {
                curHp = maxHp;
                Console.WriteLine("Здоровье восстановленно!");
                Console.WriteLine("Текущий показатель здоровья: " + curHp);
            }
            else if ((curHp + value) < 0)
            {
                curHp = 0;
                Console.WriteLine("Здоровье не восстановленно!");
                Console.WriteLine("Текущий показатель здоровья: " + curHp);
            }
            else if (((curHp + value) >= 0) && ((curHp + value) < maxHp))
            {
                curHp += value;
                Console.WriteLine("Здоровье восстановленно!");
                Console.WriteLine("Текущий показатель здоровья: " + curHp);
            }
        }
        public void AddEnergy(int value)
        {
            if ((curEnergy + value) > maxEnergy)
            {
                curEnergy = maxEnergy;
                Console.WriteLine("Энергия восстановленна!");
                Console.WriteLine("Текущий показатель энергии: " + curEnergy);
            }
            else if ((curEnergy + value) < 0)
            {
                curEnergy = 0;
                Console.WriteLine("Энергия не восстановленна!");
                Console.WriteLine("Текущий показатель энергии: " + curEnergy);
            }
            else if (((curEnergy + value) >= 0) && ((curEnergy + value) < maxEnergy))
            {
                curEnergy += value;
                Console.WriteLine("Энергия восстановленна!");
                Console.WriteLine("Текущий показатель энергии: " + curEnergy);
            }
        }
        public void AddGold(int value)
        {
            if((cntGold + value) >= 0)
            {
                cntGold += value;
                Console.WriteLine("Текущее количество золота: " + cntGold);
            }
            if ((cntGold + value) < 0)
            {
                cntGold = 0;
                Console.WriteLine("Вы ушли в минус. Значение золота установлено на отметке 0");
            }
        }
        public void EquipWeapon(Weapon weap)
        {
            weapon = weap;
            Console.WriteLine(weapon.Name + " успешно экипировано!");
        }
        public void EquipArmor(Armor arm)
        {
            armor = arm;
            Console.WriteLine(armor.Name + " успешно надета!");
        }
        public void UnequipWeapon(Weapon weap)
        {
            Console.WriteLine(weapon.Name + " успешно убрано!");
            weapon = null;
        }
        public void UnequipArmor(Armor arm)
        {
            Console.WriteLine(armor.Name + " успешно снята!");
            armor = null;
        }
        public void EquipArtefact(Item it)
        {
            if(item == null)
            {
                item = it;
                Console.WriteLine("Вы успешно достали предмет из инвенторя");
            }
            else
            {
                Console.WriteLine("У вас рук не хватает");
            }
        }
        public void UnequipArtefact(Item item)
        {
            item = null;
        }
        public void ShowInfo()
        {
            Console.WriteLine("Имя: " + name);
            Console.WriteLine("Здоровье: " + curHp + "/" + maxHp);
            Console.WriteLine("Энергия: " + curEnergy + "/" + maxEnergy);
            Console.WriteLine("Золото: " + cntGold);
            Console.WriteLine();
        }
    }
}
