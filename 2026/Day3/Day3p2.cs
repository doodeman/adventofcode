namespace Day3;

public static class Day3p2
{
    public static void Do()
    {
        Console.WriteLine(CountSquares(Day3Shared.ReadInput("input6")));
        Console.WriteLine(CountSquares(Day3Shared.ReadInput("input7")));
        Console.WriteLine(CountSquares(Day3Shared.ReadInput("input8")));
        Console.WriteLine(CountSquares(Day3Shared.ReadInput("input5")));
    }

    public static int CountSquares(bool[,] map)
    {
        var trees = GetTrees(map);
        var counter = 0; 
        List<List<(int, int)>> found = new List<List<(int, int)>>();
        foreach (var tree in trees)
        {
            int x1 = tree.Item1;
            int y1 = tree.Item2;
            

            foreach (var tree2 in trees)
            {
                if (!(tree.Item1 == tree2.Item1 && tree.Item2 == tree2.Item2))
                {
                    int x2 = tree2.Item1;
                    int y2 = tree2.Item2;

                    int deltaX = -(x1 - x2); 
                    int deltaY = -(y1 - y2);

                    int x3 = x2 - deltaY; 
                    int y3 = y2 + deltaX;
                
                    int x4 = x3 - deltaX;
                    int y4 = y3 - deltaY;

                    //out of bounds check 
                    if (x3 < 0 || x3 > map.GetLength(0) - 1 ||
                        y3 < 0 || y3 > map.GetLength(1) - 1 ||
                        x4 < 0 || x4 > map.GetLength(0) - 1 ||
                        y4 < 0 || y4 > map.GetLength(1) - 1)
                    {
                        continue; 
                    }

                    if (map[y3, x3] && map[y4, x4])
                    {
                        //check if we already found this square
                        List<(int, int)> candidate = new List<(int, int)>();
                        candidate.Add((x1, y1));
                        candidate.Add((x2, y2));
                        candidate.Add((x3, y3));
                        candidate.Add((x4, y4));
                        if (!found.Any(f => IsIdenticalSquare(f, candidate)))
                        {
                            counter++;
                            found.Add(candidate);
                        }
                    }
                }
            }
        }
        return counter; 
    }

    public static bool IsIdenticalSquare(List<(int, int)> l1, List<(int, int)> l2)
    {
        return l1.All(i1 => l2.Any(i2 => i1.Item1 == i2.Item1 && i1.Item2 == i2.Item2));
    }
    
    public static List<(int, int)> GetTrees(bool[,] map)
    {
        List<(int, int)> ret = new List<(int, int)>(); 

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (map[y, x])
                {
                    ret.Add((x, y));
                }
            }
        }

        return ret; 
    }
}