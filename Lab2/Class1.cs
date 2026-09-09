using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography.X509Certificates;


namespace Lab2
{
    public class Account
    {
        private int _money;
        public int _pin { get; set; }
        public int money { get => _money; set => _money = value ; }
        public string _first_name { get; set; }
        public string _second_name {  get; set; }
        public string _full_name { get => string.Join(" ", _first_name, _second_name); }
        public long _number { get; init; }
        public Account(int amount, string first_name, string second_name)
        {
            Random rnd = new Random();
            _pin = rnd.Next(0, 999);
            money = amount;
            _first_name = first_name;
            _second_name = second_name;
            _number = rnd.NextInt64(1000000000000000, 9999999999999999);
        }
    }
    public class MessageArgs : EventArgs
    {
        public string _type {  get; }
        public string _message { get; }

        public MessageArgs(string _type, string _message)
        {
            if (_type == "show_balance")
            {
                _message = $"Ваш баланс {_message}";
            }else if( _type == "withdraw")
            {
                _message = $"Виведено {_message}";
            }else if(_type == "deposit")
            {
                _message = $"Покладено на рахунок {_message}";
            }else if(_type == "fail_broke")
            {
                _message = "На картці недостатньо коштів";
            }else if(_type == "fail_wrong")
            {
                _message = "Такої картки не існує";
            }
        }
    }
    public class ATM 
    {
        public event EventHandler<MessageArgs> Operation;

        private long _money = 123;
        public long money { get => _money; set => _money = value; }

        private int[] _id;
        public int[] id { get => _id; set => _id = value; }    
        public ATM(long amount)
        {
            money = amount;
        }
        public void ShowBalance(Account account)
        {
            this.Operation?.Invoke(this, new MessageArgs("show_balance",$"{account.money}"));
        }
        public void Withdrawal(int amount,Account account)
        {
            if (this.money >= amount)
            {
                this.money -= amount;
                account.money += amount;
                this.Operation?.Invoke(this,new MessageArgs("withdraw",$"{amount}"));
            }
        }
        public void Deposit(int amount,Account account)
        {
            if (account.money >= amount)
            {
                account.money -= amount;
                this.money += amount;
                this.Operation?.Invoke(this,new MessageArgs("deposit",$"{amount}"));
            }
        }
        public void Transfer(int amount,Account from, Account to)
        {
            
        }
    }
    
    public class Bank()
    {
        public event EventHandler Operations;

        public string name { get; set; }
        public ATM[] ATMs { get; set; }
    }
}
