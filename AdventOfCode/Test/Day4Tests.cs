using NUnit.Framework;

namespace AdventOfCode.Tests.Day2;

public class Day4Tests
{
    Day4 day4;
    [SetUp]
    public void Setup()
    {
        day4 = new Day4();
    }

    [TestCase("rgbrgbrgbr\n?rv\no??v???y\n??bg?v??\n??b?????\n???\n", 16)]
    [TestCase("aaaaaa\n????\na?a?a???a", 3)]
    [TestCase("rrr", 1)]
    [TestCase("???", 1)]
    [TestCase("?rv",2)]
    [TestCase("rgbrgbrgbr", 3)]
    [TestCase("??bg?v??", 4)]
    [TestCase("o??v???y", 5)]
    [TestCase("roygbv", 6)]
    public void Day4_Task1_Works(string input, int expected)
    {
        var result = day4.CompleteTask(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("rro??\n?g\n?g???\n??r?????\n??g?\n??\nyy?v?o\n???v\nb?g??\n?y??v?or\n????r?o\n??\n?????\n?r??v?r\n", 16)]
    public void Day4_Task2_Works(string input, int expected)
    {
        var result = day4.CompleteTask(input, 2);
        Assert.That(result, Is.EqualTo(expected));
    }
}