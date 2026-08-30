using Lab2;
using Names_generator;
using System.Text;

public class Program
{
    public void event EventHandler ll;
    static public void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        List<Account> accounts = new List<Account>();

        Names names = new Names();
        for (int i = 0; i < 10; i++)
        {
            Console.WriteLine(names.Generate_full_name("m"));
            Console.WriteLine(names.Generate_full_name("f"));
        }
    }
}