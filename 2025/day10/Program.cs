using System.Collections.Frozen;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text.RegularExpressions;

public class Machine
{
    public string Indicators { get; set; }
    public List<List<int>> Switches { get; set; }
    public string Joltages{ get; set; }

    public Machine(string Indicators, string Switches, string Joltages)
    {
        this.Indicators = Indicators;
        this.Switches = new List<List<int>>();
        ParseSwitches(Switches);
        this.Joltages = Joltages;
    }

    public string EvalJoltages(int switchNum)
    {
        if (switchNum < 0 || switchNum >= Switches.Count)
            return Joltages;

        int[] jolts = (from string item in Joltages.Split(',') select int.Parse(item)).ToArray<int>();

        foreach(int index in Switches[switchNum])
        {
            jolts[index]++;
        }
        return string.Join(',',(from jolt in jolts select jolt.ToString().Trim()));
    }

    public string EvalSwitch(int switchNum)
    {
        if (switchNum < 0 || switchNum >= Switches.Count)
            return Indicators;

        char[] lights = Indicators.ToCharArray();
        foreach (int index in Switches[switchNum])
        {
            if (lights[index] == '.')
                lights[index] = '#';
            else if (lights[index] == '#')
                lights[index] = '.';
        }
        return new string(lights);
    }
    
    private void ParseSwitches(string switches)
    {
        Switches.Clear();
        List<int> current = new();
        string digit = "";
        foreach(char c in switches)
        {
            if (c == '(')
            {
                // start a group
                current = new();
            }
            else if (c == ')')
            {
                // finish a digit
                if (digit.Length > 0)
                {
                    if (int.TryParse(digit, out int ret))
                    {
                        current.Add(ret);
                    }
                    digit = "";
                }
                // finish a group
                if (current.Count > 0)
                    Switches.Add(current);
            }
            else if (c == ',')
            {
                // finish a digit
                if (digit.Length > 0)
                {
                    if (int.TryParse(digit, out int ret))
                    {
                        current.Add(ret);
                    }
                    digit = "";
                }
            }
            else if (c >= '0' && c <= '9')
            {
                // Add to a digit
                digit += c;
            }
        }

    }
}

public class Program
{
    public static int Main()
    {
        const bool isSample = false ;
        string fileName = isSample ? "sample_input.txt" : "input.txt";
        using StreamReader sr = new(fileName);
        string input = sr.ReadToEnd();
        string[] lines = input.Split('\n');  //(from line in input.Split('\n')
                                             //select line.Trim()).ToArray<string>();
        List<Machine> machines = ParseLines(lines);
        Console.WriteLine($"Part 1: {Part1(machines)}"); // 7
        Console.WriteLine($"Part 2: {Part2(machines)}");
        return 0;
    }

    public static List<Machine> ParseLines(string[] lines)
    {
        Regex re = new(@"\[(?<indicators>[\.#]+)\]\s+(?<wiring>(\(\d+(\,\d+)*\)\s)+)+\{(?<joltage>(\d+(\,\d+)*))\}");

        List<Machine> machines = new();

        foreach (string line in lines)
        {
            if (line.Length == 0)
                continue;

            Match m = re.Match(line);
            if (!m.Success)
                continue;

            if (!m.Groups.ContainsKey("indicators"))
                continue;
            string indicators = m.Groups["indicators"].Value;

            if (!m.Groups.ContainsKey("wiring"))
                continue;
            string switches = m.Groups["wiring"].Value;

            if (!m.Groups.ContainsKey("joltage"))
                continue;
            string joltages = m.Groups["joltage"].Value;

            machines.Add(new Machine(indicators, switches, joltages));
        }

        return machines;
    }

    private static bool IntListEqual(List<int> a, List<int> b)
    {
        if (a.Count != b.Count)
            return false;

        int maxCount = a.Count();
        for (int i = 0; i < maxCount; i++)
        {
            if (a[i] != b[i])
                return false;
        }

        return true;
    }

