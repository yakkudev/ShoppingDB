using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingDB.Util
{
    public abstract class Id
    {
        private static readonly Random Random = new();
        public static int GenerateId()
        {
            return Random.Next(1, int.MaxValue);
        }
    }
}
