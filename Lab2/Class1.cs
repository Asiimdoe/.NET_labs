using System.Net.Mail;

namespace Lab2
{
    public class Names
    {
        public string string_first_names_m = "Адам\r\nАдріан\r\nАзар\r\nАкім\r\nАлан\r\nАльберт\r\nАльфред\r\nАнатолій\r\nАндрій\r\nАнтон\r\nАркадій\r\nАрсен\r\nАрсеній\r\nАртур\r\nАртурій\r\nАрхип\r\nАртем\r\nАртемій\r\nБогдан\r\nБолеслав\r\nБорис\r\nБорислав\r\nВадим\r\nВалентин\r\nВалерій\r\nВасиль\r\nВеніамін\r\nВіктор\r\nВіталій\r\nВлад\r\nВладлен\r\nВладислав\r\nВолодимир\r\nВсеволод\r\nВ'ячеслав\r\nГаврило\r\nГеннадій\r\nГеоргій\r\nГерасим\r\nГліб\r\nГордій\r\nГригорій\r\nДанило\r\nДанил\r\nДем'ян\r\nДенис\r\nДенислав\r\nДмитро\r\nДобромир\r\nДомінік\r\nЄвген\r\nЄвгеній\r\nЄлисей\r\nЄремій\r\nЄфрем\r\nЗахар\r\nЗахарій\r\nЗеновій\r\nІван\r\nІгор\r\nІлля\r\nІнокентій\r\nЙосип\r\nКарл\r\nКарпо\r\nКирило\r\nКлим\r\nКлимент\r\nКостянтин\r\nКузьма\r\nЛаврентій\r\nЛадислав\r\nЛеон\r\nЛеонід\r\nЛеонтій\r\nЛесь\r\nЛюбомир\r\nЛук'ян\r\nМакар\r\nМаксим\r\nМаксиміліан\r\nМар'ян\r\nМарко\r\nМартин\r\nМатвій\r\nМирон\r\nМирослав\r\nМикита\r\nМикола\r\nМирослав\r\nМефодій\r\nНазар\r\nНазарій\r\nНаум\r\nНестор\r\nНикифор\r\nНіл\r\nОлег\r\nОлександр\r\nОлексій\r\nОлексій\r\nОлесь\r\nОмелян\r\nОрест\r\nОстап\r\nПавло\r\nПанкрат\r\nПантелеймон\r\nПетро\r\nПилип\r\nПлатон\r\nПрохор\r\nРадислав\r\nРадомир\r\nРатибор\r\nРафаель\r\nРем\r\nРенат\r\nРинат\r\nРоберт\r\nРодіон\r\nРоман\r\nРостислав\r\nРуслан\r\nСвятополк\r\nСвятослав\r\nСевастян\r\nСемен\r\nСергій\r\nСильвестр\r\nСтаніслав\r\nСтепан\r\nТарас\r\nТеодор\r\nТерентій\r\nТимофій\r\nТимур\r\nТихон\r\nТрохим\r\nУстим\r\nФедір\r\nФелікс\r\nФеодосій\r\nФіларет\r\nХома\r\nЦезар\r\nЮліан\r\nЮрій\r\nЯків\r\nЯкуб\r\nЯн\r\nЯрема\r\nЯрослав\r\nЯромир\r\nАлекс\r\nАлексій\r\nБенедикт\r\nБруно\r\nВільям\r\nВікторіан\r\nГенріх\r\nДжордж\r\nДжек\r\nДжеймс\r\nДжон\r\nДеніел\r\nЕдвард\r\nЕдгар\r\nЕдуард\r\nЕміль\r\nЕрік\r\nЕрнест\r\nКарен\r\nКевін\r\nКлаус\r\nКрістіан\r\nЛеонард\r\nЛуїс\r\nЛукас\r\nМакс\r\nМартін\r\nМайкл\r\nМарк\r\nМетью\r\nНатан\r\nНіколас\r\nОлівер\r\nОскар\r\nПатрік\r\nПоль\r\nРічард\r\nРональд\r\nСемюель\r\nСкотт\r\nТомас\r\nФренк\r\nФредерік\r\nЧарльз\r\nШон\r\nЕнтоні\r\nАндре";
        public string string_first_names_f ;
        public string string_second_names_m ;
        public string string_second_names_f;
        public string first_names_m;
        public string first_names_f;
        public string second_names_m;
        public string second_names_f;
    }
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
    
    public class Person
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
