using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз_интерфейсы
{
    internal abstract class Item
    {
        protected string name;
        protected string persperation;

        public string Name
        {
            get
            {
                return name;
            }
        }

        public string Persperation
        {
            get
            {
                return persperation;
            }
        }

        public Item(string name, string persperation)
        {
            this.name = name;
            this.persperation = persperation;
        }

        public virtual void ShowInfo()
        {
            Console.WriteLine(name + " - " + persperation);
        }
    }
}
