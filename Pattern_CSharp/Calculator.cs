using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Делегат для математических операций с двумя целыми числами.
    /// </summary>
    /// <param name="x">Первое число.</param>
    /// <param name="y">Второе число.</param>
    /// <returns>Результат операции.</returns>
    public delegate int MathOperation(int x, int y);

    /// <summary>
    /// Класс калькулятора, который запускает переданную операцию.
    /// </summary>
    public class Calculator
    {
        /// <summary>
        /// Вызывает переданный делегат с двумя числами.
        /// </summary>
        /// <param name="x">Первое число.</param>
        /// <param name="y">Второе число.</param>
        /// <param name="op">Делегат операции.</param>
        /// <returns>Результат вычисления.</returns>
        public static int Calculate(int x, int y, MathOperation op)
        {
            if (op == null)
            {
                throw new ArgumentException("Операция не может быть пустой");
            }
            return op(x, y);
        }
    }
}
