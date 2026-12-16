using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    public class MeowCounter : IMeowable
    {
        private readonly IMeowable _meowable;
        public int Count { get; private set; }

        public MeowCounter(IMeowable meowable)
        {
            if (meowable == null)
            {
                throw new ArgumentException("Пустое значение");
            }

            _meowable = meowable;
        }

        public void Meow()
        {
            Count++;
            _meowable.Meow();
        }
    }
}
