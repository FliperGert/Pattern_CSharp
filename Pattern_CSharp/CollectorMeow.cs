using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Вспомогательный класс для вызова мяуканья у набора объектов.
    /// </summary>
    public static class CollectorMeow
    {
        /// <summary>
        /// Вызывает метод Meow у каждого элемента коллекции.
        /// </summary>
        /// <param name="meowables">Коллекция мяукающих объектов.</param>
        public static void AllMeowableDoMeow(IEnumerable<IMeowable> meowables)
        {
            if (meowables == null)
            {
                throw new ArgumentException("Список мяукающих должен быть непустой");
            }

            foreach (var meow in meowables)
            {
                meow?.Meow();
            }
        }
    }
}
