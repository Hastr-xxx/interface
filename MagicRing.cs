using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal class MagicRing : Item, IEquipable, ISellable
    {
        private int price;
        public MagicRing(string name, string persperation, int price) : base(name, persperation)
        {
            this.name = "Волшебное кольцо";
            this.persperation = "ничего не делает, но можно экипировать и продать";
            this.price = price;
        }

        public int Price
        {
            get { return price; }
        }

        public void Equip(Character user)
        {
            user.EquipMagicRing(this as MagicRing);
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
