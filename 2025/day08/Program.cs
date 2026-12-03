using System.Linq;

public class Point
{
    public long x { get; set; }
    public long y { get; set; }
    public long z { get; set; }
    public Point(long x, long y, long z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public double Distance(Point other)
    {
        double x0 = x, y0 = y, z0 = z;
        double x1 = other.x, y1 = other.y, z1 = other.z;

        return Math.Pow((x1 - x0), 2.0d) +
            Math.Pow((y1 - y0), 2.0d) +
            Math.Pow((z1 - z0), 2.0d);
    }

    public override bool Equals(object? other)
    {
        if (other is not Point p)
            return false;
        return Equals(p);
    }

    public bool Equals(Point other)
    {
        return x == other.x && y == other.y && z == other.z;
    }

    public override string ToString()
    {
        return $"({x}, {y}, {z})";
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(x, y, z);
    }
}

public class Pair
{
    public Point a { get; set; }
    public Point b { get; set; }

    public Pair(Point a, Point b)
    {
        this.a = a;
        this.b = b;
    }
    
    public bool Equals(Pair other)
    {
        return (a == other.a && b == other.b) ||
                (a == other.b && b == other.a);
    }

    public override string ToString()
    {
        return $"[{a}-{b}]";
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(a.x, a.y, a.z, b.x, b.y, b.z);
    }
}

public class Circut
{
    public List<Pair> pairs;

    public int JunctionBoxes
    {
        get
        {
            HashSet<Point> points = new();
            foreach(Pair p in pairs)
            {
                points.Add(p.a);
                points.Add(p.b);
            }
            return points.Count;
        }
    }

    public Circut()
    {
        pairs = new List<Pair>();
    }

    public void Add(Pair pair)
    {
        if (!Contains(pair))
            pairs.Add(pair);
    }

    public bool Contains(Pair pair)
    {
        return (from Pair p in pairs where p.Equals(pair) select 1).Any();
    }

    public bool Contains(Point point)
    {
        return (from Pair p in pairs where p.a.Equals(point) || p.b.Equals(point) select 1).Any();
    }
    public bool ConnectsTo(Pair pair)
    {
        return (from Pair p in pairs
                where !p.Equals(pair) && (p.a.Equals(pair.a) ||
                    p.b.Equals(pair.a) ||
                    p.a.Equals(pair.b) ||
                    p.b.Equals(pair.b))
                select 1).Any();
    }

    public bool ConnectsTo(Circut circut)
    {
        foreach (Pair p in pairs)
        {
            if (circut.ConnectsTo(p))
                return true;
        }
        return false;
    }

    public void Merge(Circut circut)
    {
        foreach (Pair pair in circut.pairs)
        {
            if (!Contains(pair))
                Add(pair);
        }
    }

    public override string ToString()
    {
        HashSet<Point> points = new();
        foreach(Pair p in pairs)
        {
            points.Add(p.a);
            points.Add(p.b);
        }

        return $"Junction Boxes: {points.Count} - {String.Join(',', points)}";
    }
}
public class Program
{
    public static int Main()
    {
        bool sample = false;
        string fileName = sample ? "sample_input.txt" : "input.txt";
        int maxConnections = sample ? 10 : 1000;
        using StreamReader sr = new(fileName);
        string input = sr.ReadToEnd();
        string[] lines = (from line in input.Split('\n')
                          select line.Trim()).ToArray<string>();

        Console.WriteLine($"Part 1: {Part1(lines, maxConnections)}");
        Console.WriteLine($"Part 2: {Part2(lines)}");
        return 0;
    }

    // 4624 - too low
    // 4913 - still too low
    // 75582 - correct
    public static long Part1(string[] lines, int maxConnections)
    {
        List<Circut> circuts = new();
        List<Point> points = new();
        IEnumerable<Tuple<double, Point, Point>> distances;

        foreach (string line in lines)
        {
            Point? point = ParsePoint(line);
            if (point != null)
                points.Add(point);
        }

        /*
        int pointIdx = 0;
        foreach (Point point in points)
        {
            pointIdx++;
            Console.WriteLine($"{pointIdx.ToString("00")}. {point}");
        }
        */
        if (points.Count < 2)
            return 1;

        distances = (from item in (from first in Enumerable.Index(points) 
                from second in Enumerable.Index(points) 
                where second.Index > first.Index
                select new Tuple<double, Point, Point>(first.Item.Distance(second.Item), first.Item, second.Item))
                orderby item.Item1 ascending
                select item);
        // Start with all points available.
        long available = points.Count;
        foreach (Tuple<double, Point, Point> distance in distances)
        {
            bool foundConnection = false;
            Pair current = new Pair(distance.Item2, distance.Item3);
            bool duplicate = HasPair(circuts, current);
            foreach (Circut circut in circuts)
            {
                if (circut.ConnectsTo(current))
                {
                    foundConnection = true;

                    circut.Add(current);
                    break;
                }
            }
            if (!foundConnection)
            {
                Circut c = new Circut();
                c.Add(current);
                circuts.Add(c);
            }

            // Merge circuts
            ///*
            int j = 0, i = 0;
            while (j < circuts.Count)
            {
                i = j + 1;
                while (i < circuts.Count)
                {
                    if (circuts[j].ConnectsTo(circuts[i]))
                    {
                        circuts[j].Merge(circuts[i]);
                        circuts.RemoveAt(i);
                    }
                    else
                    {
                        i++;
                    }
                }
                j++;
            }
            //*/

            // How many points are free/remaining.
            /*
            available = (from Point point in points
                         where !(from Circut circut in circuts
                                 where circut.Contains(point)
                                 select 1).Any()
                         select 1).Count();
            if (available <= 0)
                break;
            */
            //if (!duplicate)
                maxConnections--;
            if (maxConnections <= 0)
                break;
        }
        return (from Circut circut in circuts
                orderby circut.JunctionBoxes descending
                select circut.JunctionBoxes).Take(3).Aggregate(1, (a, b) => a * b);
    }

