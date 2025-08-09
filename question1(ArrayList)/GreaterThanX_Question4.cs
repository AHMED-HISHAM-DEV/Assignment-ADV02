using System;

namespace question1_ArrayList_
{
    public class GreaterThanX_Question4
    {
        public static void Run()
        {
            string[] firstLine = Console.ReadLine().Split(' ');
            int n = int.Parse(firstLine[0]);
            int q = int.Parse(firstLine[1]);
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(' '), int.Parse);
            for (int i = 0; i < q; i++)
            {
                int x = int.Parse(Console.ReadLine());
                int count = 0;

                foreach (var num in arr)
                {
                    if (num > x)
                        count++;
                }

                Console.WriteLine(count);
            }
        }
    }
}
