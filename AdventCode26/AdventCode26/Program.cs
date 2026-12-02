// See https://aka.ms/new-console-template for more information
public class Program
{

    public static void Main()
    {
        var lines = ReadFile();

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            Console.WriteLine($"Line: {line}");
        }

        Console.WriteLine($"Result: ");
        Console.ReadLine();
    }

    private static string[] ReadFile()
    {
        string text = System.IO.File.ReadAllText(@"./input.txt");
        return text.Split("\n");
    }
}

