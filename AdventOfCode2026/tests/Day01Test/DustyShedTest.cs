using Day01;

namespace Day01Test;

[TestFixture]
public class DustyShedTest
{
    [Test]
    public void FirstPuzzleTest()
    {
        string path = Path.Combine("inputs","inputTest1.txt");
        string[] inputs = File.ReadAllLines(path);
        Assert.That(DustyShedSolution.FirstPart(inputs), Is.EqualTo(186276));
    }
}
