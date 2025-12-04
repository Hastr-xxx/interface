using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal class Weapon : Item, IEquipable
    {
        private int damage;
        public Weapon(string name, string persperation, int damage) : base(name, persperation)
        {
            //this.name = "Оружие";
            //this.persperation = "наносит урон";
            this.damage = damage;
        }

        public void Equip(Character user)
        {
            user.EquipWeapon(this as Weapon);
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Наносит {damage} единиц урона");
        }
    }
}
