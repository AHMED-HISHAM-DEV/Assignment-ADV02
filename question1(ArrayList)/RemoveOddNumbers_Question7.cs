using System;
using System.Collections.Generic;
using System.Linq;

namespace question1_ArrayList_
{
    public class RemoveOddNumbers_Question7
    {
        public void RemoveOddNumbers()
        {
            Console.Write("Enter list elements separated by space: ");
            List<int> numbers = Console.ReadLine().Split(' ').Select(int.Parse).ToList();

            // Remove all odd numbers
            numbers.RemoveAll(n => n % 2 != 0);

            Console.WriteLine("List after removing odd numbers:");
            Console.WriteLine(string.Join(" ", numbers));
        }
    }
}
