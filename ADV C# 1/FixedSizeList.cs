using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ADV_C__1
{
    internal class FixedSizeList<T>
    {
        private T[] items;   
        private int count;   

        
        public FixedSizeList(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.");

            items = new T[capacity];
            count = 0;
        }

        public int Capacity => items.Length;

        public int Count => count;

        public void Add(T item)
        {
            if (count >= Capacity)
                throw new InvalidOperationException("List is full. Cannot add more elements.");

            items[count] = item;
            count++;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= count)
                throw new IndexOutOfRangeException("Invalid index.");

            return items[index];
        }

    }
}
