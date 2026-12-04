namespace AdventOfCode;

public class Day3
{

    public Day3()
    {
    }

    public void Run()
    {
        var input = GetInput();
        Console.WriteLine($"Task 1: {Task1(input)}");
    }
    
    public int Task1(string input)
    {
        var coordinates = GetCoordinates(input);

        var set = coordinates.ToHashSet();
        var answer = 0;
        foreach (var coord1 in coordinates)
        {
            foreach (var coord2 in coordinates)
            {
                var row0 = coord1.Row;
                var col0 = coord1.Col;
                var row1 = coord2.Row;
                var col1 = coord2.Col;

                if (row0 < row1 && col0 < col1 && (set.Contains((row0, col1))) && (set.Contains((row1, col0))) &&
                    row1 - row0 == col1 - col0)
                {
                    answer++;
                }
            }
        }
        return answer;
    }

    public List<(int Row, int Col)> GetCoordinates(string input)
    {
        var lines = input.TrimEnd().Split('\n');
        var rows = lines.Length;
        var columns = lines[0].Length;

        var points = new List<(int Row, int Col)>();

        for (var i = 0; i < rows; i++)
        {
            for (var j = 0; j < columns; j++)
            {
                if (lines[i][j] == '#')
                {
                    points.Add((i, j));
                }
            }
        }

        return points;
    }
    
    private string GetInput()
    {
        try
        {
            using StreamReader sr = new("resources/Day 3/input.txt");
            var hold = string.Empty;

            while (!sr.EndOfStream)
            {
                hold += sr.ReadLine().TrimEnd() + "\n";
            }
            return hold;
        }
        catch (Exception ex)
        {
            Console.WriteLine("OOOPS! you have to put the CD in your computer!");
            return string.Empty;
        }
    }
}