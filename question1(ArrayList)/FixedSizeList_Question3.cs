using System;
using System.Collections.Generic;

public class FixedSizeList<T>
{
    private T[] items;
    private int count;
    private int capacity;

    public FixedSizeList(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentException("Capacity must be greater than 0");

        this.capacity = capacity;
        items = new T[capacity];
        count = 0;
    }

    public void Add(T item)
    {
        if (count >= capacity)
            throw new InvalidOperationException("List is full! Cannot add more elements.");

        items[count] = item;
        count++;
    }

    public T Get(int index)
    {
        if (index < 0 || index >= count)
            throw new IndexOutOfRangeException("Invalid index!");

        return items[index];
    }

    public int Count => count;
    public int Capacity => capacity;
}

public class FixedSizeList_Question2
{
    public void Run()
    {
        try
        {
            FixedSizeList<int> list = new FixedSizeList<int>(3);

            list.Add(10);
            list.Add(20);
            list.Add(30);

            Console.WriteLine("Items in list:");
            for (int i = 0; i < list.Count; i++)
            {
                Console.WriteLine(list.Get(i));
            }
            list.Add(40); 
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error: " + ex.Message);
        }
    }
}
