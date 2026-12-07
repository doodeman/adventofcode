namespace Day3;

public static class Day3
{
    public static void Do()
    {
        Console.WriteLine(CountSquares(ReadInput("input")));
        Console.WriteLine(CountSquares(ReadInput("input2")));
        Console.WriteLine(CountSquares(ReadInput("input3")));
        Console.WriteLine(CountSquares(ReadInput("input4")));
        Console.WriteLine(CountSquares(ReadInput("input5")));
    }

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

    public static int CountSquares(bool[,] map)
    {
        int squares = 0; 

        for (int y = 0; y < map.GetLength(0); y++)
        {
            for (int x = 0; x < map.GetLength(1); x++)
            {
                if (map[y, x])
                {
                    squares = squares + IsInSquare(map, x, y);
                }
            }
        }

        return squares; 
    }

    public static int IsInSquare(bool[,] map, int xPos, int yPos)
    {
        int count = 0;
        int i = 0;
        //Go diagonally down until we find another tree
        while (i + xPos < map.GetLength(0) && i + yPos < map.GetLength(1))
        {
            int y = yPos + i;
            int x = xPos + i; 
            if (map[y, x] && xPos != x && yPos != y)
            {
                //Diagonal partner found; We now have to check the other two corners directly above and to the left 
                if (map[y, xPos])
                {
                    if (map[yPos, x])
                    {
                        /*
                        Console.WriteLine("Square");
                        Console.WriteLine(xPos + "," + yPos);
                        Console.WriteLine(x + "," + y);
                        Console.WriteLine(x + "," + yPos);
                        Console.WriteLine(xPos + "," + y);
                        */  
                        count = count + 1; 
                    }
                }
            }

            i++;
        }

        return count; 
    }
}