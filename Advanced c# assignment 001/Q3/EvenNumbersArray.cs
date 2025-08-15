using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Advanced_c__assignment_001.Q3
{
    internal class EvenNumbersArray
    {
        public static int[] GetEvenNumbers(int[] inputArray)
        {
            if (inputArray.Length == 0 || inputArray is null) return Array.Empty<int>();

            int EvenCount = 0;

            for (int i = 0; i < inputArray.Length; i++)
            {
                if (inputArray[i] % 2 == 0)
                {
                    EvenCount++; 
                }
            }

            int index = 0;

            int[] EvenNumbers = new int[EvenCount];

            for (int i = 0; i < inputArray.Length; i++)
            {
                if (inputArray[i] % 2 == 0)
                {
                    EvenNumbers[index] = inputArray[i];
                    index++;
                }
            }

            return EvenNumbers;

        }
    }
}
