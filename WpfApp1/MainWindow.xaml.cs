using Lab2;
using Names_generator;
using System;
using System.Collections.Generic;
using System.Windows;
using WpfApp1;

namespace Lab2.Gui
{
    public partial class MainWindow : Window
    {
        private List<Account> accounts = new List<Account>();
        private ATM atm;
        private Account current;

        public MainWindow()
        {
            InitializeComponent();

            Random rng = new Random();
            Names names = new Names();
            string list = "";
            for (int i = 0; i < 10; i++)
            {
                accounts.Add(new Account(rng.Next(0, 99999), names.Generate_first_name("r"), names.Generate_second_name("r")));
                list += $"BRUTEFORCED {accounts[i]._full_name}-{accounts[i]._number}={accounts[i].money}; Pin:{accounts[i]._pin}\n ";
            }
            var text = new Window1(list);
            text.Show();

            atm = new ATM(939393, accounts);
            atm.Operation += (s, m) => MessageText.Text = m.Message;
        }

        private void InsertCardButton_Click(object sender, RoutedEventArgs e)
        {
            long.TryParse(CardNumberBox.Text, out long number);
            current = atm.InsertCard(number);
        }

        private void CheckPinButton_Click(object sender, RoutedEventArgs e)
        {
            if (current == null)
            {
                MessageText.Text = "Спочатку вставте картку";
                return;
            }
            int.TryParse(PinBox.Password, out int pin);
            if (pin == current._pin)
            {
                MessageText.Text = "PIN вірний";
            }
            else
            {
                MessageText.Text = "Невірний PIN";
                current = null;
            }
        }

        private void ShowBalanceButton_Click(object sender, RoutedEventArgs e)
        {
            if (current != null) atm.ShowBalance(current);
        }

        private void WithdrawButton_Click(object sender, RoutedEventArgs e)
        {
            if (current == null) return;
            int.TryParse(AmountBox.Text, out int amount);
            atm.Withdrawal(amount, current);
        }

        private void DepositButton_Click(object sender, RoutedEventArgs e)
        {
            if (current == null) return;
            int.TryParse(AmountBox.Text, out int amount);
            atm.Deposit(amount, current);
        }
    }
}
