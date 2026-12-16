using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    public class Fraction
    {
        public int Numeration { get; private set; }
        public int Denominator { get; private set; }

        public Fraction(int numeration, int denominator)
        {
            if (denominator <= 0)
            {
                throw new ArgumentException("Знаменатель" +
                    " не может быть нулем или отрицательным числом");
            }
            Numeration = numeration;
            Denominator = denominator;
        }

        public static Fraction operator + (Fraction f1, Fraction f2)
        {
            return new Fraction(
                f1.Numeration * f2.Denominator + f1.Denominator * f2.Numeration,
                f1.Denominator * f2.Denominator);
        }

        public static Fraction operator + (Fraction f1, int f2)
        {
            return new Fraction(
                f1.Numeration + f1.Denominator * f2,
                f1.Denominator);
        }

        public static Fraction operator + (int f1, Fraction f2)
        {
            return f2 + f1;
        }

        public static Fraction operator - (Fraction f1, Fraction f2)
        {
            return f1 + new Fraction(-f2.Numeration, f2.Denominator);
        }

        public static Fraction operator - (Fraction f1, int f2)
        {
            return f1 + (-f2);
        }

        public static Fraction operator - (int f1, Fraction f2)
        {
            return new Fraction(
                f1 * f2.Denominator - f2.Numeration,
                f2.Denominator);
        }

        public static Fraction operator * (Fraction f1, Fraction f2)
        {
            return new Fraction(
                f1.Numeration * f2.Numeration,
                f1.Denominator * f2.Denominator);
        }

        public static Fraction operator * (Fraction f1, int f2)
        {
            return new Fraction(
                f1.Numeration * f2,
                f1.Denominator);
        }

        public static Fraction operator * (int f1, Fraction f2)
        {
            return f2 * f1;
        }

        public static Fraction operator / (Fraction f1, Fraction f2)
        {
            return new Fraction(
                f1.Numeration * f2.Denominator,
                f1.Denominator * f1.Numeration);
        }

        public static Fraction operator / (Fraction f1, int f2)
        {
            return new Fraction(
                f1.Numeration,
                f1.Denominator * f2);
        }

        public static Fraction operator / (int f1, Fraction f2)
        {
            return new Fraction(
                f1 * f2.Denominator,
                f2.Numeration);
        }

        public static bool operator == (Fraction f1, Fraction f2)
        {
            if (f1.Numeration == f2.Numeration && f1.Denominator == f2.Denominator)
            {
                return true;
            }
            return false;
        }

        public static bool operator != (Fraction f1, Fraction f2)
        {
            if (f1.Numeration != f2.Numeration || f1.Denominator != f2.Denominator)
            {
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"{Numeration}/{Denominator}";
        }
    }
}
