using System;

namespace CelsiusToKelvin
{
    public class CelsiusToKelvin
    {
        public static void Main()
        {
            const float conv = 273.15f;
            const string Msg_Input = "Enter temperature in Celsius:";
            const string Msg_Result = "Temperature in Kelvin: ";
            float celsius, kelvin;

            Console.WriteLine(Msg_Input);
            celsius = (float) Convert.ToDouble(Console.ReadLine());
            kelvin = celsius + conv;
            Console.WriteLine(Msg_Result + kelvin);
        }
    }
}