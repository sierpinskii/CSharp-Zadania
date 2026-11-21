Console.Write("Ile ocen chcesz wprowadzić? ");
int n = int.Parse(Console.ReadLine());

int suma = 0;
int max = 1;
int min = 6;
int pozytywne = 0;

for (int i = 1; i <= n; i++)
{
    Console.Write("Podaj ocenę: ");
    int ocena = int.Parse(Console.ReadLine());

    suma = suma + ocena;

    if (ocena > max)
    {
        max = ocena;
    }

    if (ocena < min)
    {
        min = ocena;
    }

    if (ocena >= 3)
    {
        pozytywne++;
    }
}

double srednia = (double)suma / n;

Console.WriteLine("Średnia: " + srednia.ToString("F2"));
Console.WriteLine("Najwyższa ocena: " + max);
Console.WriteLine("Najniższa ocena: " + min);
Console.WriteLine("Liczba ocen pozytywnych: " + pozytywne);
