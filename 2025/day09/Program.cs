using System.Linq;

public class Program
{
    public static int Main()
    {
        const bool isSample = false;
        string fileName = isSample ? "sample_input.txt" : "input.txt";
        using StreamReader sr = new(fileName);
        string input = sr.ReadToEnd();
        string[] lines = input.Split('\n');  //(from line in input.Split('\n')
                                             //select line.Trim()).ToArray<string>();
        List<Tuple<long, long>> coordinates = ParseLines(lines);
        Console.WriteLine($"Part 1: {Part1(coordinates)}"); // 50
        Console.WriteLine($"Part 2: {Part2(coordinates)}");
        return 0;
    }
    
    public static List<Tuple<long, long>> ParseLines(string[] lines)
    {
        List<Tuple<long, long>> coordinates = new();

        foreach(string line in lines)
        {
            if (line.Length == 0)
                continue;
            int comma = line.IndexOf(',');
            if (comma < 0)
                continue;
            string[] parts = line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            if (parts.Length != 2)
                continue;

            if (!long.TryParse(parts[0], out long x))
                continue;

            if (!long.TryParse(parts[1], out long y))
                continue;

            coordinates.Add(new Tuple<long, long>(x, y));
        }

        return coordinates;
    }

    public static long Part1(List<Tuple<long, long>> coordinates)
    {
        long maxArea = 0;
        for(int y = 0; y < coordinates.Count; y++)
        {
            for(int x = y + 1; x < coordinates.Count; x++)
            {
                long dx = Math.Abs(coordinates[x].Item1 - coordinates[y].Item1) + 1;
                long dy = Math.Abs(coordinates[x].Item2 - coordinates[y].Item2) + 1;

                long area = dx * dy;
                if (area > maxArea)
                {
                    // Console.WriteLine($"{area}: ({coordinates[y].Item1}, {coordinates[y].Item2})-({coordinates[x].Item1}, {coordinates[x].Item2})");
                    maxArea = area;
                }
            }
        }
        return maxArea;
    }

