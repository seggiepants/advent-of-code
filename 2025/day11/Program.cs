using System.Linq;
using System.Linq.Expressions;

public class Program
{
    public static int Main()
    {
        bool sample = false;
        string fileName = sample ? "sample_input.txt" : "input.txt";
        string[] lines = LoadFile(fileName);        
        Dictionary<string, string[]> rows = ParseLines(lines);
        Console.WriteLine($"Part 1: {Part1(rows)}");

        fileName = sample ? "sample_input_2.txt" : "input.txt";
        lines = LoadFile(fileName);        
        rows = ParseLines(lines);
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
        foreach (string line in lines)
        {
            if (line.Length == 0)
                continue;
            int colon = line.IndexOf(':');
            if (colon < 0)
                continue;

            string user = line.Substring(0, colon).Trim();
            string[] outputs = line.Substring(colon + 1).Split(' ', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
            ret.Add(user, outputs);
        }
        return ret;
    }

    public static long Part1(Dictionary<string, string[]> rows)
    {
        return Part1_Helper(rows, "you", "out", "|you|");
    }

    public static long Part1_Helper(Dictionary<string, string[]> rows, string user, string target, string path)
    {
        long ret = 0;
        if (user == target)
            return 1;
        var candidates = (from value in rows[user] where path.IndexOf($"|{value}|") < 0 select value);
        if (candidates != null && candidates.Count() > 0)
        {
            foreach (string value in candidates)
            {
                if (value == target)
                    ret++;
                else
                    ret += Part1_Helper(rows, value, target, $"{path}{value}|");
            }
        }
        return ret;
    }

    public static string MakePath(string a, string b, string c)
    {
        return a + b.Substring(5) + c.Substring(5);
    }


    public static bool IsValidPath(string path)
    {
        string[] parts = path.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        HashSet<string> uniqueParts = new(parts);
    
        return parts.Length == uniqueParts.Count();
    }

    public static ulong Part2(Dictionary<string, string[]> rows)
    {
        int[] sections = { 1, 2 };
        
        HashSet<string> svr_dac = new();
        HashSet<string> dac_fft = new();
        HashSet<string> fft_out = new();
        HashSet<string> svr_fft = new();
        HashSet<string> fft_dac = new();
        HashSet<string> dac_out = new();
        
        ulong count = 0;
        Parallel.ForEach(sections, section =>
        {
            if (section == 1)
            {
                // svr -> dac -> fft -> out
                svr_dac = Part2_Helper(rows, "svr", "dac", "fft|out", "|svr|", new Dictionary<string, HashSet<string>>()).ToHashSet();
                Console.WriteLine($"srv_dac => {svr_dac.Count}");

                if (svr_dac.Count > 0)
                    dac_fft = Part2_Helper(rows, "dac", "fft", "srv|out", "|dac|", new Dictionary<string, HashSet<string>>()).ToHashSet();
                Console.WriteLine($"dac_fft => {dac_fft.Count}");

                if (dac_fft.Count > 0)
                    fft_out = Part2_Helper(rows, "fft", "out", "srv|dac", "|fft|", new Dictionary<string, HashSet<string>>()).ToHashSet();
                Console.WriteLine($"fft_out => {fft_out.Count}");

                count += (ulong) svr_dac.Count * (ulong) dac_fft.Count * (ulong) fft_out.Count;
                svr_dac.Clear();
                dac_fft.Clear();
                fft_out.Clear();
                GC.Collect();
            }
            else if (section == 2)
            {
                svr_fft = Part2_Helper(rows, "svr", "fft", "dac|out", "|svr|", new Dictionary<string, HashSet<string>>()).ToHashSet();
                Console.WriteLine($"srv_fft => {svr_fft.Count}");

                if (svr_fft.Count > 0)
                    fft_dac = Part2_Helper(rows, "fft", "dac", "srv|out", "|fft|", new Dictionary<string, HashSet<string>>()).ToHashSet();
                Console.WriteLine($"fft_dac => {fft_dac.Count}");

                if (fft_dac.Count > 0)
                    dac_out = Part2_Helper(rows, "dac", "out", "srv|fft", "|dac|", new Dictionary<string, HashSet<string>>()).ToHashSet();
                Console.WriteLine($"dac_out => {dac_out.Count}");

                count += (ulong)svr_fft.Count * (ulong)fft_dac.Count * (ulong)dac_out.Count;
                svr_fft.Clear();
                fft_dac.Clear();
                dac_out.Clear();
                GC.Collect();
            }
        });                
        
        return count;
    }
    
    public static IEnumerable<string> Part2_Helper(Dictionary<string, string[]> rows, string user, string target, string stop, string path, Dictionary<string, HashSet<string>> memoize)
    {
        string[] stopStates = stop.Split('|', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        if (!stop.Contains(user))
        {
            if (user == target)
            {
                yield return path;
            }
            else
            {
                var candidates = (from value in rows[user] where path.IndexOf($"|{value}|") < 0 && !stopStates.Contains(value) select value).ToHashSet();
                if (candidates != null && candidates.Count() > 0)
                {
                    foreach(string value in candidates)
                    {
                        HashSet<string> outputPaths;
                        string key = $"{value}|{target}";
                        string prefix = path.Substring(0, path.Length - 1);
                        if (memoize.ContainsKey(key))
                            outputPaths = memoize[key];
                        else
                        {
                            outputPaths = Part2_Helper(rows, value, target, stop, $"|{value}|", memoize).ToHashSet();
                            memoize[key] = outputPaths;
                        }
                        outputPaths = (from outputPath in outputPaths select prefix + outputPath).ToHashSet();
                        foreach(string outputPath in outputPaths)
                        {
                            if (outputPath.Length > 0 && IsValidPath(outputPath))
                                // Console.WriteLine(outputPath);
                                yield return outputPath;
                        }
                    }                    
                }

            }
        }
    }
}