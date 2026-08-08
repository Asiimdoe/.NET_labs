namespace Lab2
{
    public class ATM
    {
        private int money=123;
        private int[] id;

        public int[] _id { get => id; set; }
        public int _money { get => money; set => money = _money; }
    }
    public class Person : ATM
    {
        public Person(int money)
        {
            _money = money;
        }
        public void test()
        {
            Console.WriteLine(this._money);
        }
    }

}
