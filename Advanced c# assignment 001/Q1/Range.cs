using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_c__assignment_001.Q1
{
    internal class Range<T> where T : IComparable<T>,ISubtractionOperators<T, T, T>
    {
       
        #region Properties

        public T? Minimum { get; set; }
        public T? Maximum { get; set; }

        #endregion

        #region Ctor
        public Range(T minimum, T maximum)
        {
            Minimum = minimum;
            Maximum = maximum;

            if (Minimum?.CompareTo(Maximum) > 0)
                throw new ArgumentException("Minimum value cannot be greater than maximum");
        }
        #endregion

        #region Methods

        public bool IsInRange(T value)
        {
            if (value.CompareTo(Minimum) >= 0 && value.CompareTo(Maximum) <= 0)
            {
                Console.WriteLine($"value ({value}) is in range");
                return true;
            }
            else
            {
                Console.WriteLine($"value ({value}) is not in range");
                return false;
            }
        }

        public T Length()
        {
            if (Minimum == null || Maximum == null)
            {
                throw new InvalidOperationException("Minimum and Maximum must be set before calculating length.");
            }
            if (Maximum.CompareTo(Maximum) >= 0)
            {
                return Maximum - Minimum;
            }
            else
            {
                throw new InvalidOperationException("Maximum must be greater than or equal to Minimum.");
            }
        }

        #endregion
    }
}
