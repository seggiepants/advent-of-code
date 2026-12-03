using System;
using System.Diagnostics;
using System.Text.RegularExpressions;

public class Program
{
    public static int Main()
    {
        using StreamReader sr = new("input.txt");
        string input = sr.ReadToEnd();
        string[] lines = input.Split('\n');
        Regex re = new Regex(@"(?<dir>L|R)(?<length>\d+)");
        int countZeros = 0;
        int crossesZero = 0;
        int position = 50;
        foreach (string line in lines)
        {
            int previous = position;
            Match m = re.Match(line);
            if (m.Success)
            {
                string dir = m.Groups["dir"].Value;
                if (int.TryParse(m.Groups["length"].Value, out int length))
                {
                    if (dir == "L")
                        position -= length;
                    else if (dir == "R")
                        position += length;
                    else
                        throw new Exception($"Invalid direction -- \"{dir}\".");

                    crossesZero += dial(previous, length, dir == "L" ? -1 : 1);
                    
                    if (position >= 100)
                    {
                        while (position >= 100)
                        {
                            position -= 100;
                        } 
                    }
                    else if (position < 0)
                    {
                        while (position < 0)
                        {
                            position += 100;
                        }
                    }

                    if (position == 0)
                    {
                        countZeros++;
                    }
                }
            }
        }
        Console.WriteLine($"Part 1: {countZeros}\n");
        Console.WriteLine($"Part 2: {crossesZero}\n");
        // 4759, 5765 is too low.
        // not 5574
        // 6139 is too high
        // 5782?
        return 0;
    }

    private static int dial(int start, int count, int step)
    {
        int zeros = 0;
        int value = start;
        for (int i = 0; i < count; i++)
        {
            value += step;
            if (value == 100)
                value = 0;
            else if (value == -1)
                value = 99;

            if (value == 0)
                zeros++;

        }
        return zeros;
    }
}