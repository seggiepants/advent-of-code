using System.Data;
using System.Security.Cryptography;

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

    public static int Neighbors(char[][] rows, int x, int y, string occupied = "@")
    {
        int countNeighbors = 0;
        if (occupied.Contains(rows[y][x]))
        {
            for (int j = y - 1; j <= y + 1; j++)
            {
                if (j < 0 || j >= rows.Count())
                    continue;
                for (int i = x - 1; i <= x + 1; i++)
                {
                    if (i < 0 || i >= rows[j].Count())
                        continue;

                    if (occupied.Contains(rows[j][i]) && (i != x || j != y))
                        countNeighbors++;
                }
            }
        }
        return countNeighbors;
    }

    public static long Part1(string[] lines)
    {
        const string ROLL = "@";
        const int ROLL_CUTOFF = 4;
        int countAccessible = 0;

        char[][] map = [.. (from row in lines
                 select (from ch in row
                         select ch).ToArray<char>())];

        for (int y = 0; y < map.Count(); y++)
        {
            for (int x = 0; x < map[y].Count(); x++)
            {
                if (ROLL.Contains(map[y][x]))
                {
                    if (Neighbors(map, x, y, ROLL) < ROLL_CUTOFF)
                        countAccessible++;
                }

            }
        }
        return countAccessible;
    }

    public static long Part2(string[] lines)
    {
        const char REMOVE = 'x';
        const char EMPTY = '.';
        const string ROLL = "@x";
        const int ROLL_CUTOFF = 4;
        long totalRemoved = 0;

        char[][] map = [.. (from row in lines
                 select (from ch in row
                         select ch).ToArray<char>())];
        int countRemoved = 0;
        do
        {
            for (int y = 0; y < map.Count(); y++)
            {
                for (int x = 0; x < map[y].Length; x++)
                {
                    if (ROLL.Contains(map[y][x]))
                    {
                        if (Neighbors(map, x, y, ROLL) < ROLL_CUTOFF)
                            map[y][x] = REMOVE;
                    }

                }
            }
            countRemoved = 0;
            for (int y = 0; y < map.Length; y++)
            {
                for (int x = 0; x < map[y].Length; x++)
                {
                    if (map[y][x] == REMOVE)
                    {
                        map[y][x] = EMPTY;
                        countRemoved++;
                    }
                }
            }
            totalRemoved += countRemoved;
        } while (countRemoved > 0);
        return totalRemoved;
    }
}