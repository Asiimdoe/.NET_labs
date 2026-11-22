using System.Runtime.CompilerServices;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ClassLibrary1
{
    public static class StringExtension
    {
        public static int WordCount(this string str, char c)
        {
            int counter = 0;
            for (int i = 0; i < str.Length; i++)
            {
                if (str[i] == c)
                    counter++;
            }
            return counter;
        }
        public static string Invert(this string str)
        {
            char[] list_str = str.ToCharArray();
            string new_str = "";
            for (int i = str.Count() - 1; i >= 0; i--)
            {
                new_str += list_str[i];
            }
            return new_str;
        }
    }

    public static class ArrayExtension
    {
        public static int Countt(this Array list, object value) {
            int amount = 0;
            if (list[0] == value)
            {
                amount++;
            }
            return amount;
        }
    }
}
