namespace AdventOfCode;

public static class Day1
{
    private static Dictionary<int, int>? GetInput()
    {
        // value, count
        // as items are added to the dictionary, the count should increment if it already exists
        // else, add new record
        var dict =  new Dictionary<int, int>();
        try
        {
            using StreamReader sr = new("Resources/Day 1/input_real.txt");
            while (!sr.EndOfStream)
            {
                var line = sr.ReadLine();
                if (!int.TryParse(line, out int number)) continue;
                if (!dict.TryAdd(number, 1))
                {
                    dict[number]++;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine("OOOPS! you forgot the disk!\n{0}", ex.Message);
            return null;
        }
        
        return dict;
    }

    private static IEnumerable<KeyValuePair<int, int>> GetOrderedList()
    {
        var dict = GetInput();
        
        return dict.OrderByDescending(entry => entry.Value).Select(entry => new KeyValuePair<int, int>(entry.Key, entry.Value));
    }

    private static int[] GetThree(IEnumerable<KeyValuePair<int, int>> values, bool top = true)
    {
        IEnumerable<KeyValuePair<int, int>> three;
        if (top)
        {
            three = values.Take(3);
        }
        else
        {
            three =  values.Take(^3..);
        }

        var threeDict = three.ToDictionary(entry => entry.Key, entry => entry.Value);
        return threeDict.Keys.ToArray();
    }

    private static int GetFinalValue(int[] values)
    {
        var init = 1;

        foreach (var item in values)
        {
            init *= item;
        }
        
        return init;
    }


    public static void Run()
    {
        var list = GetOrderedList();
        if (list is null) return;

        // Part 1:
        var topThree = GetThree(list, true);
        Console.WriteLine($"Day 1 task 1: {GetFinalValue(topThree)}");
        
        // Part 2:
        var bottomThree = GetThree(list, false);
        Console.WriteLine($"Day 1 task 2: {GetFinalValue(bottomThree)}");
    }
}