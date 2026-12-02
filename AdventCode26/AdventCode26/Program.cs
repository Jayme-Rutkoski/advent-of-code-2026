// See https://aka.ms/new-console-template for more information
public class Program
{

    public static void Main()
    {
        var lines = ReadFile();
        var resultDictionary = new Dictionary<int, int>();

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var value = int.Parse(line);
            if (!resultDictionary.TryGetValue(value, out int count))
            {
                resultDictionary[value] = 1;
            }
            else
            {
                resultDictionary[value] = count + 1;
            }
        }

        var sorted = resultDictionary.OrderByDescending(x => x.Value).ToArray();
        var result = 1;
        for (int i = 0; i < 3; i++)
        {
            result *= sorted[i].Key;
            Console.WriteLine($"Value: {sorted[i].Key}");
        }

        Console.WriteLine($"Result: {result}");
        Console.ReadLine();
    }

    private static string[] ReadFile()
    {
        string text = System.IO.File.ReadAllText(@"./input.txt");
        return text.Split("\n");
    }
}

