using question1_ArrayList_;

namespace question1_ArrayList_
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region Question1
            ReverseArrayList_Question1 q1 = new ReverseArrayList_Question1();
            q1.Run();
            #endregion

            #region Question2
            EvenNumbers_Question2 q = new EvenNumbers_Question2();
            q.Run();
            #endregion

            #region Question3
            FixedSizeList_Question2 q2 = new FixedSizeList_Question2();
            q2.Run();
            #endregion

            #region Question4
            GreaterThanX_Question4.Run();
            #endregion

            #region Question5
            var checker = new PalindromeChecker_Question5();
            checker.CheckPalindrome();
            #endregion

            #region Question6
            RemoveDuplicates_Question6 q6 = new RemoveDuplicates_Question6();
            q6.RemoveDuplicates();
            #endregion

            #region Question7
            RemoveOddNumbers_Question7 q7 = new RemoveOddNumbers_Question7();
            q7.RemoveOddNumbers(); 
            #endregion
        }
    }
}
