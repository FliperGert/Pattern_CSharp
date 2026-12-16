using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    public static class ListExtensions
    {
        public static long SumEven(this List<int> list)
        {
            return list.Where(x => x % 2 == 0).Sum();
        }
    }
}
