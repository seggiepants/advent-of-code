using System.ComponentModel;
using System.Data;

public class Range
{
    public long begin { get; set; }
    public long end { get; set; }

    public Range(long begin, long end)
    {
        this.begin = begin;
        this.end = end;
    }

    public bool Intersects(Range other)
    {
        return ((begin >= other.begin && begin <= other.end) ||
                (end >= other.begin && end <= other.end) ||
                (other.begin >= begin && other.begin <= end) ||
                (other.end >= begin && other.end <= end));
    }

    public void Merge(Range other)
    {
        begin = Math.Min(begin, other.begin);
        end = Math.Max(end, other.end);
    }
}
public class Program
{
    public static int Main()
    {
        // using StreamReader sr = new("sample_input.txt");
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
        List<Tuple<long, long>> freshIngredients = new();
        bool emptyRow = false;
        long index = 0;
        while (!emptyRow)
        {
            string line = lines[index];
            index++;
            if (line.Trim().Length == 0)
            {
                emptyRow = true;
            }
            else
            {
                // Parse a range.
                string[] parts = line.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (parts.Length != 2)
                    throw new Exception("Range does not have two parts");
                if (!long.TryParse(parts[0], out long start))
                    throw new Exception($"Start of range is not a number \"{parts[0]}\"");
                if (!long.TryParse(parts[1], out long end))
                    throw new Exception($"End of range is not a number \"{parts[1]}\"");
                freshIngredients.Add(new Tuple<long, long>(start, end));
            }
        }
        if (freshIngredients.Count <= 0)
            throw new Exception("No fresh ingredients found.");
        long countFresh = 0;
        for (long i = index; i < lines.Length; i++)
        {
            string line = lines[i];
            if (line.Length == 0)
                continue;

            if (!long.TryParse(line, out long value))
                throw new Exception($"Line value is not a number \"{line}\"");

            foreach (Tuple<long, long> pair in freshIngredients)
            {
                if (value >= pair.Item1 && value <= pair.Item2)
                {
                    countFresh++;
                    break;
                }
            }
        }
        return countFresh;
    }

    // 342145521609151 - Too low
    // 346240317247002
    public static long Part2(string[] lines)
    {
        bool emptyRow = false;
        long index = 0;
        long total = 0;
        List<Range> freshIngredients = new();

        while (!emptyRow)
        {
            string line = lines[index];
            index++;
            if (line.Trim().Length == 0)
            {
                emptyRow = true;
            }
            else
            {
                // Parse a range.
                string[] parts = line.Split('-', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
                if (parts.Length != 2)
                    throw new Exception("Range does not have two parts");
                if (!long.TryParse(parts[0], out long start))
                    throw new Exception($"Start of range is not a number \"{parts[0]}\"");
                if (!long.TryParse(parts[1], out long end))
                    throw new Exception($"End of range is not a number \"{parts[1]}\"");

                freshIngredients.Add(new Range(start, end));
                MergeRanges(freshIngredients);
            }
        }
        
        return (from ingredient in freshIngredients
                select ingredient.end - ingredient.begin + 1).Sum();
    }

    public static void MergeRanges(List<Range> ranges)
    {
        bool hasMerged = false;
        do
        {
            int y = 0;
            hasMerged = false;
            while (y < ranges.Count)
            {
                Range current = ranges[y];
                int x = y + 1;
                while (x < ranges.Count)
                {
                    Range other = ranges[x];
                    if (current.Intersects(other))
                    {
                        current.Merge(other);
                        ranges.RemoveAt(x);
                        hasMerged = true;
                    }
                    else
                    {
                        x++;
                    }
                }
                y++;
            }

        } while (hasMerged);
    }
}