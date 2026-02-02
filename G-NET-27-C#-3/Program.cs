using System;
using System.ComponentModel;
using System.Drawing;
using static System.Net.Mime.MediaTypeNames;

class Program
{
    static void Main(string[] args)
    {
        #region Q1 Casting double to int
        //double d = 9.99;

        //int x = (int)d;

        //Console.WriteLine(x); // Output: 9
        #endregion

        #region Q2 
        //int n = 5;
        //double d2 = (float)n / 2;//the solution
        //Console.WriteLine(d2);
        #endregion

        #region Q3
        //int age = int.Parse(Console.ReadLine());
        #endregion

        #region Q4
        //String S = "12a";
        //int y=int.Parse(S);
        //Console.WriteLine(y);

        //The program crashes at runtime because "12a" is not a valid integer value.

        #endregion

        #region Q5
        //String z = "12a";
        //if(int.TryParse(z, out int result))
        //{
        //    Console.WriteLine(result);
        //}
        //else
        //{
        //    Console.WriteLine("Conversion failed.");
        //}
        #endregion

        #region Q6
        //object o = 10;
        //    int a = (int)0;
        //Console.WriteLine(a+1); //Output: 1

        ////because the cast is applied to the constant 0, not to the object o
        #endregion

        #region Q7
        //object o = 10;
        //long x = (long)o;
        //Console.WriteLine(x);
        //This code throws a runtime exception and does not print anything.
        // The exception is InvalidCastException.
        //===============================
        //handle the code:
        //object o = 10;
        //long x = (long)(int)o;
        //Console.WriteLine(x);


        #endregion

        #region Q8
        //object o = 10;
        //long x;

        //try
        //{
        //    x = Convert.ToInt64(o); // يحاول يحول لأي نوع رقمي
        //}
        //catch
        //{
        //    x = -1; // لو التحويل فشل
        //}

        //Console.WriteLine(x);

        #endregion

        #region Q9
        //string? name = null;
        //Console.WriteLine(name?.Length);

        //The code prints an empty line.
        //This is because name is null, and the null - conditional operator ?. prevents a NullReferenceException by returning null instead of accessing Length.
        //When Console.WriteLine prints null, it outputs an empty line.
        #endregion

        #region Q10
        //string? name2 = null;
        //int length = name2?.Length ?? 0;

        //The code sets length to 0.
        //Here’s the process:

        //name2 is null.

        //name2?.Length uses the null - conditional operator and returns null instead of throwing an exception.

        //The null - coalescing operator ?? provides a default value of 0 if the left - hand side is null.
        //Therefore, length = 0.
        #endregion

        #region Q11
        //string? s = null;
        //int x = int.Parse(s ?? "0");
        //Console.WriteLine(x);

        //        It will work only if s is null or a valid numeric string

        //        s ?? "0" يعني: لو s null → استخدم "0"

        //لو s = "abc" → int.Parse("abc") → throws FormatException

        //So it’s not completely safe

        //The code can still crash if s contains non-numeric text.
        #endregion

        #region Q12
        //string? s = null;
        //Console.WriteLine(s!.Length);  //System.NullReferenceException

        // handle the code:

        //string? s = null;

        //if (s != null)
        //{
        //    Console.WriteLine(s.Length);
        //}
        //else
        //{
        //    Console.WriteLine(0); // default value if null
        //}

        #endregion

        #region Q13
        //string? s = null;
        //int x = Convert.ToInt32(s);
        //Console.WriteLine(x); // Output: 0
        #endregion

        #region Q14
        //string? s = null;
        //A
        //int a = int.Parse(s);
        //s = null

        //int.Parse(null) throws a ArgumentNullException
        //-----------------------------
        //B
        //int b = Convert.ToInt32(s);
        //Console.WriteLine(b);

        //s = null

        // Convert.ToInt32(null) returns 0

        #endregion

        #region Q15
        //string? user = null;
        //Console.WriteLine((user ?? "Guest").ToUpper());

        #endregion

    }
}