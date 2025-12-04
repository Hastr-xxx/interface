using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal class Character
    {
        protected string name;
        protected int hp;
        protected int hp_max;
        protected int energy;
        protected int energy_max;
        protected int gold = 0;

        protected Inventory characterInventory;
        private Armor armor;
        private Weapon weapon;
        private MagicRing ring;


        public int Health
        {
            get
            {
                return hp;
            }
        }

        public string Name
        {
            get
            {
                return name;
            }
        }

        public Inventory CharacterInventory
        {
            get
            {
                return characterInventory;
            }
        }

        public Character(string name, int hp, int hp_max, int energy, int energy_max, Inventory characterInventory)
        {
            this.name = name;
            this.hp_max = hp_max;
            this.hp = hp;
            this.energy = energy;
            this.energy_max = energy_max;
            this.characterInventory = characterInventory;
        }


        public void AddHealth(int value)
        {
            if (armor != null && value < 0)
            {
                hp -= Defense(value);
            }
            else
            {
                hp += value;
            }
                
            if (hp < 0)
            {
                hp = 0;
            }

            if (hp > hp_max)
            {
                hp = hp_max;
            }
            Console.WriteLine("Вы изменили здоровье");
        }

        public void AddEnergy(int value)
        {
            energy += value;

            if (energy < 0)
            {
                energy = 0;
            }

            if (energy > energy_max)
            {
                energy = energy_max;
            }
            Console.WriteLine("Вы добавили энергию!");
        }

        public void AddGold(int value)
        {
            gold += value;

            if (gold < 0)
            {
                gold = 0;
            }
            Console.WriteLine("Вы прибавили золото!");
        }

        public void EquipWeapon(Weapon newWeapon)
        {
            weapon = newWeapon;
            Console.WriteLine("Вы экипировали оружие!");
        }

        public void EquipArmor(Armor newArmor)
        {
            armor = newArmor;
            Console.WriteLine("Вы экипировали броню!");
        }

        public void EquipMagicRing(MagicRing newMagicRing)
        {
            ring = newMagicRing;
            Console.WriteLine("Вы экипировали кольцо!");
        }

        public void	UnequipWeapon()
        {
            weapon = null;
            Console.WriteLine("Вы сняли оружие!");
        }

        public void UnequipArmor()
        {
            armor = null;
            Console.WriteLine("Вы сняли броню!");
        }

        public void UnequipMagicRing()
        {
            ring = null;
            Console.WriteLine("Вы сняли кольцо!");
        }

        private int Defense(int damage)
        {
            int newDamage = damage - armor.Protection;

            if (newDamage < 0)
            {
                newDamage = 0;
            }

            return newDamage;
        }


        public void PutDown(Item notadditiveItem)
        {
            //characterInventory.RemoveAt(notadditiveItem);

            characterInventory.RemoveAt(characterInventory.ListItems.IndexOf(notadditiveItem));
        }

        public void ShowCharacterInventory()
        {
            characterInventory.ShowInventory();
        }


        public void ShowInfo()
        {
            Console.WriteLine("Имя персонажа: " + name);
            Console.WriteLine("Текущее здоровье: " + hp);
            Console.WriteLine("Текущая энергия: " + energy);
            Console.WriteLine("Текущий запас золота: " + gold);

            if (weapon != null)
            {
                Console.WriteLine("Экипировано оружие");
            }
            else
            {
                Console.WriteLine("Оружие не экипирована");
            }

            if (armor != null)
            {
                Console.WriteLine("Экипирована броня");
            }
            else
            {
                Console.WriteLine("Броня не экипирована");
            }


            if (ring != null)
            {
                Console.WriteLine("Экипировано кольцо");
            }
            else
            {
                Console.WriteLine("Кольцо не экипировано");
            }
        }
    }
}
