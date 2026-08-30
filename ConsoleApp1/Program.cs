using Lab2;
using Names_generator;
using System.Text;

public class Program
{

    static public void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        //Person bro = new Person(1243);
        //bro.test();
        Names names = new Names();
        for (int i=0; i<10; i++)
        {
            Console.WriteLine(names.Generate_full_name("m"));
            Console.WriteLine(names.Generate_full_name("f"));

        }
    }

}