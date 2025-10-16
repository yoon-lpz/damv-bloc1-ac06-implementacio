using System;

namespace AverageThreeNumbers
{
    public class AverageThreeNumbers
    {
        public static void Main()
        {
            const string Msg_Input1 = "Enter the first number:";
            const string Msg_Input2 = "Enter the second number:";
            const string Msg_Input3 = "Enter the third number:";
            const string Msg_Result = "The average is: ";
            float num1, num2, num3, average;

            Console.WriteLine(Msg_Input1);
            num1 = float.Parse(Console.ReadLine());
            Console.WriteLine(Msg_Input2);
            num2 = float.Parse(Console.ReadLine());
            Console.WriteLine(Msg_Input3);
            num3 = float.Parse(Console.ReadLine());
            average = (num1 + num2 + num3) / 3;
            Console.WriteLine(Msg_Result + average);
        }
    }
}