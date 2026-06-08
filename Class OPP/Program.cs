
class Транспорт
{
    public string Название { get; set; } 
    public virtual void Двигаться()
    {
        Console.WriteLine($"{Название} начинает движение.");
    }
}
class Автомобиль : Транспорт
{
    public int КоличествоДверей { get; set; }
    public override void Двигаться()
    {
        Console.WriteLine($"{Название} едет по дороге, сжигая бензин.");
    }
}
class Велосипед : Транспорт
{
    public bool ЕстьЗвонок { get; set; }
    public override void Двигаться()
    {
        Console.WriteLine($"{Название} едет по велодорожке. Педали крутятся.");
    }
}

class Программа
{
    static void Main()
    {
        Автомобиль авто = new Автомобиль
        {
            Название = "BMW",
            КоличествоДверей = 4
        };

        Велосипед велик = new Велосипед
        {
            Название = "Горный велосипед",
            ЕстьЗвонок = true
        };

        Транспорт[] транспортныеСредства = { авто, велик };

        Console.WriteLine("--- Запуск транспорта ---\n");
        foreach (var тс in транспортныеСредства)
        {
            тс.Двигаться();
        }

        Console.ReadLine();
    }
}