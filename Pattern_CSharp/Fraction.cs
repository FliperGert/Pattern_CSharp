using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Класс, представляющий обыкновенную дробь.
    /// </summary>
    public class Fraction : ICloneable, IFraction
    {
        /// <summary>
        /// Числитель дроби.
        /// </summary>
        public int Numeration { get; private set; }

        /// <summary>
        /// Знаменатель дроби (всегда положительный).
        /// </summary>
        public int Denominator { get; private set; }

        /// <summary>
        /// Создаёт новую дробь с указанным числителем и знаменателем.
        /// </summary>
        /// <param name="numeration">Числитель.</param>
        /// <param name="denominator">Знаменатель (должен быть больше 0).</param>
        public Fraction(int numeration, int denominator)
        {
            if (denominator <= 0)
            {
                throw new ArgumentException("Знаменатель не может быть нулем или отрицательным числом");
            }
            Numeration = numeration;
            Denominator = denominator;
        }

        /// <summary>
        /// Складывает две дроби.
        /// </summary>
        /// <param name="f1">Первая дробь.</param>
        /// <param name="f2">Вторая дробь.</param>
        /// <returns>Новая дробь — результат сложения.</returns>
        public static Fraction operator +(Fraction f1, Fraction f2)
        {
            return new Fraction(
                f1.Numeration * f2.Denominator + f1.Denominator * f2.Numeration,
                f1.Denominator * f2.Denominator);
        }

        /// <summary>
        /// Складывает дробь и целое число.
        /// </summary>
        /// <param name="f1">Дробь.</param>
        /// <param name="f2">Целое число.</param>
        /// <returns>Новая дробь — результат сложения.</returns>
        public static Fraction operator +(Fraction f1, int f2)
        {
            return new Fraction(
                f1.Numeration + f1.Denominator * f2,
                f1.Denominator);
        }

        /// <summary>
        /// Складывает целое число и дробь.
        /// </summary>
        /// <param name="f1">Целое число.</param>
        /// <param name="f2">Дробь.</param>
        /// <returns>Новая дробь — результат сложения.</returns>
        public static Fraction operator +(int f1, Fraction f2)
        {
            return f2 + f1;
        }

        /// <summary>
        /// Вычитает вторую дробь из первой.
        /// </summary>
        /// <param name="f1">Уменьшаемая дробь.</param>
        /// <param name="f2">Вычитаемая дробь.</param>
        /// <returns>Новая дробь — результат вычитания.</returns>
        public static Fraction operator -(Fraction f1, Fraction f2)
        {
            return f1 + new Fraction(-f2.Numeration, f2.Denominator);
        }

        /// <summary>
        /// Вычитает целое число из дроби.
        /// </summary>
        /// <param name="f1">Дробь.</param>
        /// <param name="f2">Целое число.</param>
        /// <returns>Новая дробь — результат вычитания.</returns>
        public static Fraction operator -(Fraction f1, int f2)
        {
            return f1 + (-f2);
        }

        /// <summary>
        /// Вычитает дробь из целого числа.
        /// </summary>
        /// <param name="f1">Целое число.</param>
        /// <param name="f2">Дробь.</param>
        /// <returns>Новая дробь — результат вычитания.</returns>
        public static Fraction operator -(int f1, Fraction f2)
        {
            return new Fraction(
                f1 * f2.Denominator - f2.Numeration,
                f2.Denominator);
        }

        /// <summary>
        /// Умножает две дроби.
        /// </summary>
        /// <param name="f1">Первая дробь.</param>
        /// <param name="f2">Вторая дробь.</param>
        /// <returns>Новая дробь — результат умножения.</returns>
        public static Fraction operator *(Fraction f1, Fraction f2)
        {
            return new Fraction(
                f1.Numeration * f2.Numeration,
                f1.Denominator * f2.Denominator);
        }

        /// <summary>
        /// Умножает дробь на целое число.
        /// </summary>
        /// <param name="f1">Дробь.</param>
        /// <param name="f2">Целое число.</param>
        /// <returns>Новая дробь — результат умножения.</returns>
        public static Fraction operator *(Fraction f1, int f2)
        {
            return new Fraction(
                f1.Numeration * f2,
                f1.Denominator);
        }

        /// <summary>
        /// Умножает целое число на дробь.
        /// </summary>
        /// <param name="f1">Целое число.</param>
        /// <param name="f2">Дробь.</param>
        /// <returns>Новая дробь — результат умножения.</returns>
        public static Fraction operator *(int f1, Fraction f2)
        {
            return f2 * f1;
        }

        /// <summary>
        /// Делит первую дробь на вторую.
        /// </summary>
        /// <param name="f1">Делимая дробь.</param>
        /// <param name="f2">Дробь-делитель.</param>
        /// <returns>Новая дробь — результат деления.</returns>
        public static Fraction operator /(Fraction f1, Fraction f2)
        {
            if (f2.Numeration == 0)
            {
                throw new ArgumentException("Деление на ноль невозможно");
            }

            int num = f1.Numeration * f2.Denominator;
            int den = f1.Denominator * f2.Numeration;
            if (den < 0)
            {
                num = -num;
                den = -den;
            }
            return new Fraction(num, den);
        }

        /// <summary>
        /// Делит дробь на целое число.
        /// </summary>
        /// <param name="f1">Дробь.</param>
        /// <param name="f2">Целое число (делитель).</param>
        /// <returns>Новая дробь — результат деления.</returns>
        public static Fraction operator /(Fraction f1, int f2)
        {
            if (f2 == 0)
            {
                throw new ArgumentException("Деление на ноль невозможно");
            }

            int num = f1.Numeration;
            int den = f1.Denominator * f2;
            if (den < 0)
            {
                num = -num;
                den = -den;
            }
            return new Fraction(num, den);
        }

        /// <summary>
        /// Делит целое число на дробь.
        /// </summary>
        /// <param name="f1">Целое число.</param>
        /// <param name="f2">Дробь (делитель).</param>
        /// <returns>Новая дробь — результат деления.</returns>
        public static Fraction operator /(int f1, Fraction f2)
        {
            if (f2.Numeration == 0)
            {
                throw new ArgumentException("Деление на ноль невозможно");
            }

            int num = f1 * f2.Denominator;
            int den = f2.Numeration;
            if (den < 0)
            {
                num = -num;
                den = -den;
            }
            return new Fraction(num, den);
        }

        /// <summary>
        /// Проверяет равенство двух дробей по значениям числителя и знаменателя.
        /// </summary>
        /// <param name="f1">Первая дробь.</param>
        /// <param name="f2">Вторая дробь.</param>
        /// <returns>True, если дроби равны, иначе false.</returns>
        public static bool operator ==(Fraction f1, Fraction f2)
        {
            if (ReferenceEquals(f1, f2))
            {
                return true;
            }
            if (ReferenceEquals(f1, null) || ReferenceEquals(f2, null))
            {
                return false;
            }
            return f1.Numeration == f2.Numeration && f1.Denominator == f2.Denominator;
        }

        /// <summary>
        /// Проверяет неравенство двух дробей.
        /// </summary>
        /// <param name="f1">Первая дробь.</param>
        /// <param name="f2">Вторая дробь.</param>
        /// <returns>True, если дроби не равны, иначе false.</returns>
        public static bool operator !=(Fraction f1, Fraction f2)
        {
            return !(f1 == f2);
        }

        /// <summary>
        /// Сравнивает текущую дробь с другим объектом.
        /// </summary>
        /// <param name="obj">Объект для сравнения.</param>
        /// <returns>True, если объекты равны по состоянию.</returns>
        public override bool Equals(object obj)
        {
            if (obj is Fraction other)
            {
                return Numeration == other.Numeration && Denominator == other.Denominator;
            }
            return false;
        }

        /// <summary>
        /// Возвращает хэш-код дроби.
        /// </summary>
        /// <returns>Хэш-код.</returns>
        public override int GetHashCode()
        {
            return (Numeration, Denominator).GetHashCode();
        }

        /// <summary>
        /// Создаёт копию текущей дроби.
        /// </summary>
        /// <returns>Новый объект Fraction с такими же полями.</returns>
        public object Clone()
        {
            return new Fraction(Numeration, Denominator);
        }

        /// <summary>
        /// Вычисляет вещественное значение дроби.
        /// </summary>
        /// <returns>Значение дроби в виде double.</returns>
        public double GetDoubleValue()
        {
            return (double)Numeration / Denominator;
        }

        /// <summary>
        /// Устанавливает новое значение числителя.
        /// </summary>
        /// <param name="numeration">Новый числитель.</param>
        public void SetNumeration(int numeration)
        {
            Numeration = numeration;
        }

        /// <summary>
        /// Устанавливает новое значение знаменателя.
        /// </summary>
        /// <param name="denominator">Новый знаменатель (больше 0).</param>
        public void SetDenominator(int denominator)
        {
            if (denominator <= 0)
            {
                throw new ArgumentException("Знаменатель не может быть нулем или отрицательным числом");
            }
            Denominator = denominator;
        }

        /// <summary>
        /// Возвращает строковое представление дроби.
        /// </summary>
        /// <returns>Строка вида «числитель/знаменатель».</returns>
        public override string ToString()
        {
            return $"{Numeration}/{Denominator}";
        }
    }
}
