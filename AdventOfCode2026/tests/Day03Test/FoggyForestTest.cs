using Day03;

namespace Day03Test;

public class FoggyForestTest
{
    [TestCase("inputTestOneSquares.txt", 1)]
    [TestCase("inputTestTwoSquares.txt", 2)]
    public void FirstPartTest1(string file, int expected)
    {
        var path = Path.Combine("inputs", file);
        var inputFile = File.ReadAllLines(path);
        var input = new List<string>();
        using (Assert.EnterMultipleScope())
        {
            foreach (var line in inputFile)
            {
                if (line.Trim() == "E")
                {
                    Assert.That(FoggyForestSolution.FirstPart([.. input]), Is.EqualTo(expected));
                    input.Clear();
                    continue;
                }
                input.Add(line);
            }
        }
    }

    [TestCase("inputTest5Squares.txt", 5)]
    [TestCase("inputTest30Squares.txt", 30)]
    public void FirstPartTest2(string file, int expected)
    {
        var path = Path.Combine("inputs", file);
        var inputFile = File.ReadAllLines(path);
        Assert.That(FoggyForestSolution.FirstPart(inputFile), Is.EqualTo(expected));
    }

    [TestCase("inputTestPartTwoOneSquares.txt", 1)]
    [TestCase("inputTestPartTwo6Squares.txt", 6)]
    public void SecondPartTest1(string file, int expected)
    {
        var path = Path.Combine("inputs", file);
        var inputFile = File.ReadAllLines(path);
        var input = new List<string>();
        using (Assert.EnterMultipleScope())
        {
            foreach (var line in inputFile)
            {
                if (line.Trim() == "E")
                {
                    Assert.That(FoggyForestSolution.SecondPart([.. input]), Is.EqualTo(expected));
                    input.Clear();
                    continue;
                }
                input.Add(line);
            }
        }
    }

    [TestCase("inputTestPartTwo5Squares.txt", 5)]
    [TestCase("inputTestPartTwo192Squares.txt", 196)]
    public void SecondPartTest2(string file, int expected)
    {
        var path = Path.Combine("inputs", file);
        var inputFile = File.ReadAllLines(path);
        Assert.That(FoggyForestSolution.SecondPart(inputFile), Is.EqualTo(expected));
    }
}
