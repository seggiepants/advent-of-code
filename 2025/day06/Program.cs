using System.Linq;

public class Program
{
    public static int Main()
    {
        // using StreamReader sr = new("sample_input.txt");
        using StreamReader sr = new("input.txt");
        string input = sr.ReadToEnd();
        string[] lines = input.Split('\n');  //(from line in input.Split('\n')
                          //select line.Trim()).ToArray<string>();

        Console.WriteLine($"Part 1: {Part1(lines)}");
        Console.WriteLine($"Part 2: {Part2(lines)}");
        return 0;
    }

    public static long Part1(string[] lines)
    {
        string operators = "+*";
        List<List<long>> problems = new();
        long total = 0;
        foreach(string line in lines)
        {
            string[] parts = line.Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            for(int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length == 0)
                    continue;

                bool isLong = long.TryParse(parts[i], out long value);
                if (isLong)
                {
                    while (problems.Count() <= i)
                        problems.Add(new List<long>());
                    problems[i].Add(value);
                }
                else
                {
                    bool isOperator = operators.Contains(parts[i]);
                    if (isOperator && problems.Count() >= i)
                    {
                        switch(parts[i])
                        {
                            case "+":
                                total += problems[i].Sum();
                                break;
                            case "*":
                                total += problems[i].Aggregate(1, (long accumulator, long current) => accumulator * current);
                                break;
                            default:
                                throw new Exception($"Operation \"{parts[i]}\" not a valid operation.");                            
                        }
                    }
                }
            }
        }
        return total;
    }

    public static long Part2(string[] lines)
    {
        string operators = "+*";
        List<long> current = new();
        int maxWidth = (from line in lines select line.Length).Max();
        string[] rows = (from line in lines
                         select line.PadRight(maxWidth)).ToArray<string>();
        long total = 0;

        for (int col = maxWidth - 1; col >= 0; col--)
        {
            char[] value = (from row in rows select row[col]).ToArray<char>();
            long columnValue = 0;
            bool hasDigits = false;
            bool operationPerformed = false;
            for (int i = 0; i < value.Count(); i++)
            {
                if (value[i] >= '0' && value[i] <= '9')
                {
                    // isDigit;
                    hasDigits = true;
                    columnValue *= 10;
                    columnValue += ((int)value[i] - (int)'0');
                }
                else if (operators.Contains(value[i]))
                {
                    operationPerformed = true;
                    current.Add(columnValue);
                    switch (value[i])
                    {
                        case '+':
                            total += current.Sum();
                            break;
                        case '*':
                            total += current.Aggregate(1, (long accumulator, long current) => accumulator * current);
                            break;
                        default:
                            throw new Exception($"Operation \"{value[i]}\" not a valid operation.");
                    }
                    current.Clear();
                }
            }
            if (hasDigits && !operationPerformed)
                current.Add(columnValue);
        }
        return total;
    }
}