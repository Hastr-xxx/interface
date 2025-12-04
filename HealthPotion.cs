using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal class HealthPotion : Item, IUsable
    {
        private int healPoints;

        public HealthPotion(string name, string persperation, int healPoints) : base(name, persperation)
        {
            this.healPoints = healPoints;
        }

        public void Use(Character user)
        {
            user.AddHealth(healPoints);
            Console.WriteLine("Вы использовали зелье");
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Восстанавливает {healPoints} единиц здоворья");
        }
    }
}
