using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Inventory inventory = new Inventory();

            HealthPotion healthPotion = new HealthPotion("Лечебное зелье", "восстанавливает здоровье", 150);
            Food chiken = new Food("Курица", "восстанавливает энергию", 100);
            OldBoot botik = new OldBoot("Старый ботинок", "просто ботинок лол");
            Weapon blade = new Weapon("Меч", "наносит урон", 50);
            Armor armor = new Armor("Защита", "дает защиту", 100);
            MagicRing magicRing = new MagicRing("Волшебное кольцо", "ничего не делает, но можно экипировать и продать", 150);
            Scroll scroll = new Scroll("Свиток", "с шансом 70% восстановит 100 единиц здоровья, в противном случае -50 единиц здоворья", 250);


            Console.WriteLine("Введите имя персонажа");
            Character character = new Character(Console.ReadLine(), 500, 1000, 100, 1000, inventory);

            inventory.Add(healthPotion);
            inventory.Add(armor);
            inventory.Add(magicRing);
            inventory.Add(scroll);
            inventory.Add(chiken);
            inventory.Add(blade);
            inventory.Add(botik);

            while (true)
            {
                character.ShowInfo();
                Console.WriteLine();
                inventory.ShowInventory();

                Console.WriteLine();

                Console.WriteLine("Выберите действие:");
                Console.WriteLine("1 — Использовать предмет");
                Console.WriteLine("2 — Экипировать предмет");
                Console.WriteLine("3 — Продать предмет");
                Console.WriteLine("4 — Выбросить предмет");
                Console.WriteLine("0 — Выход");

                Console.WriteLine();

                Console.WriteLine("Введите целое число");
                int number;
                while (int.TryParse(Console.ReadLine(), out number) != true || number > 4 || number < 0)
                {
                    Console.WriteLine("Введён не верный формат целого числа");
                }

                Console.Clear();

                if (number == 0)
                {
                    Console.WriteLine("Игра завершена!");
                    break;
                }

                inventory.ShowInventory();
                Console.WriteLine();
                Console.WriteLine("Введите индекс предмета для взаимодействия");

                Console.WriteLine();

                Console.WriteLine("Введите целое число");
                int ind;
                while (int.TryParse(Console.ReadLine(), out ind) != true)
                {
                    Console.WriteLine("Введён не верный формат целого числа");
                }

                Item curr_item = inventory.GetItem(ind);

                Console.WriteLine();

                if (number == 1)
                {
                    if (curr_item is IUsable usable)
                    {
                        usable.Use(character);
                    }
                    else
                    {
                        Console.WriteLine("Этот предмет нельзя использовать");
                    }
                }
                

                if (number == 2)
                {
                    if (curr_item is IEquipable equipable)
                    {
                        equipable.Equip(character);
                    }
                    else
                    {
                        Console.WriteLine("Этот предмет нельзя экипировать");
                    }
                }
                

                if (number == 3)
                {
                    if (curr_item is ISellable sellablee)
                    {
                        sellablee.Sell(character);
                    }
                    else
                    {
                        Console.WriteLine("Этот предмет нельзя продать");
                    }
                }
                

                if (number == 4)
                {
                    if (curr_item is IDiscardable discardable)
                    {
                        discardable.Discard(character);
                    }
                    else
                    {
                        Console.WriteLine("Этот предмет нельзя выбросить");
                    }
                }

                

                Console.ReadKey();
                Console.Clear();
                Console.WriteLine("Нажмите, чтобы продолжить");
            }
            
        }
    }
}
