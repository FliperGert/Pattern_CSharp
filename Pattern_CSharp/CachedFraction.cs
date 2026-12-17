using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Обёртка для дроби, которая кэширует её вещественное значение.
    /// </summary>
    public class CachedFraction : IFraction
    {
        private readonly Fraction _fraction;
        private double? _cachedValue;

        /// <summary>
        /// Создаёт кэширующую обёртку для указанной дроби.
        /// </summary>
        /// <param name="fraction">Исходная дробь.</param>
        public CachedFraction(Fraction fraction)
        {
            if (fraction == null)
            {
                throw new ArgumentException("Дробь не может быть null");
            }

            _fraction = fraction;
            _cachedValue = null;
        }

        /// <summary>
        /// Возвращает вещественное значение дроби из кэша или вычисляет его заново.
        /// </summary>
        /// <returns>Вещественное значение дроби.</returns>
        public double GetDoubleValue()
        {
            if (_cachedValue == null)
            {
                _cachedValue = _fraction.GetDoubleValue();
            }

            return _cachedValue.Value;
        }

        /// <summary>
        /// Изменяет числитель и сбрасывает сохранённое значение в кэше.
        /// </summary>
        /// <param name="numeration">Новый числитель.</param>
        public void SetNumeration(int numeration)
        {
            _fraction.SetNumeration(numeration);
            _cachedValue = null;
        }

        /// <summary>
        /// Изменяет знаменатель и сбрасывает сохранённое значение в кэше.
        /// </summary>
        /// <param name="denominator">Новый знаменатель.</param>
        public void SetDenominator(int denominator)
        {
            _fraction.SetDenominator(denominator);
            _cachedValue = null;
        }

        /// <summary>
        /// Возвращает строковое представление дроби.
        /// </summary>
        /// <returns>Строка вида «числитель/знаменатель».</returns>
        public override string ToString()
        {
            return _fraction.ToString();
        }
    }
}
