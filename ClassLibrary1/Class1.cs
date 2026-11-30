using System.Collections;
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
                new_str += list_str[i];
            return new_str;
        }
    }
    public static class ArrayExtension
    {
        public static int Countt<T>(this T[] list, object value) {
            int amount = 0;
            for (int i=0; i < list.Length; i++){
                if (list[i].Equals(value))
                    amount++;
                
                //if (list.GetValue(i) == value) // Цікаво чому воно не працює, як бачу з тестів, не працює з непосилальними типами
                //{
                //    amount++;
                //}
            }
            
            return amount;
        }
        public static void Unique<T>(this T[] list, out T[]list2)
        {
            T[] unique = new T[list.Length];
            int index=0;
            for (int i = 0; i < list.Length; i++)
            {
                //System.Console.WriteLine(list.GetValue(i), unique[i]);
                if (unique.Contains(list[i])==false)
                    unique[index++]= list[i];
            }
            list2=unique;
        }
    }
    public class ExtendedDictionaryElement<T, U, V>
    {
        public T Key { get; set; }
        public U Value1 { get; set; }
        public V Value2 { get; set; }

        public ExtendedDictionaryElement(T key, U value1, V value2)
        {
            Key = key;
            Value1 = value1;
            Value2 = value2;
        }
    }
}
