using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Класс для умножения двух чисел.
    /// </summary>
    public class Multi : IMathOperation
    {
        /// <summary>
        /// Умножает два целых числа.
        /// </summary>
        /// <param name="x">Первый множитель.</param>
        /// <param name="y">Второй множитель.</param>
        /// <returns>Произведение чисел.</returns>
        public int Calculate(int x, int y) => x * y;
    }
}
