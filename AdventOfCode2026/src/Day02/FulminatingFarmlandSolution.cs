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
}
