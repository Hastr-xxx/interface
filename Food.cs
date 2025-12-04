using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal class Food : Item, IUsable
    {
        private int energyPoints;
        public Food(string name, string persperation, int energyPoints) : base(name, persperation)
        {
            this.energyPoints = energyPoints;
            //this.name = "Еда";
            //this.persperation = "восстанавливает энергию";
        }

        public void Use(Character user)
        {
            user.AddEnergy(energyPoints);
        }

        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine($"Восстанавливает {energyPoints} единиц энергии");
        }
    }
}
