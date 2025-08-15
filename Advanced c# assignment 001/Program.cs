using Advanced_c__assignment_001.Q1;
using Advanced_c__assignment_001.Q2;
using Advanced_c__assignment_001.Q3;
using Advanced_c__assignment_001.Q4;
using System.Collections;
using System.Numerics;
using System.Xml.Linq;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Advanced_c__assignment_001
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Q1


            //1.create a generic Range < T > class that represents a range of values from a
            // minimum value to a maximum value.The range should support basic
            // operations such as checking if a value is within the range and determining
            // the length of the range.
            // Requirements:
            // 1. Create a generic class named Range<T> where T represents the type of
            // values.
            // 2. Implement a constructor that takes the minimum and maximum values
            // to define the range.
            // 3. Implement a method IsInRange(T value) that returns true if the given
            // value is within the range, otherwise false.
            // 4. Implement a method Length() that returns the length of the range (the
            // difference between the maximum and minimum values).
            // 5. Note: You can assume that the type T used in the Range<T> class
            // implements the IComparable<T> interface to allow for comparisons.


            //================================================================================

            //Range<int> range01 = new Range<int>(10, 15);
            //range01.IsInRange(5);
            //Console.WriteLine($"the length of the range = {range01.Length()}");






            #endregion

            #region Q2

            //2.You are given an ArrayList containing a sequence of elements. try to
            //reverse the order of elements in the ArrayList in-place(in the same
            //arrayList) without using the built-in Reverse.Implement a function that
            //takes the ArrayList as input and modifies it to have the reversed order of
            //elements.

            //===========================================================================

            //int[] arr = { 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            //ReversedArray<int>.Reverse(arr);

            //foreach (int item in arr)
            //{
            //    Console.WriteLine(item);
            //}

            //Empolyee[] empolyees = 
            //{
            //    new Empolyee(1, "Alice", 1000),
            //    new Empolyee(2, "Bob", 3000),
            //    new Empolyee(3, "Charlie", 7000),
            //    new Empolyee(4, "David", 4000)
            //};

            //ReversedArray<Empolyee>.Reverse(empolyees);

            //foreach (Empolyee emp in empolyees)
            //{
            //    Console.WriteLine(emp);
            //}



            #endregion

            #region Q3

            //3.You are given a list of integers. Your task is to find and return a new list
            // containing only the even numbers from the given list.

            //int[] nums = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            //int[] evenNumbers = EvenNumbersArray.GetEvenNumbers(nums);

            //foreach (int item in evenNumbers)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region Q4

            //4.implement a custom list called FixedSizeList<T> with a predetermined
            // capacity.This list should not allow more elements than its capacity and
            // should provide clear messages if one tries to exceed it or access invalid
            // indices.
            // Requirements:
            // 1.Create a generic class named FixedSizeList<T>.
            // 2. Implement a constructor that takes the fixed capacity of the list as a
            // parameter.

            // 3.Implement an Add method that adds an element to the list, but throws
            // an exception if the list is already full.
            // 4.Implement a Get method that retrieves an element at a specific index in
            // the list but throws an exception for invalid indices.



            //================================================================================


            //FixedSizeList<int> fixedSizeList = new FixedSizeList<int>(5);

            //fixedSizeList.Add(1);
            //fixedSizeList.Add(2);
            //fixedSizeList.Add(3);
            //fixedSizeList.Add(4);
            //fixedSizeList.Add(5);
            ////fixedSizeList.Add(6);
            //foreach (var item in fixedSizeList.Arr)
            //{
            //    Console.WriteLine(item);
            //}

            //Console.WriteLine(fixedSizeList.Get(4));
            #endregion
        }
    }
}
