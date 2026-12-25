// Проверки решения.
// Этот файл НЕ МЕНЯТЬ.

static class Checks
{
    public static void Run()
    {
        Check("ParseScore(\"95\")", Try(() => ScoreParser.ParseScore("95").ToString()), "95");
        Check("ParseScore(\" 0 \")", Try(() => ScoreParser.ParseScore(" 0 ").ToString()), "0");
        Check("ParseScore(\"100\")", Try(() => ScoreParser.ParseScore("100").ToString()), "100");
        Check("ParseScore(\"\"), не сдано", Try(() => ScoreParser.ParseScore("").ToString()), "0");
        Check("ParseScore(\"сто\")", Try(() => ScoreParser.ParseScore("сто").ToString()), "исключение: неверный балл: сто");
        Check("ParseScore(\"101\")", Try(() => ScoreParser.ParseScore("101").ToString()), "исключение: неверный балл: 101");
        Check("ParseScore(\"-5\")", Try(() => ScoreParser.ParseScore("-5").ToString()), "исключение: неверный балл: -5");

        Check("FormatRow(\"1;А, Б;100;95;90\")", Try(() => RowFormatter.FormatRow("1;А, Б;100;95;90")), "Команда 1 (А, Б): 95");
        Check("FormatRow(\"2;В, Г;90;;\")", Try(() => RowFormatter.FormatRow("2;В, Г;90;;")), "Команда 2 (В, Г): 30");
        Check("FormatRow(\"3;Д, Е;90;90;91\")", Try(() => RowFormatter.FormatRow("3;Д, Е;90;90;91")), "Команда 3 (Д, Е): 90");
        Check("FormatRow(\"3;Д, Е;90;91;91\")", Try(() => RowFormatter.FormatRow("3;Д, Е;90;91;91")), "Команда 3 (Д, Е): 91");
        Check("FormatRow(\"4;Ж, З;90;80\")", Try(() => RowFormatter.FormatRow("4;Ж, З;90;80")), "исключение: полей 4, а нужно 5");
        Check("FormatRow(\"5;И, К;90;x;80\")", Try(() => RowFormatter.FormatRow("5;И, К;90;x;80")), "исключение: неверный балл: x");

        string[] lines = { "1;А, Б;80;80;80", "2;В, Г;1000;0;0", "3;Д, Е;60;60;60" };
        Check("Build(вторая строка с ошибкой)", Try(() => string.Join(" / ", ReportFile.Build(lines))),
            "Команда 1 (А, Б): 80 / Строка 2: неверный балл: 1000 / Команда 3 (Д, Е): 60");

        string path = Path.Combine(Path.GetTempPath(), $"p43-{Guid.NewGuid()}.txt");
        bool saved = ReportFile.Save(path, new List<string> { "старое", "старое", "старое" }) && ReportFile.Save(path, new List<string> { "Қазақ", "два" });
        Check("Save два раза подряд", saved ? "true" : "false", "true");
        Check("в файле только новый отчёт", File.Exists(path) ? string.Join(" / ", File.ReadAllLines(path)) : "файла нет", "Қазақ / два");
        File.Delete(path);
        string noFolder = Path.Combine(Path.GetTempPath(), $"p43-{Guid.NewGuid()}", "report.txt");
        Check("Save(папки нет)", Try(() => ReportFile.Save(noFolder, new List<string> { "один" }) ? "true" : "false"), "false");
    }

    // Результат метода или текст исключения FormatException.
    static string Try(Func<string> action)
    {
        try { return action(); }
        catch (FormatException e) { return $"исключение: {e.Message}"; }
        catch (Exception e) { return $"другое исключение: {e.GetType().Name}"; }
    }

    static void Check(string what, string result, string expected)
    {
        string status = result == expected ? "OK" : "ОШИБКА";
        Console.WriteLine($"{what}: получено \"{result}\", ожидалось \"{expected}\" - {status}");
    }
}
