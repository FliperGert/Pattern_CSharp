using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    public static class CollectorMeow
    {
        public static void AllMeowableDoMeow(IEnumerable<IMeowable> meowables)
        {
            if (meowables == null)
            {
                throw new ArgumentException("Список мяукающих должен быть непустой");
            }

            foreach (var meow in meowables)
            {
                meow?.Meow();
            }
        }
    }
}
