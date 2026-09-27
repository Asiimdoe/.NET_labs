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
        bool start = true;
        Console.OutputEncoding = Encoding.UTF8;
        List<Account> accounts = new List<Account>();
        Random rng = new Random();
        Names names = new Names();
        ATM atm = new ATM(3000, accounts);
        atm.Operation += testt;
        for (int i = 0; i < 10; i++)
        {
            accounts.Add(new Account(rng.Next(0, 99999999), names.Generate_first_name("r"), names.Generate_second_name("r")));
            Console.WriteLine($"{accounts[i]._full_name} | {accounts[i]._number} | PIN {accounts[i]._pin}");
        }
        Console.Write("\nВставте картку (номер): ");
        Account acc = atm.InsertCard(ReadLong());
        if (acc == null) return;
        Console.Write("Введіть PIN: ");
        if (ReadInt() != acc._pin)
        {
            Console.WriteLine("Невірний PIN");
            return;
        }
        while (start)
        {
            Console.WriteLine("\n1 - Баланс\n2 - Зняти\n3 - Поповнити\n0 - Вихід");
            switch (Console.ReadLine())
            {
                case "1":
                    atm.ShowBalance(acc);
                    break;
                case "2":
                    Console.Write("Сума: ");
                    atm.Withdrawal(ReadInt(), acc);
                    break;
                case "3":
                    Console.Write("Сума: ");
                    atm.Deposit(ReadInt(), acc);
                    break;
                case "0":
                    start = false;
                    break;
            }
        }
    }
    static int ReadInt()
    {
        int.TryParse(Console.ReadLine(), out int x);
        return x;
    }
    static long ReadLong()
    {
        long.TryParse(Console.ReadLine(), out long x);
        return x;
    }
    static void testt(object e, MessageArgs message)
    {
        Console.WriteLine(message.Message);
    }
}