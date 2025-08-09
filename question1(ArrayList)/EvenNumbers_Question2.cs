using System;
using System.Collections.Generic;

public class EvenNumbers_Question2
{
    public void Run()
    {
        List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8 };

        Console.WriteLine("Original List:");
        foreach (var num in numbers)
            Console.Write(num + " ");

        List<int> evenNumbers = GetEvenNumbers(numbers);

        Console.WriteLine("\nEven Numbers:");
        foreach (var num in evenNumbers)
            Console.Write(num + " ");
    }

    private List<int> GetEvenNumbers(List<int> numbers)
    {
        List<int> result = new List<int>();

        foreach (var num in numbers)
        {
            if (num % 2 == 0)
                result.Add(num);
        }

        return result;
    }
}
