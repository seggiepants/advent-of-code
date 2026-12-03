using System.Linq;

public class Program
{
    public static int Main()
    {
        bool sample = false;
        string fileName = sample ? "sample_input.txt" : "input.txt";
        string[] lines = LoadFile(fileName);        
        Dictionary<string, string[]> rows = ParseLines(lines);
        Console.WriteLine($"Part 1: {Part1(rows)}");
        Console.WriteLine($"Part 2: {Part2(rows)}");
        return 0;
    }

    public static string[] LoadFile(string fileName)
    {
        using StreamReader sr = new(fileName);
        string input = sr.ReadToEnd();
        string[] lines = (from line in input.Split('\n')
                          select line.Trim()).ToArray<string>();
        return lines;
    }

    public static Dictionary<string, string[]> ParseLines(string[] lines)
    {
        Dictionary<string, string[]> ret = new();
        /*foreach (string line in lines)
        {
            if (line.Length == 0)
                continue;
            int colon = line.IndexOf(':');
            if (colon < 0)
                continue;

            string user = line.Substring(0, colon).Trim();
            string[] outputs = line.Substring(colon + 1).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            ret.Add(user, outputs);
        }*/
        return ret;
    }

    public static long Part1(Dictionary<string, string[]> rows)
    {
        return 0;
    }

    public static long Part2(Dictionary<string, string[]> rows)
    {
        return 0;
    }
    
}