// Печать итогов после проверок.
// Этот файл НЕ МЕНЯТЬ.

static class Report
{
    public static void Print()
    {
        string[] lines = File.ReadAllLines(Path.Combine(AppContext.BaseDirectory, "data", "journal.csv"));
        const string path = "report.txt";

        if (!ReportFile.Save(path, ReportFile.Build(lines)))
        {
            Console.WriteLine("Отчёт не сохранён");
            return;
        }
        Console.WriteLine($"Отчёт сохранён в {path}:");
        foreach (string line in File.ReadAllLines(path))
            Console.WriteLine(line);
    }
}
