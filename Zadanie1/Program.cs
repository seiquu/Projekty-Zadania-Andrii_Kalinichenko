using System;

class Lotto
{
    static void Main()
    {
        Console.WriteLine("Witaj w grze Lotto!");
        int[] liczbyUzytkownika = new int[6];
// ввод чисел пользователем
        while (true)
        {
            Console.Write("Podaj 6 różnych liczb z zakresu 1–49 (oddzielone spacją): ");
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("Nie wpisano żadnych liczb.\n");
                continue;
            }
// разделение введенной строки на части
            string[] czesci = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (czesci.Length != 6)
            {
                Console.WriteLine("Musi być dokładnie 6 liczb.\n");
                continue;
            }

            bool poprawne = true;
            for (int i = 0; i < 6; i++)
            {
                // проверка если дурак пишет не целые
                if (!int.TryParse(czesci[i], out int liczba))
                {
                    Console.WriteLine("Wpisz tylko liczby całkowite.\n");
                    poprawne = false;
                    break;
                }
  // проверка если дурак пишет что то больше или меньше
                if (liczba < 1 || liczba > 49)
                {
                    Console.WriteLine("Każda liczba musi być w zakresie 1–49.\n");
                    poprawne = false;
                    break;
                }

                // проверка повторных чисел
                for (int j = 0; j < i; j++)
                {
                    if (liczba == liczbyUzytkownika[j])
                    {
                        Console.WriteLine("Liczby nie mogą się powtarzać.\n");
                        poprawne = false;
                        break;
                    }
                }

                if (!poprawne) break;
                liczbyUzytkownika[i] = liczba;
            }

            if (poprawne) break;
        }

        // рандомизирование(лосование) чисел
        int[] losowanie = new int[6];
        Random rnd = new Random();
        int index = 0;
// цикл до тех пор пока не будет 6 уникальных чисел
        while (index < 6)
        {
            int liczba = rnd.Next(1, 50);
            bool powtorzenie = false;

            for (int i = 0; i < index; i++)
            {
                if (losowanie[i] == liczba)
                {
                    powtorzenie = true;
                    break;
                }
            }
// если нет повторений, добавляем число в массив
            if (!powtorzenie)
            {
                losowanie[index] = liczba;
                index++;
            }
        }

        // сортировка простым способом
        Array.Sort(liczbyUzytkownika);
        Array.Sort(losowanie);

        // проверка попаданий по числам
        int trafienia = 0;
        int[] trafione = new int[6];
        for (int i = 0; i < 6; i++)
        {
            for (int j = 0; j < 6; j++)
            {
                if (liczbyUzytkownika[i] == losowanie[j])
                {
                    trafione[trafienia] = liczbyUzytkownika[i];
                    trafienia++;
                }
            }
        }
// вывод результатов
        Console.WriteLine("\nTwoje liczby:      " + string.Join(", ", liczbyUzytkownika));
        Console.WriteLine("Wylosowane liczby: " + string.Join(", ", losowanie));
// вывод попаданий
        if (trafienia > 0)
        {
            Console.Write("Trafione (" + trafienia + "): ");
            for (int i = 0; i < trafienia; i++)
            {
                Console.Write(trafione[i]);
                if (i < trafienia - 1) Console.Write(", ");
            }
            Console.WriteLine();
        }
        else
        {
            Console.WriteLine("Trafione (0): brak trafień");
        }
    }
}