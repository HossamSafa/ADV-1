using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C__1
{
    internal class Range<T> where T : IComparable<T>
    {

        public T Min { get; private set; }
        public T Max { get; private set; }
        public Range(T min, T max)
        {
            if (min.CompareTo(max) > 0)
                throw new ArgumentException("Minimum value cannot be greater than maximum value.");

            Min = min;
            Max = max;
        }
        public bool IsInRange(T value)
        {
            return value.CompareTo(Min) >= 0 && value.CompareTo(Max) <= 0;
        }

        public double Length()
        {
            dynamic minValue = Min;
            dynamic maxValue = Max;
            return (double)(maxValue - minValue);
        }

        public override string ToString()
        {
            return $"Range: [{Min} - {Max}]";
        }
    }
}
