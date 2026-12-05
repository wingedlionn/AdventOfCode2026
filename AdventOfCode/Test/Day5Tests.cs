using NUnit.Framework;

namespace AdventOfCode.Tests.Day2;

public class Day5Tests
{
    Day5 day5;

    const string Input = "[9] [*9] [/2] [1->9] [oct] [bksp]";
    private List<Button> TestButtons =
    [
        new()
        {
            ButtonType = ButtonTypes.Append,
            A = 9,
            B = -1,
        },
        new()
        {
            ButtonType = ButtonTypes.Multiply,
            A = 9,
            B = -1,
        },
        new()
        {
            ButtonType = ButtonTypes.Divide,
            A = 2,
            B = -1
        },
        new()
        {
            ButtonType = ButtonTypes.Replace,
            A = 1,
            B = 9,
        },
        new()
        {
            ButtonType = ButtonTypes.Octal,
            A = -1,
            B = -1,
        },
        new()
        {
            ButtonType = ButtonTypes.Backspace,
            A = -1,
            B = -1,
        },
    ];

    [SetUp]
    public void Setup()
    {
        day5 = new Day5();
    }

    [TestCase(Input, 4268)]
    public void Day5_Task1_Works(string input, int expected)
    {
        var result = day5.Task1(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(Input, 35332647)]
    public void Day5_Task2_Works(string input, int expected)
    {
        var result = day5.Task2(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    public void Day5_Input_MapsCorrectly()
    {
        var result = day5.GetButtons(Input);
        Assert.That(TestButtons, Is.EquivalentTo(result));
    }

    [TestCase(123, 173)]
    [TestCase(173, 255)]
    public void Day5_Octal_Works(int input, int expected)
    {
        var result = day5.PressOctal(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase(118,7, 16)]
    [TestCase(16, 7, 2)]
    public void Day5_Divide_Works(int input, int value, int expected)
    {
        var result = day5.PressDivide(input, value);
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase(0,11, 0)]
    [TestCase(123, 11, 1353)]
    public void Day5_Multiply_Works(int input, int value, int expected)
    {
        var result = day5.PressMultiply(input, value);
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase(0,3, 3)]
    [TestCase(3, 3, 33)]
    public void Day5_Append_Works(int input, int value, int expected)
    {
        var result = day5.PressAppend(input, value);
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase(101,1, 8, 808)]
    [TestCase(0, 0, 8, 8)]
    public void Day5_Replace_Works(int input, int target, int replacement, int expected)
    {
        var result = day5.PressReplace(input, target, replacement);
        Assert.That(result, Is.EqualTo(expected));
    }
    
    [TestCase(26, 2)]
    [TestCase(2, 0)]
    public void Day5_Backspace_Works(int input, int expected)
    {
        var result = day5.PressBackspace(input);
        Assert.That(result, Is.EqualTo(expected));
    }
}
