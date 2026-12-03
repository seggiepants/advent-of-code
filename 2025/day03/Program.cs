public class Program
{
    public static int Main()
    {
        //using StreamReader sr = new("sample_input.txt");
        using StreamReader sr = new("input.txt");
        string input = sr.ReadToEnd();
        string[] lines = (from line in input.Split('\n')
                          select line.Trim()).ToArray<string>();
        
        Console.WriteLine($"Part 1: {Part1(lines)}");
        Console.WriteLine($"Part 2: {Part2(lines)}");
        return 0;
    }

    public static long Part1(string[] lines)
    {
        long totalJolts = 0;
        foreach (string line in lines)
        {
            if (line.Length == 0)
                continue;
            long maxJolts = 0;
            for (int i = 0; i < line.Length - 1; i++)
            {
                int digit1 = (char)line[i] - (int)'0';
                for (int j = i + 1; j < line.Length; j++)
                {
                    int digit2 = (char)line[j] - (int)'0';
                    long value = (digit1 * 10) + digit2;
                    if (value > maxJolts)
                        maxJolts = value;
                }
            }
            // Console.WriteLine(maxJolts);
            totalJolts += maxJolts;
        }
        return totalJolts;
    }

    public static long Part2(string[] lines)
    {
        const int NUM_CHARS = 12;
        long totalJolts = 0;
        foreach (string line in lines)
        {
            if (line.Length == 0)
                continue;
            long maxJolts = 0;
            for (int i = 0; i < line.Length - NUM_CHARS; i++)
            {
                string digits = line.Substring(i, NUM_CHARS);
                if (!long.TryParse(digits, out long currentJolts))
                {
                    throw new Exception($"Not a number {digits}.");
                }
                //char minChar = digits.Min<char>();
                IEnumerable<int> indexes = (from pair in digits.Index()
                                            where pair.Index != digits.Length - 1 && pair.Item < digits[pair.Index + 1]
                                            select pair.Index
                );
                char minChar = '0';
                int minIndex = 0;
                bool collapse = false;
                if (indexes.Count() > 0)
                {
                    minIndex = indexes.First();
                    minChar = digits[minIndex];
                    collapse = true;
                }
                else
                {
                    minChar = digits.Min();
                    minIndex = digits.IndexOf(minChar);
                }
                    for (int j = i + NUM_CHARS; j < line.Length; j++)
                    {
                        char current = line[j];
                        if (current >= minChar || collapse)
                        {
                            digits = minIndex == 0 ? digits.Substring(1) + current : digits.Substring(0, minIndex) + digits.Substring(minIndex + 1) + current;
                        //minChar = digits.Min<char>();
                        //minIndex = digits.IndexOf(minChar);
                        indexes = (from pair in digits.Index()
                                   where pair.Index != digits.Length - 1 && pair.Item < digits[pair.Index + 1]
                                   select pair.Index
                        );
                        collapse = false;
                        if (indexes.Count() > 0)
                        {
                            minIndex = indexes.First();
                            minChar = digits[minIndex];
                            collapse = true;
                        }
                        else
                        {
                            minChar = digits.Min();
                            minIndex = digits.IndexOf(minChar);
                        }
                        if (!long.TryParse(digits, out currentJolts))
                        {
                            throw new Exception($"Not a number {digits}.");
                        }
                    }
                }
                if (currentJolts > maxJolts)
                    maxJolts = currentJolts;
            }
            // Console.WriteLine(maxJolts);
            totalJolts += maxJolts;
        }
        return totalJolts;
        // 166934484094963 is too low.
        // 167798126359399 also too low.
        // 168627047606506
    }
}