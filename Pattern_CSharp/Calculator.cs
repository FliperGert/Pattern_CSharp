using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    public delegate double MathOperation(int x, int y);
    public class Calculator
    {
        public static double Calculate(int x, int y, MathOperation op) => op(x, y);
    }
}
