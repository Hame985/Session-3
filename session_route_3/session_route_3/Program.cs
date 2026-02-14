namespace session_route_3
{
    internal class Program
    {
        static void Main(string[] args)
        {

//Q1:
//double d = 9.99;
//            int x = (int)d;
//            Console.WriteLine(x);
//        Answer: Prints 9 because casting removes the decimal part(truncation).
//Q2:
//            int n = 5;
//            double d2 = n / 2;
//            Console.WriteLine(d2);
//        Fix: double d2 = n / 2.0;
//        Answer: Now prints 2.5 because division becomes double division.
//Q3:
//            int age = int.Parse(Console.ReadLine()!);
//        Q4:
//            string s = "12a";
//            int x = int.Parse(s);
//        Answer: Throws FormatException because string contains letters.
//        Q5:
//if (int.TryParse(s, out int x))
//                Console.WriteLine(x);
//            else
//                Console.WriteLine("Invalid");
//            Q6:
//            object o = 10;
//            int a = (int)o;
//            Console.WriteLine(a + 1);
//        Answer: Prints 11(boxing then unboxing works correctly).
//        Q7:
//object o = 10;
//            long x = (long)o;
//        Answer: Throws InvalidCastException.
//Fix: long x = Convert.ToInt64(o);
//        Q8:
//            object o = 10;
//            long x = o is long l ? l :
//                     o is int i ? i : -1;
//            Console.WriteLine(x);
//        Q9:
//            string? name = null;
//            Console.WriteLine(name?.Length);
//        Answer: Prints empty line because result is null.
//        Q10:
//string? name2 = null;
//            int length = name2?.Length ?? 0;
//            Console.WriteLine(length);
//        Answer: Prints 0 because of null - coalescing operator.
//Q11:
//        Problem: int.Parse(s ?? "0") still throws if s is not numeric.
//        Better solution: Use int.TryParse.
//        Q12:
//string? s = null;
//            Console.WriteLine(s!.Length);
//        Answer: Throws NullReferenceException.
//Fix: Console.WriteLine(s?.Length ?? 0);
//        Q13:
//            string? s = null;
//            int x = Convert.ToInt32(s);
//            Console.WriteLine(x);
//        Answer: Prints 0.
//        Q14:
//int.Parse(null)->Throws Exception
//Convert.ToInt32(null)->Returns 0
//Q15:
//            string? user = null;
//            Console.WriteLine(user?.ToUpper() ?? "Guest");
        }
    }
}
