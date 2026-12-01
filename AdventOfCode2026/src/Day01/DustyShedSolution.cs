namespace Day01;

public static class DustyShedSolution
{
    public static long FirstPart(string[] inputs)
    {
        Dictionary<string, int> occurrence = [];
        foreach (var input in inputs)
        {
            bool dictContains = occurrence.TryGetValue(input, out int value);
            occurrence[input] = dictContains ? value + 1 : 1;
        }
        var mostCommonMultiply = 1L;
        for (var i = 0; i < 3; i++)
        {
            var element = occurrence.MaxBy(element => element.Value);
            mostCommonMultiply *= long.Parse(element.Key);
            occurrence.Remove(element.Key);
        }
        return mostCommonMultiply;
    }

    public static long SecondPart(string[] inputs)
    {
        Dictionary<string, int> occurrence = [];
        foreach (var input in inputs)
        {
            bool dictContains = occurrence.TryGetValue(input, out int value);
            occurrence[input] = dictContains ? value + 1 : 1;
        }
        var leastCommonMultiply = 1L;
        for (var i = 0; i < 3; i++)
        {
            var element = occurrence.MinBy(element => element.Value);
            leastCommonMultiply *= long.Parse(element.Key);
            occurrence.Remove(element.Key);
        }
        return leastCommonMultiply;
    }
}
