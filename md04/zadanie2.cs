Console.Write("Podaj liczbę: ");
long liczba = long.Parse(Console.ReadLine()!);

if (liczba <= 0)
{
    Console.WriteLine("Liczba musi być dodatnia!");
    return;
}

int liczbaCyfr = 0;
int sumaCyfr = 0;

while (liczba > 0)
{
    sumaCyfr += (int)(liczba % 10);
    liczbaCyfr++;
    liczba /= 10;
}

Console.WriteLine();
Console.WriteLine("Liczba cyfr: " + liczbaCyfr);
Console.WriteLine("Suma cyfr: " + sumaCyfr);
