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
        _sound = "Ііііііііі";
        _show = "Це скрипка";
        _desc = "Дерев'яний струнний смичковий музичний інструмент високого регістру, що має чотири струни, смичок та витончений корпус із резонаторними отворами";
        _history = "Сучасна скрипка з'явилася в Італії у першій половині XVI століття. Її предками були арабський ребаб, європейський ребек, віола та народні смичкові інструменти. Засновником класичної форми вважається майстер Андреа Аматі з міста Кремона, де згодом розквітла творчість родини Гварнері та Антоніо Страдіварі";
    }
    public Skrypka(string sound)
    {
        _sound = sound;
        _show = "Це скрипка";
        _desc = "Дерев'яний струнний смичковий музичний інструмент високого регістру, що має чотири струни, смичок та витончений корпус із резонаторними отворами";
        _history = "Сучасна скрипка з'явилася в Італії у першій половині XVI століття. Її предками були арабський ребаб, європейський ребек, віола та народні смичкові інструменти. Засновником класичної форми вважається майстер Андреа Аматі з міста Кремона, де згодом розквітла творчість родини Гварнері та Антоніо Страдіварі";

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
class Ukulele : MusicalInstrument
{
    public Ukulele()
    {
        _sound = "БриньБринь";
        _show = "Це укулеле";
        _desc = "маленький чотириструнний музичний інструмент, який ще називають гавайською гітарою";
        _history = "Укулеле виникло наприкінці XIX століття на Гаваях. Його створили португальські іммігранти на основі традиційного португальського інструмента брагінья. Назва перекладається з гавайської як «стрибаюча блоха», а сам інструмент здобув всесвітню популярність завдяки своєму легкому та веселому звучанню";
        
    }
    public Ukulele(string sound)
    {
        _sound = sound;
        _show = "Це укулеле";
        _desc = "маленький чотириструнний музичний інструмент, який ще називають гавайською гітарою";
        _history = "Укулеле виникло наприкінці XIX століття на Гаваях. Його створили португальські іммігранти на основі традиційного португальського інструмента брагінья. Назва перекладається з гавайської як «стрибаюча блоха», а сам інструмент здобув всесвітню популярність завдяки своєму легкому та веселому звучанню";

    }
    public Ukulele(string sound, string desc)
    {
        _sound = sound;
        _desc = desc;
    }
    public Ukulele(MusicalInstrument other)
    {
        _sound = other._sound;
        _show = other._desc;
        _desc = other._desc;
        _history = other._history;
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
        _history = "Тромбон з'явився у XV столітті в Європі як еволюція середньовічної кулісної труби (сакбута). Назва походить від італійського слова tromba (труба) зі збільшувальним суфіксом -one, що означає «велика труба». Інструмент швидко здобув популярність завдяки унікальній рухомій кулісі, яка дозволяла плавно змінювати висоту звуку";
    }
    public Trombon(string sound)
    {
        _sound = sound;
        _show = "Це тромбон";
        _desc = "мідний духовий музичний інструмент басово-тенорового регістру, головною особливістю якого є наявність рухомої куліси (висувної трубки)";
        _history = "Тромбон з'явився у XV столітті в Європі як еволюція середньовічної кулісної труби (сакбута). Назва походить від італійського слова tromba (труба) зі збільшувальним суфіксом -one, що означає «велика труба». Інструмент швидко здобув популярність завдяки унікальній рухомій кулісі, яка дозволяла плавно змінювати висоту звуку";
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
class Violonchel : MusicalInstrument
{
    public Violonchel()
    {
        _sound = "Ааааааа";
        _show = "Це Віолончель";
        _desc = "великий струнний смичковий музичний інструмент басо-тенорового регістру родини скрипкових";
        _history = "Постання віолончелі сягає початку XVI століття в Італії. Спочатку інструмент використовувався як басовий супровід у церковній та народній музиці. Завдяки майстрам школи Аматі та Страдіварі у XVII–XVIII століттях сформувався класичний розмір віолончелі та її глибоке сольне звучання, що завоювало весь світ";
    }
    public Violonchel(string sound)
    {
        _sound = sound;
        _show = "Це Віолончель";
        _desc = "великий струнний смичковий музичний інструмент басо-тенорового регістру родини скрипкових";
        _history = "Постання віолончелі сягає початку XVI століття в Італії. Спочатку інструмент використовувався як басовий супровід у церковній та народній музиці. Завдяки майстрам школи Аматі та Страдіварі у XVII–XVIII століттях сформувався класичний розмір віолончелі та її глибоке сольне звучання, що завоювало весь світ";
    }
    public Violonchel(string sound, string desc)
    {
        _sound = sound;
        _desc = desc;
    }
    public Violonchel(MusicalInstrument other)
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
        MusicalInstrument[] mas = new MusicalInstrument[5];
        mas[0] = new Skrypka("Ііііііуууу");
        mas[1] = new Ukulele();
        mas[2] = new Ukulele(mas[1]);
        mas[3] = new Trombon();
        mas[4] = new Violonchel();
        for (int i = 0; i < mas.Length; i++)
        {
            if (mas[i] != null){
                mas[i].ShowInfo();
                Console.WriteLine();
            }
        }
    }
}