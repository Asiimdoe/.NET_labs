using System.Net.Mail;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Security.Cryptography.X509Certificates;
using System.Text;


namespace Lab2
{
    public class Account
    {
        private int _money;
        public int _pin { get; set; }
        public int money { get => _money; set => _money = value; }
        public string _first_name { get; set; }
        public string _second_name { get; set; }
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
        public string Type { get; }
        public string Message { get; }

        public MessageArgs(string _type, string _message = "")
        {
            Type = _type;
            Message = _type switch
            {
                "show_balance" => $"Ваш баланс {_message}",
                "withdraw" => $"Видано {_message}",
                "deposit" => $"Покладено на рахунок {_message}",
                "fail_broke" => "На картці недостатньо коштів",
                "fail_wrong" => "Такої картки не існує",
                "fail_broke_atm" => "В банкоматі недостатньо грошей",
                _ => _message
            };
        }
    }
    public class ATM
    {
        public event EventHandler<MessageArgs> Operation;

        private long _money = 123;
        public long money { get => _money; set => _money = value; }

        private int[] _id;
        public int[] id { get => _id; set => _id = value; }

        public List<Account> accounts { get; set; }

        public ATM(long amount, List<Account> accounts)
        {
            money = amount;
            this.accounts = accounts;
        }

        public Account InsertCard(long number)
        {
            Account account = accounts.Find(a => a._number == number);
            if (account == null)
            {
                this.Operation?.Invoke(this, new MessageArgs("fail_wrong"));
            }
            return account;
        }

        public void ShowBalance(Account account)
        {
            this.Operation?.Invoke(this, new MessageArgs("show_balance", $"{account.money}"));
        }
        public void Withdrawal(int amount, Account account)
        {
            if (account.money < amount)
            {
                this.Operation?.Invoke(this, new MessageArgs("fail_broke"));
            }
            else if (this.money < amount)
            {
                this.Operation?.Invoke(this, new MessageArgs("fail_broke_atm"));
            }
            else
            {
                this.money -= amount;
                account.money -= amount;
                this.Operation?.Invoke(this, new MessageArgs("withdraw", $"{amount}"));
            }
        }
        public void Deposit(int amount, Account account)
        {
            account.money += amount;
            this.money += amount;
            this.Operation?.Invoke(this, new MessageArgs("deposit", $"{amount}"));
        }
    }

    public class Bank()
    {
        public event EventHandler Operations;

        public string name { get; set; }
        public ATM[] ATMs { get; set; }
    }
}