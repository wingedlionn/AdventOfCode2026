namespace AdventOfCode;

public class Day2
{
    private const string Sequence = "roygbv";
    private const char StartingValue = 'r';
    private char _currentLetter;
    private int _totalDistance;

    public Day2()
    {
        _totalDistance = 0;
        _currentLetter = StartingValue;
    }
    
    private string GetInput(string path)
    {
        try
        {
            using StreamReader sr =  new(path);
            return sr.ReadToEnd();
        }
        catch (Exception ex)
        {
            Console.WriteLine("OOOPS! you have to put the CD in your computer!");
            return string.Empty;
        }
    }

    private List<Day2Letters> ConvertInputToLetters(string input)
    {
        var list =  new List<Day2Letters>();

        foreach (var letter in input)
        {
            list.Add(Day2Helper.GetLetterValue(letter));
        }

        return list;
    }

    // returns [distance, currentIndex]
    public int[] TravelToInput(char input, char? startValue = null)
    {
        var startIndex = (int)Day2Helper.GetLetterValue(startValue ?? _currentLetter) + 1;

        var searching = true;
        var counter = 0;
        var endIndex = 0;
        while (searching)
        {
            for (var i = startIndex; i < Sequence.Length; i++)
            {
                counter++;
                if (Sequence[i] != input) continue;

                searching = false;
                endIndex = i;
                break;
            }

            if (searching) startIndex = 0;
            else return [counter, endIndex];
        }

        return [-1,-1];
    }

    public int GetJourneyDistance(string input)
    {
        foreach (var direction in input)
        {
            var result = TravelToInput(direction);
            _totalDistance += result[0];
            _currentLetter = Sequence[result[1]];
        }
        return _totalDistance;
    }

    public Day2Letters GetLongestJourney(char input, List<Day2Letters> options)
    {
        var distances = new Dictionary<Day2Letters, int>();

        foreach (var option in options)
        {
            var optionAsChar = option.ToString().ToCharArray()[0];
            var distance =  TravelToInput(optionAsChar, input)[0];
            distances.TryAdd(option, distance);
        }

        var topOption = distances.OrderByDescending(x => x.Value).Select(x => x.Key);
        return topOption.First();
    }

    // Task 2 - find longest possible combination
    private string OrderByDistance(List<Day2Letters> input)
    {
        // Will hold the reordered list once its made
        var reordered = new List<Day2Letters>();

        var dict = new Dictionary<Day2Letters, int>();

        // Convert input to dictionary
        foreach (var letter in input)
        {
            if (!dict.TryAdd(letter, 1))
            {
                dict[letter]++;
            }
        }

        var first = GetLongestJourney(StartingValue, [.. dict.Keys.Select(x => x)]);
        reordered.Add(first);
        dict[first]--;

        if (dict[first] == 0) dict.Remove(first);

        for (int i = 0; i < input.Count -1; i++)
        {
            var currentList = dict.Keys.Select(x => x).ToList();
            var startLetter = reordered.ElementAt(i).ToString();
            var next = GetLongestJourney(startLetter[0], currentList);
            
            reordered.Add(next);
            dict[next]--;
            if(dict[next] == 0) dict.Remove(next);
        }

        var newString = string.Empty;
        foreach (var letter in reordered)
        {
            newString += letter;
        }

        return newString;
    } 

    private void Task1()
    {
        var input = GetInput("resources/Day 2/input_real.txt");
        Console.WriteLine($"Task 1: {GetJourneyDistance(input)}");
    }

    public int Task2(string input)
    {
        var list =  ConvertInputToLetters(input); 
        // Order list by descending
        var newString = OrderByDistance(list);
        
        return GetJourneyDistance(newString);
    }
    
    public void Run()
    {
        var input = GetInput("resources/Day 2/input_real.txt");
        Console.WriteLine(Task2(input));
    }
}

public static class Day2Helper
{
    public static Day2Letters GetLetterValue(char input)
    {
        try
        {
            return Enum.Parse<Day2Letters>(input.ToString());
        }
        catch (Exception ex)
        {
            return Day2Letters.Invalid;
        }
    }
    
}

public enum Day2Letters
{
    r = 0,
    o = 1,
    y = 2,
    g = 3,
    b = 4,
    v = 5,
    Invalid = -1,
}
