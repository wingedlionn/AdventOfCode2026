namespace AdventOfCode;

public class Day4
{
    public Day4() {}

    public void Run()
    {
        string input = GetInput();
        Console.WriteLine($"Task 1: {CompleteTask(input)}");
        Console.WriteLine($"Task 2: {CompleteTask(input, 2)}");
    }

    public int CompleteTask(string input, int TaskNum = 1)
    {
        var strings = new List<string>();
        if (TaskNum == 1)
        {
            strings = [..input.Split('\n')];
        }
        else
        {
            var newString = input.Replace("\n", string.Empty);
            strings.Add(newString);
        }
        
        var counter = 0;

        foreach (string str in strings)
        {
            var counts = GetCharacterCount(str);

            if (CheckForOne(counts))
            {
                counter++;
                continue;
            }

            for (var i = 2; i < str.Length + 1; i++)
            {
                if (CheckForN(str, i))
                {
                    counter += i;
                    break;
                }
            }
        }
        
        return counter;
    }

    private Dictionary<char, int> GetCharacterCount(string input)
    {
        Dictionary<char, int> counts = new();

        foreach (char c in input)
        {
            if (counts.TryAdd(c, 1)) continue;
            counts[c]++;
        }

        return counts;
    }

    private bool CheckForOne(Dictionary<char, int> counts)
    {
        return counts.Count == 1 || counts.Count == 2 && counts.ContainsKey('?');
    }

    private bool CheckForN(string input, int n)
    {
        var kvp = new Dictionary<int, List<char>>();
        var counter = 0;
        foreach (char c in input)
        {
            if (!kvp.TryAdd(counter, [c]))
            {
                kvp[counter].Add(c);
            }

            counter++;
            if (counter >= n) counter = 0;
        }

        foreach (var item in kvp)
        {
            var str = new string([..item.Value]);
            var count = GetCharacterCount(str);
            if  (!CheckForOne(count)) return false;
        }

        return true;
    }

    private string GetInput()
    {
        try
        {
            using StreamReader sr = new("resources/Day 4/input.txt");
            return sr.ReadToEnd();
        }
        catch (Exception ex)
        {
            Console.WriteLine("OOOPS! you have to put the CD in your computer!");
            return string.Empty;
        }
    }
}