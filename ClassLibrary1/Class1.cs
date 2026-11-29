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
    public class AnyArray<T> where T : struct 
    {
        T[] list { get; set; }
        AnyArray() { }

    }
    public static class ArrayExtension<T>
    {
        public static T[] Countt(this T[] list, object value) {
            int amount = 0;
            for (int i=0; i < list.Length; i++){
                if (list.GetValue(i).Equals(value))
                {
                    amount++;
                }
                //if (list.GetValue(i) == value) // Цікаво чому воно не працює, як бачу з тестів, не працює з непосилальними типами
                //{
                //    amount++;
                //}
            }
            
            return amount;
        }
        public static Array Unique(this Array list)
        {
            Array unique = Array.CreateInstance(list.GetType(), list.Length);
            int index = 0;
            for (int i = 0; i < list.Length; i++)
            {
                for (int j = 0; j < list.Length; j++)
                {
                    if (list.GetValue(i).Equals(unique.GetValue(j))==false)
                    {
                        list.SetValue(list.GetValue(i), index++);
                        break;
                    }
                }
            }

            return list;

        }
    }
}
