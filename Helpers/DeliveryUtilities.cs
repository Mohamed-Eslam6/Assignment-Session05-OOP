using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_Session_05_OOP.Helpers
{
    public class DeliveryUtilities
    {
        public static void PrintSeparator(char ch = '=')
        {
            Console.WriteLine(new string(ch, 42));
        }

        public static void PrintSystemTitle(string title = "Smart Delivery Management System", char ch = '=')
        {
            PrintSeparator(ch);
            Console.WriteLine(title);
            PrintSeparator(ch);
        }
    }
}
