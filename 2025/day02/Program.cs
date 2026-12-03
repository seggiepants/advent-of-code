using System.Text.RegularExpressions;

public class Program
{
    public static int Main()
    {
        using StreamReader sr = new("input.txt");
        string input = sr.ReadToEnd();
        Regex re = new(@"(?<start>\d+)-(?<end>\d+)");
        int countInvalid = 0;
        int countInvalid2 = 0;
        long sumInvalid = 0;
        long sumInvalid2 = 0;
        foreach (string? pair in (from string value in input.Split(',')
                                  where value != null && value.Trim().Length > 0
                                  select value))

        {
            if (pair == null)
                continue;
            Match m = re.Match(pair);
            if (m.Success)
            {
                if (!long.TryParse(m.Groups["start"].Value, out long start))
                    continue;
                if (!long.TryParse(m.Groups["end"].Value, out long end))
                    continue;
                //Console.WriteLine($"<{start}-{end}>");
                for (long value = start; value <= end; value++)
                {
                    if (IsInvalidId(value))
                    {
                        countInvalid++;
                        sumInvalid += value;
                        // Console.WriteLine($"{countInvalid}: {value}");
                    }
                    if (IsInvalidId2(value))
                    {
                        countInvalid2++;
                        sumInvalid2 += value;
                        // Console.WriteLine($"{countInvalid2}: {value}");
                    }
                }

            }
        }
        Console.WriteLine($"Part 1: {sumInvalid}");
        Console.WriteLine($"Part 2: {sumInvalid2}");
        return 0;
    }

    public static bool IsInvalidId(long id)
    {
        string value = id.ToString().Trim();
        if (value.Length < 2 || value.Length % 2 == 1)
            return false; // Can't repeat if not 2+ characters and an even number of characters.
        int half = value.Length / 2;
        return value.Substring(0, half).Equals(value.Substring(half, half));
    }
    
    public static bool IsInvalidId2(long id)
    {
        string value = id.ToString().Trim();
        if (value.Length < 2)
            return false; // Can't repeat if not 2+ characters.            

        int half = value.Length / 2;
        for (int patternLen = 1; patternLen <= half; patternLen++)
        {
            if (value.Length % patternLen != 0)
                continue;
            string pattern = value.Substring(0, patternLen);
            bool ok = true;
            for (int i = patternLen; i < value.Length - patternLen + 1; i+=patternLen)
            {
                if (!value.Substring(i, patternLen).Equals(pattern))
                {
                    ok = false;
                    break;
                }
            }
            if (ok)
                return true;
        }
        
        return false;
    }
}

