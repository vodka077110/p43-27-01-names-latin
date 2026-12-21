class Program
{
    // 1) Один символ латиницей по таблице Alphabet (файл Alphabet.cs):
    //    - строчная буква из Alphabet.Cyrillic → строка Alphabet.Latin с тем же индексом: 'ж' → "zh";
    //    - заглавная буква → то же, но первая латинская буква заглавная: 'Ж' → "Zh", 'Щ' → "Shch";
    //      если латинская запись пустая ('Ъ', 'Ь') → "";
    //    - символа нет в таблице (пробел, дефис, цифра, латинская буква) → сам символ строкой: '-' → "-".
    static string LatinLetter(char c)
    {
        // Ищем букву в таблице (в строчном виде)
        char lower = char.ToLower(c);
        int index = Alphabet.Cyrillic.IndexOf(lower);
        if (index == -1)
            return c.ToString(); // нет в таблице — оставляем как есть

        string latin = Alphabet.Latin[index];
        if (c == lower || latin == "")
            return latin; // строчная буква или пустая запись (ъ, ь)

        // Заглавная: первую латинскую букву делаем заглавной
        return latin.Substring(0, 1).ToUpper() + latin.Substring(1);
    }

    // 2) Вся строка латиницей: каждый символ через LatinLetter.
    // Пример: "Ахметова Айгерим Болатқызы" → "Akhmetova Aigerim Bolatkyzy"
    static string ToLatin(string text)
    {
        string result = "";
        foreach (char c in text)
            result += LatinLetter(c);
        return result;
    }

    // 3) Фамилии (первые слова ФИО) кириллицей разные, а латиницей одинаковые.
    // Пример: "Әлиев Мұрат Серікұлы" и "Алиев Мирас Ринатович" → true (обе фамилии "Aliev")
    //         "Ким Анна Сергеевна" и "Ким Алексей Викторович" → false (фамилии одинаковые и кириллицей)
    static bool SameInLatin(string fullName1, string fullName2)
    {
        string surname1 = fullName1.Split(' ')[0];
        string surname2 = fullName2.Split(' ')[0];
        // Кириллицей разные, а латиницей одинаковые
        return surname1 != surname2 && ToLatin(surname1) == ToLatin(surname2);
    }

    // 4) Выведите все пары студентов из names, для которых SameInLatin = true, по одной строке:
    //    "Әлиев Мұрат Серікұлы и Алиев Мирас Ринатович: Aliev"
    //    Каждую пару один раз: names[i] и names[j] при i < j, в порядке списка.
    static void PrintSameInLatin(string[] names)
    {
        // Перебираем все пары i < j, чтобы каждая пара была один раз
        for (int i = 0; i < names.Length; i++)
        {
            for (int j = i + 1; j < names.Length; j++)
            {
                if (SameInLatin(names[i], names[j]))
                {
                    string surname = ToLatin(names[i].Split(' ')[0]);
                    Console.WriteLine($"{names[i]} и {names[j]}: {surname}");
                }
            }
        }
    }

    static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Запуск со своим ФИО: dotnet run -- "Фамилия Имя Отчество"
        if (args.Length > 0)
        {
            string mine = string.Join(" ", args);
            Console.WriteLine($"{mine} → {ToLatin(mine)}");
            return;
        }

        Check("LatinLetter('ж')", LatinLetter('ж'), "zh");
        Check("LatinLetter('Ж')", LatinLetter('Ж'), "Zh");
        Check("LatinLetter('Щ')", LatinLetter('Щ'), "Shch");
        Check("LatinLetter('ә')", LatinLetter('ә'), "a");
        Check("LatinLetter('Ү')", LatinLetter('Ү'), "U");
        Check("LatinLetter('ь')", LatinLetter('ь'), "");
        Check("LatinLetter('Ъ')", LatinLetter('Ъ'), "");
        Check("LatinLetter('-')", LatinLetter('-'), "-");
        Check("LatinLetter(' ')", LatinLetter(' '), " ");
        Check("LatinLetter('Q')", LatinLetter('Q'), "Q");

        Check("ToLatin(\"Ахметова Айгерим Болатқызы\")", ToLatin("Ахметова Айгерим Болатқызы"), "Akhmetova Aigerim Bolatkyzy");
        Check("ToLatin(\"Щербаков Фёдор Павлович\")", ToLatin("Щербаков Фёдор Павлович"), "Shcherbakov Fyodor Pavlovich");
        Check("ToLatin(\"Шевченко Юлия Андреевна\")", ToLatin("Шевченко Юлия Андреевна"), "Shevchenko Yuliya Andreevna");
        Check("ToLatin(\"Тоқтарова Гүлназ Ғаниқызы\")", ToLatin("Тоқтарова Гүлназ Ғаниқызы"), "Toktarova Gulnaz Ganikyzy");
        Check("ToLatin(\"Хасанов Ильяс\")", ToLatin("Хасанов Ильяс"), "Khasanov Ilyas");
        Check("ToLatin(\"Петрова-Сидорова\")", ToLatin("Петрова-Сидорова"), "Petrova-Sidorova");
        Check("ToLatin(\"\")", ToLatin(""), "");

        Check("SameInLatin(Әлиев Мұрат, Алиев Мирас)", SameInLatin("Әлиев Мұрат Серікұлы", "Алиев Мирас Ринатович"), true);
        Check("SameInLatin(Жұмабекова Әсел, Жумабекова Динара)", SameInLatin("Жұмабекова Әсел", "Жумабекова Динара Ивановна"), true);
        Check("SameInLatin(Ким Анна, Ким Алексей)", SameInLatin("Ким Анна Сергеевна", "Ким Алексей Викторович"), false);
        Check("SameInLatin(Ахметова Айгерим, Шевченко Юлия)", SameInLatin("Ахметова Айгерим Болатқызы", "Шевченко Юлия Андреевна"), false);
        Check("SameInLatin(Ли Ян, Лиева Ян)", SameInLatin("Ли Ян", "Лиева Ян"), false);

        Console.WriteLine();
        Console.WriteLine($"Группа {OurGroup.Name} латиницей:");
        for (int i = 0; i < OurGroup.Names.Length; i++)
            Console.WriteLine($"{i + 1}. {OurGroup.Names[i]} → {ToLatin(OurGroup.Names[i])}");

        Console.WriteLine();
        Console.WriteLine("Фамилии, одинаковые латиницей:");
        PrintSameInLatin(OurGroup.Names);
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }

    static void Check(string what, bool result, bool expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено {(result ? "true" : "false")}, ожидалось {(expected ? "true" : "false")} - {status}");
    }
}
