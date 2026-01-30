//1
public void PrintLog(string title, string message)
{
    Console.WriteLine($"{title}: {message}");
}
public void LogError(string message)
{
    PrintLog("Error", message)
}
public void LogWarning(string message)
{
    PrintLog("Warning", message)
}
public void LogInfo(string message)
{
    PrintLog("Info", message)
}
//2
public static class DbConnection
{
    public void string ConnectionString = "Server=myServer;Database=myDb;User Id=myUser;Password=myPass;"
}
public class DatabaseService
{
    public void Connect()
    {
        string connectionString = DbConnection.ConnectionString;
        // Логика записи лога в базу данных
    }
}
public class LoggingService
{
    public void Log(string message)
    {
        string connectionString = DbConnection.ConnectionString;
        // Логика записи лога в базу данных
    }
}
//3

public void ProcessNumbers(int[] numbers)
{
    if (numbers == null || numbers.Length == 0)
    {
        return;
    }
    foreach (var number in numbers)
    {
        if (number > 0)
        {
            continue;
        }
        Console.WriteLine(number);
    } 
}
//4
public void PrintPositiveNumbers(int[] numbers)
{
    var positiveNumbers = numbers.Where(n => n > 0).OrderBy(n => n);

    foreach (var number in positiveNumbers)
    {
        Console.WriteLine(number);
    }
}
//5
public int Divide(int a, int b)
{
    if (b == 0)
    {
        return 0;
    }
    return a / b;
}
//6
public class User
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Address { get; set; } 
}
//7
public class FileReader
{
    public string ReadFile(string filePath)
    {
        return File.ReadAllText(filePath);
    }
}
//8
public class ReportGenerator
{
    public void GeneratePdfReport()
    {
        // Генерация PDF отчета
    } 
}