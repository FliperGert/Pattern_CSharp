using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    public static class StringExtensions
    {
        public static bool isPallidrome(this string text)
        {
            if (text.Length == 0)
            {
                return false;
            }

            for (int i = 0; i < text.Length / 2; i++)
            {
                if (text[i] != text[text.Length - i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}
