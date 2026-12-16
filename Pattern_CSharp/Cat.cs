using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    public class Cat : IMeowable
    {
        public string Name { get; private set; }

        public Cat(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Имя кота не может быть пустым");
            }
            Name = name;
        }

        public void Meow()
        {
            Console.WriteLine($"{Name}: мяу");
        }

        public void Meow(int n)
        {
            if (n <= 0)
            {
                throw new ArgumentException("Кот не может мяукнуть меньше одного раза");
            }

            string output = $"{Name}: мяу";
            for (int i = n; i > 1; i--)
            {
                output += "-мяу";
            }

            Console.WriteLine(output);
        }

        public override string ToString()
        {
            return $"кот: {Name}";
        }
    }
}
