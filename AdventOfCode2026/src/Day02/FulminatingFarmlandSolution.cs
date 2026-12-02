namespace Day02;

public static class FulminatingFarmlandSolution
{
    public static int FirstPart(string waypointPattern, string program)
    {
        var currentIndex = 0;
        var totalDistance = 0;
        for (var programIndex = 0; programIndex < program.Length; programIndex++)
        {
            var nextWaypoint = program[programIndex];
            var travelDistance = 0;
            while (true)
            {
                currentIndex++;
                travelDistance++;
                if (currentIndex >= waypointPattern.Length)
                {
                    currentIndex = 0;
                }

                if (nextWaypoint == waypointPattern[currentIndex])
                {
                    break;
                }
            }
            totalDistance += travelDistance;
        }
        return totalDistance;
    }

    public static int SecondPart(string waypointPattern, string program)
    {
        var instructionOccur = new Dictionary<char, int>();
        for (var i = 0; i < program.Length; i++)
        {
            bool contains = instructionOccur.TryGetValue(program[i], out int value);
            instructionOccur[program[i]] = contains ? value + 1 : 1;
        }
        var currentIndex = 0;
        var totalDistance = 0;
        while (instructionOccur.Count > 0)
        {
            var distances = new Dictionary<char, int>();
            var nextIndexes = new Dictionary<char, int>();
            foreach (var instruction in instructionOccur)
            {
                var nextWaypoint = instruction.Key;
                var nextIndex = currentIndex;
                var travelDistance = 0;
                while (true)
                {
                    nextIndex++;
                    travelDistance++;
                    if (nextIndex >= waypointPattern.Length)
                    {
                        nextIndex = 0;
                    }

                    if (nextWaypoint == waypointPattern[nextIndex])
                    {
                        break;
                    }
                }
                distances[nextWaypoint] = travelDistance;
                nextIndexes[nextWaypoint] = nextIndex;
            }
            var maxDistancePair = distances.MaxBy(element => element.Value);
            totalDistance += maxDistancePair.Value;
            currentIndex = nextIndexes[maxDistancePair.Key];
            var value = instructionOccur[maxDistancePair.Key];
            if(value == 1)
            {
                instructionOccur.Remove(maxDistancePair.Key);
                continue;
            }
            instructionOccur[maxDistancePair.Key] = value - 1;
        }
        return totalDistance;
    }
}
