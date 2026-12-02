using Day02;

namespace Day02Test;

[TestFixture]
public class FulminatingFarmlandTest
{
    [TestCase("pattern.txt", "inputTest1.txt", 16)]
    [TestCase("pattern.txt", "inputTest2.txt", 11)]
    [TestCase("pattern.txt", "inputTest3.txt", 30)]
    [TestCase("pattern.txt", "inputTest4.txt", 35)]
    public void FirstPartTest(string patternFile, string programFile, int expected)
    {
        var pathProgram = Path.Combine("inputs", programFile);
        var inputProgram = File.ReadAllLines(pathProgram)[0];
        var pathPattern = Path.Combine("inputs", patternFile);
        var inputPattern = File.ReadAllLines(pathPattern)[0];
        Assert.That(FulminatingFarmlandSolution.FirstPart(inputPattern, inputProgram), Is.EqualTo(expected));
    }
}
