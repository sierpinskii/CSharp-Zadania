Console.Write("Podaj pierwszą liczbę: ");
double a = double.Parse(Console.ReadLine()!);

Console.Write("Podaj drugą liczbę: ");
double b = double.Parse(Console.ReadLine()!);

Console.WriteLine();
Console.WriteLine("1 - Dodawanie");
Console.WriteLine("2 - Odejmowanie");
Console.WriteLine("3 - Mnożenie");
Console.WriteLine("4 - Dzielenie");
Console.WriteLine();
Console.Write("Wybierz operację: ");
string? wybor = Console.ReadLine();

Console.WriteLine();
switch (wybor)
{
    case "1":
        Console.WriteLine($"Wynik: {a} + {b} = {a + b}");
        break;
    case "2":
        Console.WriteLine($"Wynik: {a} - {b} = {a - b}");
        break;
    case "3":
        Console.WriteLine($"Wynik: {a} * {b} = {a * b}");
        break;
    case "4":
        if (b == 0)
            Console.WriteLine("Nie można dzielić przez zero!");
        else
            Console.WriteLine($"Wynik: {a} / {b} = {a / b}");
        break;
    default:
        Console.WriteLine("Nieprawidłowy wybór operacji.");
        break;
}
