using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Обёртка для подсчёта количества мяуканий объекта.
    /// </summary>
    public class MeowCounter : IMeowable
    {
        private readonly IMeowable _meowable;

        /// <summary>
        /// Количество раз, которое объект мяукнул.
        /// </summary>
        public int Count { get; private set; }

        /// <summary>
        /// Создаёт счётчик для указанного мяукающего объекта.
        /// </summary>
        /// <param name="meowable">Объект, реализующий IMeowable.</param>
        public MeowCounter(IMeowable meowable)
        {
            if (meowable == null)
            {
                throw new ArgumentException("Пустое значение");
            }

            _meowable = meowable;
        }

        /// <summary>
        /// Увеличивает счётчик и вызывает мяуканье у вложенного объекта.
        /// </summary>
        public void Meow()
        {
            Count++;
            _meowable.Meow();
        }
    }
}