    public static long Part2(List<Tuple<long, long>> coordinates)
    {
        long maxArea = 0;
        long[] xCoord = (from point in coordinates orderby point.Item1 select point.Item1).ToHashSet<long>().ToArray<long>();
        long[] yCoord = (from point in coordinates orderby point.Item2 select point.Item2).ToHashSet<long>().ToArray<long>();
        Dictionary<long, int> xLookup = (from pair in Enumerable.Index(xCoord) select new KeyValuePair<long, int>(pair.Item, pair.Index)).ToDictionary<long, int>();
        Dictionary<long, int> yLookup = (from pair in Enumerable.Index(yCoord) select new KeyValuePair<long, int>(pair.Item, pair.Index)).ToDictionary<long, int>();
        char[,] map = new char[xCoord.Count(), yCoord.Count()];

        // Clear the map
        for (int y = 0; y < yCoord.Count(); y++)
            for (int x = 0; x < xCoord.Count(); x++)
                map[x, y] = '.';

        // Coordinates
        foreach (Tuple<long, long> coordinate in coordinates)
        {
            int x = xLookup[coordinate.Item1];
            int y = yLookup[coordinate.Item2];
            map[x, y] = '#';
        }

        // Horizontal
        foreach (long oy in yCoord)
        {
            bool first = true;
            long priorX = 0;
            int y = yLookup[oy];
            foreach (Tuple<long, long> point in (from coordinate in coordinates where coordinate.Item2 == oy select coordinate))
            {
                if (!first)
                {
                    int x0 = Math.Min(xLookup[priorX], xLookup[point.Item1]);
                    int x1 = Math.Max(xLookup[priorX], xLookup[point.Item1]);
                    for (int x = x0 + 1; x < x1; x++)
                    {
                        map[x, y] = '-';
                    }
                }
                first = false;
                priorX = point.Item1;
            }
        }

        // Vertical
        foreach (long ox in xCoord)
        {
            bool first = true;
            long priorY = 0;
            int x = xLookup[ox];
            foreach (Tuple<long, long> point in (from coordinate in coordinates where coordinate.Item1 == ox select coordinate))
            {
                if (!first)
                {
                    int y0 = Math.Min(yLookup[priorY], yLookup[point.Item2]);
                    int y1 = Math.Max(yLookup[priorY], yLookup[point.Item2]);
                    for (int y = y0 + 1; y < y1; y++)
                    {
                        map[x, y] = '|';
                    }
                }
                first = false;
                priorY = point.Item2;
            }
        }

        // Fill
        for (int y = 0; y < yCoord.Count(); y++)
        {
            bool fill = false;
            char previous = ' ';
            for (int x = 0; x < xCoord.Count(); x++)
            {
                char c = map[x, y];
                if (!fill)
                {
                    if (c == '|' || c == '#')
                        fill = true;
                }
                else
                {
                    if (c == '-' && (y + 1) < yLookup.Count() && map[x, y + 1] == '.')
                    {
                        fill = true;
                        FloodFill(x, y + 1, xLookup.Count, yLookup.Count, map);
                        break;
                    }
                }
                previous = c;

            }
            if (fill)
                break;
        }

        // Print the map
        for (int y = 0; y < yCoord.Count(); y++)
        {
            for (int x = 0; x < xCoord.Count(); x++)
            {
                Console.Write(map[x, y]);
            }
            Console.WriteLine();
        }
        Console.WriteLine();

        for (int y = 0; y < coordinates.Count; y++)
        {
            for (int x = y + 1; x < coordinates.Count; x++)
            {
                if (!IsFilled(
                    xLookup[coordinates[y].Item1]
                    , yLookup[coordinates[y].Item2]
                    , xLookup[coordinates[x].Item1]
                    , yLookup[coordinates[x].Item2]
                    , map))
                    continue;
                long dx = Math.Abs(coordinates[x].Item1 - coordinates[y].Item1) + 1;
                long dy = Math.Abs(coordinates[x].Item2 - coordinates[y].Item2) + 1;

                long area = dx * dy;
                if (area > maxArea)
                {
                    // Console.WriteLine($"{area}: ({coordinates[y].Item1}, {coordinates[y].Item2})-({coordinates[x].Item1}, {coordinates[x].Item2})");
                    maxArea = area;
                }
            }
        }
        return maxArea;
    } 

    public static bool IsFilled(int x0, int y0, int x1, int y1, char[,] map)
    {
        int xMin = Math.Min(x0, x1);
        int xMax = Math.Max(x0, x1);
        int yMin = Math.Min(y0, y1);
        int yMax = Math.Max(y0, y1);
        for (int y = yMin; y <= yMax; y++)
        {
            for (int x = xMin; x <= xMax; x++)
            {
                if (map[x, y] == '.')
                    return false;
            }
        }
        return true;
    }

    public static void FloodFill(int x, int y, int w, int h, char[,] map)
    {
        Stack<Tuple<int, int>> pending = new();
        pending.Push(new Tuple<int, int>(x, y));
        while (pending.Count > 0)
        {
            Tuple<int, int> coord = pending.Pop();
            int x1 = coord.Item1;
            int y1 = coord.Item2;
            if (map[x1, y1] == '.')
            {
                map[x1, y1] = '@';
                if (x1 - 1 >= 0 && map[x1 - 1, y1] == '.')
                    pending.Push(new Tuple<int, int>(x1 - 1, y1));
                if (x1 + 1 < w && map[x1 + 1, y1] == '.')
                    pending.Push(new Tuple<int, int>(x1 + 1, y1));
                if (y1 - 1 >= 0 && map[x1, y1 - 1] == '.')
                    pending.Push(new Tuple<int, int>(x1, y1 - 1));
                if (y1 + 1 < w && map[x1, y1 + 1] == '.')
                    pending.Push(new Tuple<int, int>(x1, y1 + 1));
            }
        }
    }
}