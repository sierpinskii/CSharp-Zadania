Console.Write("Podaj liczbę: ");
long liczba = long.Parse(Console.ReadLine()!);

if (liczba <= 0)
{
    Console.WriteLine("Liczba musi być dodatnia!");
    return;
}

Console.WriteLine();
Console.Write("Liczba odwrotna: ");

while (liczba > 0)
{
    Console.Write(liczba % 10);
    liczba /= 10;
}
Console.WriteLine();
