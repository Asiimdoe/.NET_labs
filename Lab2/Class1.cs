using System.Net.Mail;
using System.Runtime.CompilerServices;


namespace Lab2
{
    
    public class Account
    {
        private int _money=123;
        public int money { get => _money; set => _money = value ; }
        public Account(int amount)
        {
            money = amount;
        }
        
    }
    public class ATM 
    {
        private int _money = 123;
        public int money { get => _money; set => _money = value; }

        private int[] _id;
        public int[] id { get => _id; set; }
        public ATM(int amount)
        {
            Console.WriteLine(money);
            money = amount;
            Console.WriteLine("{0} {1}", amount, money);
        }
        public void ShowBalance()
        {
            Console.WriteLine(money);
        }
        public void Operation(Account person, int amount, string operation)
        {
            if (operation == "Deposit")
            {
                if (money > amount)
                {
                    person.money -= amount;
                    this.money += amount;
                }
            }
            else if (operation == "Withdrawal")
            {
                
            }
        }
    }
    
    //public class Person
    //{
    //    public Person(int amount)
    //    {
    //        Console.WriteLine(money);
    //        money = amount;
    //        Console.WriteLine("{0} {1}", amount, money);
    //    }
    //    public void test()
    //    {
    //        Console.WriteLine(money);
    //    }
    //}

}
