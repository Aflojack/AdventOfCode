using Day01;

namespace Day01Test;

[TestFixture]
public class DustyShedTest
{
    [Test]
    public void FirstPartTest()
    {
        string path = Path.Combine("inputs", "inputTest1.txt");
        string[] inputs = File.ReadAllLines(path);
        Assert.That(DustyShedSolution.FirstPart(inputs), Is.EqualTo(186276));
    }

    [Test]
    public void SecondPartTest()
    {
        string path = Path.Combine("inputs", "inputTest2.txt");
        string[] inputs = File.ReadAllLines(path);
        Assert.That(DustyShedSolution.SecondPart(inputs), Is.EqualTo(193050));
    }
}
