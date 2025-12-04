using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal class OldBoot : Item, IDiscardable
    {
        public OldBoot(string name, string persperation) : base(name, persperation)
        {
            //this.name = "Старый ботинок";
            //this.persperation = ;
        }

        public void Discard(Character user)
        {
            user.PutDown(this as OldBoot);
        }


        public override void ShowInfo()
        {
            base.ShowInfo();
            Console.WriteLine("Да, это просто ботинок");
        }
    }
}
