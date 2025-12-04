using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace дз_интерфейсы
{
    internal class Armor : Item, IEquipable
    {
        private int protection;
        public Armor(string name, string persperation, int protection) : base(name, persperation)
        {
            //this.name = "Защита";
            //this.persperation = "дает защиту";
            this.protection = protection;
        }

        public int Protection
            { get { return protection; } }

        public void Equip(Character user)
        {
            user.EquipArmor(this as Armor);
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine("Защита данной брони: " + protection);
        }
    }
}
