using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Расширяющие методы для строк.
    /// </summary>
    public static class StringExtensions
    {
        /// <summary>
        /// Проверяет, является ли строка палиндромом.
        /// </summary>
        /// <param name="text">Проверяемая строка.</param>
        /// <returns>True, если строка палиндром, иначе false.</returns>
        public static bool IsPalindrome(this string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return false;
            }

            for (int i = 0; i < text.Length / 2; i++)
            {
                if (text[i] != text[text.Length - 1 - i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
