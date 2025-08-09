using System;
using System.Collections;

public class ReverseArrayList_Question1
{
    public void Run()
    {
        ArrayList myList = new ArrayList() { 1, 2, 3, 4, 5 };

        Console.WriteLine("Before Reverse:");
        foreach (var item in myList)
            Console.Write(item + " ");

        ReverseArrayList(myList);

        Console.WriteLine("\nAfter Reverse:");
        foreach (var item in myList)
            Console.Write(item + " ");
    }

    private void ReverseArrayList(ArrayList list)
    {
        int left = 0;
        int right = list.Count - 1;

        while (left < right)
        {
            object temp = list[left];
            list[left] = list[right];
            list[right] = temp;

            left++;
            right--;
        }
    }
}
