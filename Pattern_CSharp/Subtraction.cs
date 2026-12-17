using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Класс для вычитания двух чисел.
    /// </summary>
    public class Subtraction : IMathOperation
    {
        /// <summary>
        /// Вычитает второе число из первого.
        /// </summary>
        /// <param name="x">Уменьшаемое.</param>
        /// <param name="y">Вычитаемое.</param>
        /// <returns>Разность чисел.</returns>
        public int Calculate(int x, int y) => x - y;
    }
}
