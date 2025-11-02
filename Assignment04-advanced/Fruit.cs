using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment04_advanced
{
    internal class Fruit:IComparable<Fruit>
    {
        public string Name { get; set; }
        public Fruit(string name)
        {
            Name = name;
        }
        public int CompareTo(Fruit other)
        {
            if (other == null)
                return 1;

            return string.Compare(this.Name, other.Name, StringComparison.OrdinalIgnoreCase);
        }
        public override string ToString()
        {
            return Name;
        }
    }
}
