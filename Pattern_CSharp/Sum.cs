using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    public class Sum: IMathOperation
    {
        public double Calculate(int x, int y) => x + y;
    }
}
