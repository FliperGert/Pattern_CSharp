using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Расширяющие методы для списков.
    /// </summary>
    public static class ListExtensions
    {
        /// <summary>
        /// Считает сумму только чётных чисел в списке.
        /// </summary>
        /// <param name="list">Список целых чисел.</param>
        /// <returns>Сумма чётных элементов.</returns>
        public static long SumEven(this List<int> list)
        {
            if (list == null)
            {
                throw new ArgumentException("Список не может быть null");
            }
            return list.Where(x => x % 2 == 0).Sum();
        }
    }
}
