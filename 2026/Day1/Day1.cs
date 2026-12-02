namespace Day1;

public static class Day1
{
    public static void Do()
    {
        var lines = File.ReadAllLines("input");
        Console.WriteLine(lines.Count());

        Dictionary<int, int> frequencies = new Dictionary<int, int>();

        foreach (var line in lines)
        {
            int value = int.Parse(line);
            if (frequencies.ContainsKey(value))
            {
                frequencies[value] = frequencies[value] + 1;
            }
            else
            {
                frequencies[value] = 1;
            }
        }

        var result = frequencies.OrderByDescending(x => x.Value)
                                .Take(3)
                                .Select(x => x.Key)
                                .Aggregate((agg, next) => agg * next);
        //part 1 ret
        Console.WriteLine(result);

        var result2 = frequencies.OrderBy(x => x.Value)
                                 .Take(3)
                                 .Select(x => x.Key)
                                 .Aggregate((agg, next) => agg * next);
        //part 2 ret
        Console.WriteLine(result2);
    }
}