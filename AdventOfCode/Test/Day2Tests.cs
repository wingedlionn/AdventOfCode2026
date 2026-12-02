using NUnit.Framework;
namespace AdventOfCode.Tests.Day2;

public class Day2Tests
{
    private AdventOfCode.Day2 _day2 { get; set; }
    [SetUp]
    public void SetUp()
    {
        _day2 = new AdventOfCode.Day2();
    }
    
    [TestCase("roygbv", 11)]
    [TestCase("vbgyor", 30)]
    [TestCase("vvvvvv", 35)]
    public void GetJourney_ReturnsCorrectDistance(string input, int expected)
    {
        var result = _day2.GetJourneyDistance(input);
        Assert.That(result, Is.EqualTo(expected));
    }

    [TestCase("rybryb", 32)]
    [TestCase("vrvbvg", 33)]
    [TestCase("groovyyoyo",55)]
    [TestCase("roygbvroygbvroygbv", 103)]
    public void Day2_WorksCorrectly(string input, int expected)
    {
        var result = _day2.Task2(input);
        Assert.That(result, Is.EqualTo(expected));
    }
}