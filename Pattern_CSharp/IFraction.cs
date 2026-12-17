using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Интерфейс для работы с дробью и получения её вещественного значения.
    /// </summary>
    public interface IFraction
    {
        /// <summary>
        /// Возвращает вещественное значение дроби.
        /// </summary>
        /// <returns>Результат деления числителя на знаменатель.</returns>
        double GetDoubleValue();

        /// <summary>
        /// Устанавливает новое значение числителя.
        /// </summary>
        /// <param name="numeration">Новый числитель.</param>
        void SetNumeration(int numeration);

        /// <summary>
        /// Устанавливает новое значение знаменателя.
        /// </summary>
        /// <param name="denominator">Новый знаменатель.</param>
        void SetDenominator(int denominator);
    }
}
