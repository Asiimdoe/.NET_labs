using Lab2;
using Names_generator;
using System.Diagnostics.Tracing;
using System.Text;

public class Program
{
    public event EventHandler Operations;
    static public void Main(string[] args)
    {
        bool start = true;
        Console.OutputEncoding = Encoding.UTF8;
        List<Account> accounts = new List<Account>();
        Random rng = new Random();
        Names names = new Names();
        for (int i = 0; i < 10; i++)
        {
            accounts.Add( new Account(rng.Next(0,99999999),names.Generate_first_name("r"),names.Generate_second_name("r")));
            Console.WriteLine(accounts[i]._full_name);
        }
        while (start == true)
        {
            char[] letters = "test,\rhello".ToCharArray();
            for (int i = 0; i < letters.Length; i++)
            {
                Console.Write($"{letters[i]}");
                
                Thread.Sleep(100);
            }
            start = false;
        }
    }
}