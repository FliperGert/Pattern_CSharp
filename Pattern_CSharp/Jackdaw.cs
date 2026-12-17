using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Произвольный класс чайки, умеющей мяукать.
    /// </summary>
    public class Jackdaw : IMeowable
    {
        /// <summary>
        /// Создаёт экземпляр чайки.
        /// </summary>
        public Jackdaw() { }

        /// <summary>
        /// Выводит мяуканье чайки в консоль.
        /// </summary>
        public void Meow()
        {
            Console.WriteLine("Чайка: мяу!");
        }

        /// <summary>
        /// Возвращает название объекта.
        /// </summary>
        /// <returns>Строка «Чайка».</returns>
        public override string ToString()
        {
            return "Чайка";
        }
    }
}
