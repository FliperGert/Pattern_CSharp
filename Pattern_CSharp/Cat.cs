using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Класс, описывающий кота.
    /// </summary>
    public class Cat : IMeowable
    {
        /// <summary>
        /// Имя кота.
        /// </summary>
        public string Name { get; private set; }

        /// <summary>
        /// Создаёт кота с заданным именем.
        /// </summary>
        /// <param name="name">Имя кота.</param>
        public Cat(string name)
        {
            if (string.IsNullOrEmpty(name))
            {
                throw new ArgumentException("Имя кота не может быть пустым");
            }
            Name = name;
        }

        /// <summary>
        /// Кот мяукает один раз.
        /// </summary>
        public void Meow()
        {
            Console.WriteLine($"{Name}: мяу!");
        }

        /// <summary>
        /// Кот мяукает указанное количество раз.
        /// </summary>
        /// <param name="n">Количество мяуканий.</param>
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

            Console.WriteLine(output + "!");
        }

        /// <summary>
        /// Возвращает строковое представление кота.
        /// </summary>
        /// <returns>Строка вида «кот: Имя».</returns>
        public override string ToString()
        {
            return $"кот: {Name}";
        }
    }
}
