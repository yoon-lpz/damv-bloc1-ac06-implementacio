using System;

namespace RectangleArea
{
    public class RectangleArea
    {
        public static void Main ()
        {
            const string Msg_Input_Width = "Enter the width of the rectangle:";
            const string Msg_Input_Height = "Enter the height of the rectangle:";
            const string Msg_Result = "The area of the rectangle is: ";
            float width, height, area;

            Console.WriteLine(Msg_Input_Width);
            width = (float) Convert.ToDouble(Console.ReadLine());
            Console.WriteLine(Msg_Input_Height);
            height = (float) Convert.ToDouble(Console.ReadLine());
            area = width * height;
            Console.WriteLine(Msg_Result + area);
        }
    }
}