using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Класс для сложения двух чисел.
    /// </summary>
    public class Sum : IMathOperation
    {
        /// <summary>
        /// Складывает два целых числа.
        /// </summary>
        /// <param name="x">Первое слагаемое.</param>
        /// <param name="y">Второе слагаемое.</param>
        /// <returns>Сумма чисел.</returns>
        public int Calculate(int x, int y) => x + y;
    }
}
