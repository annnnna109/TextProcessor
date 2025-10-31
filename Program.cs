namespace TextProcessor
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Текстовый процессор v1.0");

            while (true)
            {
                Console.WriteLine("\n1. Анализ текста");
                Console.WriteLine("2. Форматирование текста");
                Console.WriteLine("3. Выход");
                Console.Write("Выберите действие: ");

                var x = Console.ReadLine();

                if (x == "1")
                {
                    DoTextAnalysis();
                }
                else if (x == "2")
                {
                    DoTextFormatting();
                }
                else if (x == "3")
                {
                    break;
                }
            }
        }

        static void DoTextAnalysis()
        {
            Console.Write("Введите текст: ");
            string t = Console.ReadLine();

            // Подсчет слов
            int c = 0;
            bool w = false;
            for (int i = 0; i < t.Length; i++)
            {
                if (t[i] == ' ' || t[i] == '.' || t[i] == ',' || t[i] == '!' || t[i] == '?')
                {
                    w = false;
                }
                else if (!w)
                {
                    c++;
                    w = true;
                }
            }

            // Поиск самого длинного слова
            string lw = "";
            string cw = "";
            for (int i = 0; i < t.Length; i++)
            {
                if (char.IsLetter(t[i]))
                {
                    cw += t[i];
                }
                else
                {
                    if (cw.Length > lw.Length)
                    {
                        lw = cw;
                    }
                    cw = "";
                }
            }
            if (cw.Length > lw.Length)
            {
                lw = cw;
            }

            // Частота символов
            Dictionary<char, int> f = new Dictionary<char, int>();
            foreach (char ch in t)
            {
                if (f.ContainsKey(ch))
                {
                    f[ch]++;
                }
                else
                {
                    f[ch] = 1;
                }
            }

            Console.WriteLine($"Количество слов: {c}");
            Console.WriteLine($"Самое длинное слово: {lw}");
            Console.WriteLine("Частота символов (топ-10):");
            foreach (var item in f.OrderByDescending(k => k.Value).Take(10))
            {
                Console.WriteLine($"'{item.Key}': {item.Value}");
            }
        }

        static void DoTextFormatting()
        {
            Console.Write("Введите текст: ");
            string text = Console.ReadLine();

            Console.WriteLine("1. Удалить лишние пробелы");
            Console.WriteLine("2. Изменить регистр");
            Console.WriteLine("3. Выровнять текст по ширине");
            var choice = Console.ReadLine();

            if (choice == "1")
            {
                // Удаление лишних пробелов
                string result = "";
                bool lastWasSpace = false;
                for (int i = 0; i < text.Length; i++)
                {
                    if (text[i] == ' ')
                    {
                        if (!lastWasSpace)
                        {
                            result += text[i];
                            lastWasSpace = true;
                        }
                    }
                    else
                    {
                        result += text[i];
                        lastWasSpace = false;
                    }
                }
                Console.WriteLine($"Результат: {result}");
            }
            else if (choice == "2")
            {
                Console.WriteLine("1. ВЕРХНИЙ РЕГИСТР");
                Console.WriteLine("2. нижний регистр");
                var caseChoice = Console.ReadLine();

                string caseResult = "";
                if (caseChoice == "1")
                {
                    for (int i = 0; i < text.Length; i++)
                    {
                        caseResult += char.ToUpper(text[i]);
                    }
                }
                else if (caseChoice == "2")
                {
                    for (int i = 0; i < text.Length; i++)
                    {
                        caseResult += char.ToLower(text[i]);
                    }
                }
                Console.WriteLine($"Результат: {caseResult}");
            }
            else if (choice == "3")
            {
                Console.Write("Введите ширину (30-100): ");
                int width = int.Parse(Console.ReadLine());

                // Выравнивание по ширине
                string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                string resultLine = "";
                List<string> lines = new List<string>();

                for (int i = 0; i < words.Length; i++)
                {
                    if (resultLine.Length + words[i].Length + 1 <= width)
                    {
                        resultLine += words[i] + " ";
                    }
                    else
                    {
                        lines.Add(resultLine.Trim());
                        resultLine = words[i] + " ";
                    }
                }
                if (!string.IsNullOrEmpty(resultLine))
                {
                    lines.Add(resultLine.Trim());
                }

                // Выравнивание каждой линии
                List<string> justifiedLines = new List<string>();
                for (int lineIndex = 0; lineIndex < lines.Count; lineIndex++)
                {
                    string line = lines[lineIndex];
                    if (line.Length < width && lineIndex != lines.Count - 1)
                    {
                        string[] lineWords = line.Split(' ');
                        int totalSpacesNeeded = width - line.Length;
                        int spaceSlots = lineWords.Length - 1;

                        if (spaceSlots > 0)
                        {
                            int baseSpaces = totalSpacesNeeded / spaceSlots;
                            int extraSpaces = totalSpacesNeeded % spaceSlots;

                            string justifiedLine = "";
                            for (int wordIndex = 0; wordIndex < lineWords.Length; wordIndex++)
                            {
                                justifiedLine += lineWords[wordIndex];
                                if (wordIndex < lineWords.Length - 1)
                                {
                                    justifiedLine += new string(' ', baseSpaces + 1);
                                    if (extraSpaces > 0)
                                    {
                                        justifiedLine += " ";
                                        extraSpaces--;
                                    }
                                }
                            }
                            justifiedLines.Add(justifiedLine);
                        }
                        else
                        {
                            justifiedLines.Add(line);
                        }
                    }
                    else
                    {
                        justifiedLines.Add(line);
                    }
                }

                Console.WriteLine("Выровненный текст:");
                foreach (string line in justifiedLines)
                {
                    Console.WriteLine(line);
                }
            }
        }
    }
}
