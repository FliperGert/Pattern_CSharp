using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Интерфейс для выполнения математической операции над двумя целыми числами.
    /// </summary>
    public interface IMathOperation
    {
        /// <summary>
        /// Выполняет вычисление над двумя числами.
        /// </summary>
        /// <param name="x">Первое число.</param>
        /// <param name="y">Второе число.</param>
        /// <returns>Результат вычисления.</returns>
        int Calculate(int x, int y);
    }
}
