// Запуск программы.
// Этот файл НЕ МЕНЯТЬ.

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Checks.Run();
        Console.WriteLine();
        Report.Print();
    }
}
