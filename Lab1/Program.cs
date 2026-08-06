using System.Text;

abstract class MusicalInstrument
{
    private string number = "1";
    public string _number { get => number ; set; }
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
    public Ukulele(Ukulele other)
    {
        _sound = other._sound;
        _number = other._number;
        _show = String.Concat(other._show, " номер ", ); // Думав зробити версію де кожен нащадок буде показувати його номер, типу перша скрипка 1, її дитя це 1.2, інше дитя 1.3, перша дитина 1.3.1, друге дитини 1.3 це 1.3.2 і тд, але для цього треба або масиви динамічні, або грамотно зробити структуру з сплітом і останнього мембера парснути в намбер і додати, але часу немає, треба пилити лаби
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
        Console.WriteLine();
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