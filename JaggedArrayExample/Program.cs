using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JaggedArrayExample
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //====we can write the single dimesnion array 2 ways.below are the examples
            //Single dimesnion array example1
            int[] abc = new int[2];
            abc[0] = 1;//index based assign the value
            abc[1] = 2;
            //abc[2] = 3;//System.IndexOutOfRangeException: 'Index was outside the bounds of the array.'


            int[] abc2 = { 1, 2 };//3rd way


            //single dimension array example2
            int[] abc1 = new int[2] { 1, 2 };//single line we can declare array and intialize or assign the  values at atime.
            //for printing the array elements we will loop through for.
            for (int i = 0; i < abc1.Length; i++)
            {
                Console.WriteLine(abc1[i]);//print the array elemts one by one.
            }
            //==============================================================================
            //Syntax: Datatype [ ][ ] arrayname = new Datatype [rowssize][ ];
            int[][] arr = new int[2][];// Declare the array
            arr[0] = new int[] { 11, 21, 56, 78 };// Initialize the array
            arr[1] = new int[] { 42, 61, 37, 41, 59, 63 };
            // Traverse array elements
            for (int i = 0; i < arr.Length; i++)
            {
                for (int j = 0; j < arr[i].Length; j++)
                {
                    Console.Write(arr[i][j] + " ");//Write=>print the all values same line.
                }
                Console.WriteLine();//WriteLine=>print the data and moving to next line
            }
            //Console.ReadLine();
        }
    }
}
