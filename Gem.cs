using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal class Gem : Item, ISellable
    {
        private int price;

        public Gem(string name, string persperation, int price) : base(name, persperation)
        {
            this.price = price;
            //this.name = "Драгоценный камень";
            //this.persperation = "Красиво блестит. Можно продать";
        }

        public int Price
        {
            get { return price; }
        }

        public void Sell(Character user)
        {
            user.AddGold(price);
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Можно продать за {price} единиц золота");
        }
    }
}
