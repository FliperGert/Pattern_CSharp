using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pattern_CSharp
{
    /// <summary>
    /// Интерфейс для объектов, которые умеют мяукать.
    /// </summary>
    public interface IMeowable
    {
        /// <summary>
        /// Издаёт звук мяуканья.
        /// </summary>
        void Meow();
    }
}
