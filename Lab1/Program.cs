using System.Text;

abstract class MusicalInstrument
{
    public abstract string _sound { get;  }
    public string _show { get; set; }
    public string _desc { get; set; }
    public string _history { get; set; }
    public MusicalInstrument() { }
    public abstract void Sound();
    public abstract void Show();
    public abstract void Desc();
    public abstract void History();
    public void ShowInfo()
    {
        Sound();
        Show();
        Desc();
        History();
    }
}
class Skrypka : MusicalInstrument
{

    public Skrypka()

    {
        public override string _sound => "вАаАааааа";
        _show = "Це скрипка";
        _desc = "це дерев'яний струнний смичковий музичний інструмент високого регістру, що має чотири струни, смичок та витончений корпус із резонаторними отворами";
        
    }
    public override void Sound()
    {
        Console.WriteLine(_sound);
    }
    public override void Show()
    {
        Console.WriteLine();
    }
    public override void Desc()
    {
        Console.WriteLine();
    }
    public override void History()
    {
        Console.WriteLine("Ляляля");
    }
}
class Ukulele : MusicalInstrument
{
    public Ukulele()
    {
        _sound = "Мммм";
    }
    public override void Sound()
    {
        Console.WriteLine(_sound);
    }
    public override void Show()
    {
        Console.WriteLine("Це скрипка");
    }
    public override void Desc()
    {
        Console.WriteLine("це дерев'яний струнний смичковий музичний інструмент високого регістру, що має чотири струни, смичок та витончений корпус із резонаторними отворами");
    }
    public override void History()
    {
        Console.WriteLine("Ляляля");
    }
}
class Program
{
    static void Main(string[] args)
    {
        Console.OutputEncoding = Encoding.UTF8;
        MusicalInstrument[] mas = new MusicalInstrument[4];
        mas[0] = new Skrypka();
        mas[1] = new Ukulele();
        mas[0].Sound();
        mas[1].Sound();
    }
}