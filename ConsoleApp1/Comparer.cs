using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    class Comparer : IEqualityComparer<char[]>
    {
        public bool Equals(char[] x, char[] y)
        {
            if (x == null || y == null) return false;
            if (x.Length != y.Length) return false;

            return x.OrderBy(c => c).SequenceEqual(y.OrderBy(c => c));
        }

        public int GetHashCode(char[] obj)
        {
            if (obj == null) return 0;
            else
            {
                return obj.OrderBy(c => c)
                          .Aggregate(17, (hash, c) => hash * 23 + c.GetHashCode());
            }
        }
    }

}

