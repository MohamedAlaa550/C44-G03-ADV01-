using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_c__assignment_001.Q2
{
    internal  class ReversedArray<T> where T : IComparable<T>
    {

        public static void Reverse(T[] arr)
        {
            if (arr is  null) return;

            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr.Length -i -1; j++)
                {
                    Swap(ref arr[j], ref arr[j + 1]);
                }

            }


        }

        public static void Swap ( ref T a , ref T b )
        {
            T Temp = a;
            a = b;
            b=Temp;
        }
        
    }
}
