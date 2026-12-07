namespace Day2;

public static class Day2
{
    public static void Do()
    {
        var lines = File.ReadAllLines("input");
        var input = lines.First();
        Console.WriteLine(GetTotalDist(input));
        Console.WriteLine(GetTotalDist(Optimize(input)));
    }

    public static string Optimize(string prog)
    {
        char currentLocation = 'r';
        string optimized = "";
        while (prog.Length > 0)
        {
            currentLocation = FindBest(prog, currentLocation);
            prog = prog.Remove(prog.IndexOf(currentLocation), 1); //remove the chosen symbol 
            optimized = optimized + currentLocation;
        }
        return optimized;
    }

    public static char FindBest(string prog, char currentLocation)
    {
        Dictionary<char, int> characterDistances = new Dictionary<char, int>();
        foreach (var c in prog.Distinct())
        {
            characterDistances.Add(c, GetDist(currentLocation, c));
        }
        var ret = characterDistances.OrderByDescending(x => x.Value)
                                 .Select(x => x.Key)
                                 .First();
        return ret; 
    }

    public static int GetTotalDist(string prog)
    {
        int dist = 0;
        char currentLocation = 'r';

        while (prog.Length > 0)
        {
            var target = prog[0];
            dist = dist + GetDist(currentLocation, target);
            currentLocation = target;
            prog = prog.Remove(0, 1);
        }
        return dist;
    }

    public static int GetDist(char currentLocation, char target)
    {
        int dist = 0;
        while (true)
        {
            currentLocation = GetNext(currentLocation);
            dist = dist + 1;
            if (currentLocation == target)
            {
                return dist;
            }
        }

    }

    private static char GetNext(char x)
    {
        return x switch
        {
            'r' => 'o',
            'o' => 'y',
            'y' => 'g',
            'g' => 'b',
            'b' => 'v',
            'v' => 'r',
            _ => throw new Exception("Invalid char " + x)
        };
    }
}
