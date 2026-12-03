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
        HashSet<int> beams = new();
        long splitCount = 0;
        foreach(string line in lines)
        {
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                switch(c)
                {
                    case 'S':
                        // Generate a single beam, start
                        beams.Add(i);
                        break;
                    case '^':
                        if (beams.Contains(i))
                        {
                            if (i - 1 >= 0)
                                beams.Add(i - 1);
                            if (i + 1 < line.Length)
                                beams.Add(i + 1);
                            beams.Remove(i);
                            splitCount++;
                        }
                        break;
                }
            }
        }


        return splitCount;
    }

    public static long Part2(string[] lines)
    {
        HashSet<int> beams = new();
        long timeLines = 0;
        Dictionary<Tuple<int, int>, long> memoizer = new();
        for (int j = 0;  j < lines.Count();  j++)
        {
            string line = lines[j];
            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];
                switch (c)
                {
                    case 'S':
                        // Generate a timeline
                        timeLines += Part2_Helper(lines, i, j, memoizer);
                        break;
                }
            }
        }
        return timeLines; // 40
    }
    
    private static long Part2_Helper(string[] lines, int column, int row, Dictionary<Tuple<int, int>, long> memoizer)
    {
        int y = row;
        Tuple<int, int> key = new(column, row);
        if (memoizer.ContainsKey(key))
            return memoizer[key];

        while (y < lines.Length)
        {
            if (lines[y].Trim().Length == 0)
            {
                y++;
                continue;
            }
            char c = lines[y][column];
            if (c == '^')
            {
                long leftCount = 0;
                long rightCount = 0;
                if (column - 1 >= 0)
                {
                    Tuple<int, int> leftKey = new(column - 1, y + 1);
                    if (memoizer.ContainsKey(leftKey))
                    {
                        leftCount = memoizer[leftKey];
                    }
                    else
                    {
                        leftCount = Part2_Helper(lines, column - 1, y + 1, memoizer);
                        if (!memoizer.ContainsKey(leftKey))
                            memoizer[leftKey] = leftCount;
                    }
                }

                if (column + 1 < lines[y].Length)
                {
                    Tuple<int, int> rightKey = new(column + 1, y + 1);
                    if (memoizer.ContainsKey(rightKey))
                        rightCount = memoizer[rightKey];
                    else
                    {
                        rightCount = Part2_Helper(lines, column + 1, y + 1, memoizer);
                        if (!memoizer.ContainsKey(rightKey))
                            memoizer[rightKey] = rightCount;
                    }
                }
                return leftCount + rightCount;
            }
            y++;
        }
        memoizer[key] = 1;
        return 1;
    }
}