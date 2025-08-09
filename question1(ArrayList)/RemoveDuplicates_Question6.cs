using System;
using System.Linq;

namespace question1_ArrayList_
{
    public class RemoveDuplicates_Question6
    {
        public void RemoveDuplicates()
        {
            Console.Write("Enter array size: ");
            int n = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter array elements separated by space:");
            int[] arr = Console.ReadLine().Split(' ').Select(int.Parse).ToArray();

            int[] uniqueArr = arr.Distinct().ToArray();

            Console.WriteLine("Array after removing duplicates:");
            Console.WriteLine(string.Join(" ", uniqueArr));
        }
    }
}
