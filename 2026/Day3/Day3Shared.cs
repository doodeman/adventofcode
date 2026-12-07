namespace Day3;

public static class Day3Shared
{
    public static bool[,] ReadInput(string inputFile)
    {
        var lines = File.ReadAllLines(inputFile);
        var ret = new bool[lines.Length, lines[0].Length];
        for (int y = 0; y < lines.Length; y++)
        {
            for (int x = 0; x < lines[y].Length; x++)
            {
                ret[y,x] = lines[y][x] == '#';
            }
        }
        return ret;
    }
}