    public static bool IsTooBig(string current, string target)
    {
        int[] arCurrent = (from value in current.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) select int.Parse(value)).ToArray<int>();
        int[] arTarget = (from value in target.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) select int.Parse(value)).ToArray<int>();
        if (arCurrent.Count() != arTarget.Count())
            return true;
        for (int i = 0; i < arTarget.Count(); i++)
        {
            if (arCurrent[i] > arTarget[i])
                return true;
        }
        return false;
    }
    
    public static long Score(string current, string target)
    {
        int[] arCurrent = (from value in current.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) select int.Parse(value)).ToArray<int>();
        int[] arTarget = (from value in target.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries) select int.Parse(value)).ToArray<int>();
        if (arCurrent.Count() != arTarget.Count())
            return arTarget.Sum() * 10;
        long total = 0;
        for(int i = 0; i < arTarget.Count(); i++)
        {
            if (arCurrent[i] > arTarget[i])
                return arTarget.Sum() * 10;
            else
                total += (long)Math.Pow((double)(arTarget[i] - arCurrent[i]), 2.0);
        }
        return (long)Math.Sqrt(total);
    }

    public static long Part1(List<Machine> machines)
    {
        List<long> results = new();
        foreach (Machine machine in machines)
        {
            List<Tuple<string, long>> working = new();
            List<Tuple<string, long>> foundStates = new();
            string target = machine.Indicators;
            string blank = new string('.', machine.Indicators.Length);
            working.Add(new Tuple<string, long>(blank, 0));
            foundStates.Add(new Tuple<string, long>(blank, 0));
            while (working.Count > 0)
            {
                var found = (from pair in foundStates orderby pair.Item2 ascending where pair.Item1.Equals(target) select pair);
                if (found.Count() > 0)
                {
                    results.Add(found.First().Item2);
                    break;
                }
                // Pop the top.
                Tuple<string, long> current = working[0];
                working.RemoveAt(0);
                machine.Indicators = current.Item1;
                bool foundResult = false;
                for (int i = 0; i < machine.Switches.Count(); i++)
                {
                    string indicators = machine.EvalSwitch(i);
                    if (indicators == target)
                    {
                        results.Add(current.Item2 + 1); // found with one more switch clicked.
                        foundResult = true;
                        break;
                    }
                    else
                    {
                        // add to the queue && found set if not present;
                        bool alreadyFound = (from pair in foundStates where pair.Item1.Equals(indicators) select pair).Any();
                        if (!alreadyFound)
                        {
                            foundStates.Add(new Tuple<string, long>(indicators, current.Item2 + 1));
                        }

                        bool alreadyQueued = (from pair in working where pair.Item1.Equals(indicators) select pair).Any();
                        if (!alreadyQueued)
                        {
                            working.Add(new Tuple<string, long>(indicators, current.Item2 + 1));
                        }
                    }
                }
                if (foundResult)
                    break;
            }
        }
        return results.Sum();
    }

    public static long Part2(List<Machine> machines)
    {
        List<long> results = new();
        Parallel.ForEach(machines, new ParallelOptions { MaxDegreeOfParallelism = 4 }, machine =>
        //foreach(Machine machine in machines)
        {
            DateTime start = DateTime.Now; 
            PriorityQueue<string, long> working = new();
            Dictionary<string, long> foundStates = new();
            string target = machine.Joltages;
            string blank = string.Join(',', (from ch in machine.Indicators select "0"));

            working.Enqueue(blank, Score(blank, target));
            foundStates.Add(blank, 0);
            while (working.Count > 0)
            {
                /*
                var found = (from pair in foundStates orderby pair.Item2 ascending where pair.Item1 == target select pair);
                if (found.Count() > 0)
                {
                    results.Add(found.First().Item2);
                    break;
                }
                */
                // Priority Queue
                string current = working.Dequeue();
                machine.Joltages = current;
                bool foundResult = false;
                long steps = foundStates[current];
                for(int i = 0;  i < machine.Switches.Count(); i++)
                {
                    string jolts = machine.EvalJoltages(i);
                    if (jolts == target)
                    {
                        results.Add(steps + 1); // found with one more switch clicked.
                        DateTime stop = DateTime.Now;
                        Console.WriteLine($"{results.Count}: {steps + 1} => {jolts}\t{(stop - start).ToString("c")}");
                        foundResult = true;
                        break;
                    }
                    else if (!IsTooBig(jolts, target))
                    {
                        // add to the queue && found set if not present;
                        bool alreadyFound = foundStates.ContainsKey(jolts);
                        if (!alreadyFound)
                        {
                            foundStates.Add(jolts, foundStates[current] + 1);
                            working.Enqueue(jolts, Score(jolts, target));
                            /*if (foundStates.Count > 1000000)
                            {
                                // Drop all states < foundStates[current] / 2 
                                // unless in working queue
                                long maxValue = foundStates[current] / 2;
                                var QueueItems = (from item in working.UnorderedItems select item.Element).ToFrozenSet();
                                foundStates = (from item in foundStates where QueueItems.Contains(item.Key) || item.Value >= maxValue select item).ToDictionary();
                            }
                            */
                        }
                        else
                        {
                            if (foundStates[jolts] > steps + 1)
                            {
                                foundStates[jolts] = steps + 1;
                            }
                            //working.Enqueue(new Tuple<string, long>(jolts, current.Item2 + 1), Score(jolts, target));
                        }
                        /*
                        bool alreadyQueued = (from pair in working.UnorderedItems where pair.Element.Item1 == jolts select 1).Any();
                        if (!alreadyQueued)
                        {
                            working.Enqueue(new Tuple<string, long>(jolts, current.Item2 + 1), Score(jolts, target));
                        }
                        */
                    }
                }
                if (foundResult)
                {
                    GC.Collect();
                    break;
                }
            }
        } );
        return results.Sum();
    }
}