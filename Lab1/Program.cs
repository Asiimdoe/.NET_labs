using System.ComponentModel.DataAnnotations;
using System.Text;

abstract class MusicalInstrument
{
    public string _sound { get; set; }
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
        _sound = "Ааааааа";
        _show = "Це скрипка";
        _desc = "Дерев'яний струнний смичковий музичний інструмент високого регістру, що має чотири струни, смичок та витончений корпус із резонаторними отворами";
        
    }

    public override void Sound()
    {
        Console.WriteLine(_sound);
    }
    public override void Show()
    {
        Console.WriteLine(_show);
    }
    public override void Desc()
    {
        Console.WriteLine(_desc);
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
        _sound = "БриньБринь";
        
    }
    public Ukulele(string sound)
    {
        _sound = sound;
    }
    public Ukulele(string sound, string desc)
    {
        _sound = sound;
        _desc = desc;
    }
    public Ukulele(MusicalInstrument other)
    {
        _sound = other._sound;
        _desc = other._desc;
    }
    public override void Sound()
    {
        Console.WriteLine(_sound);
    }
    public override void Show()
    {
        Console.WriteLine(_show);
    }
    public override void Desc()
    {
        Console.WriteLine(_desc);
    }
    public override void History()
    {
        Console.WriteLine(_history);
    }
}
class Trombon : MusicalInstrument
{
    public Trombon()
    {
        _sound = "ББбббббббб";
        _show = "Це тромбон";
        _desc = "мідний духовий музичний інструмент басово-тенорового регістру, головною особливістю якого є наявність рухомої куліси (висувної трубки)";
    }
    public Trombon(string sound)
    {
        _sound = sound;
    }
    public Trombon(string sound, string desc)
    {
        _sound = sound;
        _desc = desc;
    }
    public Trombon(MusicalInstrument other)
    {
        _sound = other._sound;
        _desc = other._desc;
    }
    public override void Sound()
    {
        Console.WriteLine(_sound);
    }
    public override void Show()
    {
        Console.WriteLine(_show);
    }
    public override void Desc()
    {
        Console.WriteLine(_desc);
    }
    public override void History()
    {
        Console.WriteLine(_history);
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
        mas[2] = new Ukulele(mas[1]);
        for (int i = 0; i < mas.Length; i++)
        {
            if (mas[i] != null){
                mas[i].ShowInfo();
            }
        }
    }
}