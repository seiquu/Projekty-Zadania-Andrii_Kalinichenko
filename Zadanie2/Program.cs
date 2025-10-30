using System;

class ZgadnijLiczbe
{
    static void Main()
    {
        Random rnd = new Random();
        int wylosowana = rnd.Next(1, 101); // придумывает числа от 1 до 100
        int proby = 0;
        int liczba = 0;
// вывод в консоль 
        Console.WriteLine("Witaj w grze 'Zgadnij liczbę'!");
        Console.WriteLine("Spróbuj odgadnąć liczbę od 1 do 100.\n");
// цикл до тех пор пока число не будет угадано
        while (liczba != wylosowana)
        {
            // ввод числа пользователем
            Console.Write("Podaj liczbę: ");
            string? input = Console.ReadLine();
            if (!int.TryParse(input, out liczba))
            {
                Console.WriteLine("Wpisz poprawną liczbę całkowitą!\n");
                continue;
            }
// проверка диапазона
            if (liczba < 1 || liczba > 100)
            {
                Console.WriteLine("Liczba musi być w zakresie 1–100.\n");
                continue;
            }

            proby++;
// подсказки пользователю
            if (liczba < wylosowana)
            {
                Console.WriteLine("Za mało!\n");
            }
            else if (liczba > wylosowana)
            {
                Console.WriteLine("Za dużo!\n");
            }
        }
// поздравление с угаданным числом
        Console.WriteLine($"\nBrawo! Zgadłeś liczbę {wylosowana} w {proby} próbach!");
    }
}
