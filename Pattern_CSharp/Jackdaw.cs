using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    public class Jackdaw : IMeowable
    {
        public Jackdaw() { }

        public void Meow ()
        {
            Console.WriteLine("Чайка: мяю");
        }

        public override string ToString()
        {
            return "Чайка";
        }
    }
}
