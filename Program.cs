using System;

namespace EuroToDollar
{
    public class EuroToDollar
    {
        public static void Main()
        {
            const decimal Exchange_Rate = (decimal) 1.12;
            const string Msg_Input = "Enter amount in euros:";
            const string Msg_Result = "Amount in dollars: ";
            decimal euros, dollars;

            Console.WriteLine(Msg_Input);
            euros = decimal.Parse(Console.ReadLine());
            dollars = euros * Exchange_Rate;
            Console.WriteLine(Msg_Result + dollars);

        }
    }
}