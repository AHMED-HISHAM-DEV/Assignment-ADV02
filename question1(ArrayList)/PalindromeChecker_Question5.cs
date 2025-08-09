using System;
namespace question1_ArrayList_
{
    public class PalindromeChecker_Question5
    {
        public void CheckPalindrome()
        {
            int n = int.Parse(Console.ReadLine());
            int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            bool isPalindrome = true;
            for (int i = 0; i < n / 2; i++)
            {
                if (arr[i] != arr[n - i - 1])
                {
                    isPalindrome = false;
                    break;
                }
            }
            if (isPalindrome)
                Console.WriteLine("YES");
            else
                Console.WriteLine("NO");
        }
    }
}
