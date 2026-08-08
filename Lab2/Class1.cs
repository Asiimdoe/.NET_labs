namespace Lab2
{
    public class General
    {
        private int _money=123;
        public int money { get => _money; set => _money = value ; }
        
    }
    public class ATM : General
    {
        private int[] _id;
        public int[] id { get => _id; set; }
        public ATM(int amount)
        {
            Console.WriteLine(money);
            money = amount;
            Console.WriteLine("{0} {1}", amount, money);
        }
        public void test()
        {
            Console.WriteLine(money);
        }
        public void Operation(Person person, int amount, string operation)
        {
            if (operation == "Deposit")
            {
            
                person.money -= amount;
                this.money += amount;
            }
            else if (operation == "Withdrawal")
            {

            }
        }
    }
    
    public class Person : General
    {
        public Person(int amount)
        {
            Console.WriteLine(money);
            money = amount;
            Console.WriteLine("{0} {1}", amount, money);
        }
        public void test()
        {
            Console.WriteLine(money);
        }
    }

}
