using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;


namespace Lab2
{
    
    public class Account
    {
        private int _money;
        public int money { get => _money; set => _money = value ; }
        public string first_name { get; set; }
        public string second_name {  get; set; }
        public string full_name { get; set => string.Join(" ", first_name, second_name); }
        public Account(int amount, string full_name)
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
