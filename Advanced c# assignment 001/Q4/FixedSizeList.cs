using System;

namespace Advanced_c__assignment_001.Q4
{
    internal class FixedSizeList<T>
    {
        public int Size { get; } // السعة القصوى
        public T[] Arr { get; }
        public int Count { get; private set; }

        public FixedSizeList(int size)
        {
            if (size <= 0)
                throw new ArgumentException("Size must be greater than zero.");

            Size = size;
            Arr = new T[Size];
            Count = 0;
        }

        public void Add(T element)
        {
            if (Count >= Size)
                throw new InvalidOperationException("List is full.");

            Arr[Count] = element;
            Count++;
        }

        public T Get(int index)
        {
            if (index < 0 || index >= Count)
                throw new IndexOutOfRangeException("Index is out of range.");

            return Arr[index];
        }
    }
}
