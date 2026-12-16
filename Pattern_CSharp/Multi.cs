using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    public class Multi : IMathOperation
    {
        public double Calculate(int x, int y) => x * y;
    }
}
