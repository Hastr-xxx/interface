using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal class Scroll : Item, IUsable, ISellable
    {
        private int price;
        public Scroll(string name, string persperation, int price) : base(name, persperation)
        {
            this.name = "Свиток";
            this.persperation = "с шансом 70% восстановит 100 единиц здоровья, в противном случае -50 единиц здоворья";
            this.price = price;
        }

        public int Price
        {
            get { return price; }
        }

        public void Sell(Character user)
        {
            user.AddGold(price);
        }

        public void Use(Character user)
        {
            Random random1 = new Random();
            int chance = random1.Next(1, 10);

            if (chance <= 7)
            {
                user.AddHealth(100);
            }
            else
            {
                user.AddHealth(-100);
            }
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Можно продать за {price} единиц золота");
        }
    }
}
