namespace AdventOfCode;

public class Day5
{
    public Day5() {}

    public void Run()
    {
        Console.WriteLine($"Task 1: {Task1(GetInput())}");
        Console.WriteLine($"Task 2: {Task2(GetInput())}");
    }

    public int Task1(string input)
    {
        var buttons = GetButtons(input);

        var allNumbers = new HashSet<int> { 0 };

        foreach (var press1 in buttons)
        {
            int value = 0;
            
            value = PerformOperation(press1, value);
            allNumbers.Add(value);

            foreach (var press2 in buttons)
            {
                var value2 = value;
                value2 = PerformOperation(press2, value2);
                allNumbers.Add(value2);

                foreach (var press3 in buttons)
                {
                    var value3 = value2;
                    value3 = PerformOperation(press3, value3);
                    allNumbers.Add(value3);
                }
            }
        }

        return allNumbers.Sum();
    }

    public int Task2(string input)
    {
        var buttons = GetButtons(input);
        var allNumbers = new HashSet<int> { 0 };
        var queue = new Queue<int>();
        queue.Enqueue(0);

        while (queue.Count > 0)
        {
            var number = queue.Dequeue();
            foreach (var button in buttons)
            {
                var newNumber = PerformOperation(button, number);
                if (newNumber < 10000 && allNumbers.Add(newNumber))
                {
                    queue.Enqueue(newNumber);
                }
            }
        }
        
        return allNumbers.Sum();
    }

    private int PerformOperation(Button button, int input)
    {
        return button.ButtonType switch
        {
            ButtonTypes.Append => PressAppend(input, button.A),
            ButtonTypes.Multiply => PressMultiply(input, button.A),
            ButtonTypes.Divide => PressDivide(input, button.A),
            ButtonTypes.Replace => PressReplace(input, button.A, button.B),
            ButtonTypes.Backspace => PressBackspace(input),
            ButtonTypes.Octal => PressOctal(input),
        };
    }

    public int PressAppend(int input, int valueToAppend)
    {
        var hold = input.ToString() +  valueToAppend.ToString();
        return Convert.ToInt32(hold);
    }

    public int PressMultiply(int input, int valueToMultiply)
    {
        return input * valueToMultiply;
    }

    public int PressDivide(int input, int valueToDivide)
    {
        return input / valueToDivide;
    }

    public int PressReplace(int input, int valueToReplace, int replacement)
    {
        var hold = input.ToString();
        var target = valueToReplace.ToString();
        var replace = replacement.ToString();
        return Convert.ToInt32(hold.Replace(target, replace));
    }

    public int PressBackspace(int input)
    {
        var hold = input.ToString();
        hold = hold.Remove(hold.Length - 1);
        if(string.IsNullOrEmpty(hold)) hold = "0";
        return Convert.ToInt32(hold);
    }

    public int PressOctal(int input)
    {
        var hold = input.ToString();
        return Convert.ToInt32(ConvertToOctal(hold));
    }
    
    // i dont understand what this means but i copied a w3s guide and it works?
    private string ConvertToOctal(string input)
    {
        int converted = 0;
        var place = 1;
        var num = Convert.ToInt32(input);

        for (var i = num; i > 0; i = i / 8)
        {
            converted = converted + (i % 8) * place;
            place *= 10;
            num /= 8;
        }
        return converted.ToString();
    }

    public List<Button> GetButtons(string input)
    {
        var buttons = new List<Button>();
        var inputs = input.Split(' ');
        foreach (var i in inputs)
        {
            var button =  new Button();
            var hold = i.Replace("[", string.Empty);
            hold = hold.Replace("]", string.Empty);

            switch (hold.ToLowerInvariant())
            {
                case "oct": button.ButtonType = ButtonTypes.Octal; buttons.Add(button);  continue;
                case "bksp" : button.ButtonType = ButtonTypes.Backspace; buttons.Add(button); continue;
                _: break;
            }

            if (hold.Contains("->"))
            {
                button.ButtonType = ButtonTypes.Replace;
                var values = hold.Split("->");
                button.A = Convert.ToInt32(values[0]);
                button.B = Convert.ToInt32(values[1]);
                buttons.Add(button);
                continue;
            }

            if (hold.Contains('*'))
            {
                button.ButtonType = ButtonTypes.Multiply;
                var value = hold.Replace("*", string.Empty).Trim();
                button.A = Convert.ToInt32(value);
                buttons.Add(button);
                continue;
            }

            if (hold.Contains('/'))
            {
                button.ButtonType = ButtonTypes.Divide;
                var value = hold.Replace("/", string.Empty).Trim();
                button.A = Convert.ToInt32(value);
                if (button.A == 0)
                {
                    throw new DivideByZeroException($"Invalid input: {buttons}");
                }
                buttons.Add(button);
                continue;
            }

            button.ButtonType = ButtonTypes.Append;
            button.A = Convert.ToInt32(hold);
            buttons.Add(button);
        }

        return buttons;
    }
    
    private string GetInput()
    {
        try
        {
            using StreamReader sr = new("Resources/Day 5/input.txt");
            return sr.ReadToEnd();
        }
        catch (Exception ex)
        {
            Console.WriteLine("OOOPS! you have to put the CD in your computer!");
            return string.Empty;
        }
    }
}

public record Button
{
    public ButtonTypes ButtonType { get; set; }

    public int A { get; set; } = -1;
    public int B { get; set; } = -1;

    public override string ToString()
    {
        return ButtonType switch
        {
            ButtonTypes.Append or ButtonTypes.Multiply or ButtonTypes.Divide =>
                $"Type: {ButtonType.ToString()}, A: {A}",
            ButtonTypes.Replace => $"Type: {ButtonType.ToString()}, A: {A}, B: {B}",
            _ => $"Type: {ButtonType.ToString()}"
        };
    }
}

public enum ButtonTypes
{
    Append,
    Multiply,
    Divide,
    Replace,
    Octal,
    Backspace
}