using Lab2;
using Names_generator;
using System.Buffers;
using System.Diagnostics.Tracing;
using System.Security.Principal;
using System.Text;

public class Program
{
    static public void Main(string[] args)
    {

        EventHandler<Message> Operations;
        Operations += testt;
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
            char[] letters = "\rtest,\rhello".ToCharArray();
            for (int i = 0; i < letters.Length; i++)
            {
                Console.Write($"{letters[i]}");
                
                Thread.Sleep(100);
            }
            start = true;
        }
    }
    static void testt(Message message)
    {
        Console.WriteLine(message);
    }
}