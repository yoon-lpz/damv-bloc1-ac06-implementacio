using System;

namespace SumTwoNumbers
{
    public class SumTwoNumbers
    {
        public static void Main()
        {
            const string Msg_Input1 = "Enter the first integer:";
            const string Msg_Input2 = "Enter the second integer:";
            const string Msg_Result = "The sum is: ";
            int num1, num2, sum;

            Console.WriteLine(Msg_Input1);
            num1 = Int32.Parse(Console.ReadLine());
            Console.WriteLine(Msg_Input2);
            num2 = Int32.Parse(Console.ReadLine());
            sum = num1 + num2;
            Console.WriteLine(Msg_Result + sum);
        }
    }
}