    public static long Part2(string[] lines)
    {
        List<Circut> circuts = new();
        List<Point> points = new();
        IEnumerable<Tuple<double, Point, Point>> distances;

        foreach (string line in lines)
        {
            Point? point = ParsePoint(line);
            if (point != null)
                points.Add(point);
        }

        /*
        int pointIdx = 0;
        foreach (Point point in points)
        {
            pointIdx++;
            Console.WriteLine($"{pointIdx.ToString("00")}. {point}");
        }
        */
        if (points.Count < 2)
            return 1;

        distances = (from item in (from first in Enumerable.Index(points)
                                   from second in Enumerable.Index(points)
                                   where second.Index > first.Index
                                   select new Tuple<double, Point, Point>(first.Item.Distance(second.Item), first.Item, second.Item))
                     orderby item.Item1 ascending
                     select item);
        // Start with all points available.
        long available = points.Count;
        Pair current = new Pair(new Point(0, 0, 0), new Point(0, 0, 0));
        foreach (Tuple<double, Point, Point> distance in distances)
        {
            bool foundConnection = false;
            current = new Pair(distance.Item2, distance.Item3);
            bool duplicate = HasPair(circuts, current);
            foreach (Circut circut in circuts)
            {
                if (circut.ConnectsTo(current))
                {
                    foundConnection = true;

                    circut.Add(current);
                    break;
                }
            }
            if (!foundConnection)
            {
                Circut c = new Circut();
                c.Add(current);
                circuts.Add(c);
            }

            // Merge circuts
            ///*
            int j = 0, i = 0;
            while (j < circuts.Count)
            {
                i = j + 1;
                while (i < circuts.Count)
                {
                    if (circuts[j].ConnectsTo(circuts[i]))
                    {
                        circuts[j].Merge(circuts[i]);
                        circuts.RemoveAt(i);
                    }
                    else
                    {
                        i++;
                    }
                }
                j++;
            }
            if (circuts.Count == 1)
            {
                if (!(from point in points
                      where !circuts[0].Contains(point)
                      select 1).Any())
                {
                    break;
                }
            }

        }
        MakeObj("output.obj", circuts[0]);
        return current.a.x * current.b.x;
    }

    public static void MakeObj(string fileName, Circut c)
    {
        HashSet<Point> points = new();
        foreach (Pair p in c.pairs)
        {
            points.Add(p.a);
            points.Add(p.b);
        }
        List<Point> unique = points.ToList<Point>();

        using (StreamWriter outputFile = new StreamWriter("output.obj"))
        {
            foreach (Point p in unique)
            {
                double x = p.x;
                double y = p.y;
                double z = p.z;
                x /= 1000.0;
                y /= 1000.0;
                z /= 1000.0;
                outputFile.WriteLine($"v {x} {y} {z} 1.0");
            }
            outputFile.WriteLine("");

            foreach (Pair p in c.pairs)
            {
                outputFile.WriteLine($"l {PointIndex(unique, p.a)} {PointIndex(unique, p.b)}");
            }
        }
    }
    
    public static int PointIndex(List<Point> points, Point p)
    {
        for (int i = 0; i < points.Count; i++)
            if (points[i].Equals(p))
                return i + 1;
        return 0;
    }

    public static Point? ParsePoint(string line)
    {
        if (line.Trim().Length == 0)
            return null;

        string[] parts = line.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (parts.Length != 3)
            return null;

        if (!long.TryParse(parts[0], out long x))
            return null;

        if (!long.TryParse(parts[1], out long y))
            return null;

        if (!long.TryParse(parts[2], out long z))
            return null;

        return new Point(x, y, z);
    }

    public static bool HasPair(List<Circut> circuts, Point a, Point b)
    {
        return HasPair(circuts, new Pair(a, b));        
    }

    public static bool HasPair(List<Circut> circuts, Pair p)
    {
        foreach (Circut circut in circuts)
        {
            foreach (Pair pair in circut.pairs)
            {
                if (pair == p)
                    return true;
            }
        }
        return false;
    }
}