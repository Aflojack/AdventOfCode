namespace Day03;

public static class FoggyForestSolution
{
    public const char Tree = '#';

    public static int FirstPart(string[] input)
    {
        var treeList = new List<int[]>();
        for (var i = 0; i < input.Length; i++)
        {
            for (var j = 0; j < input[i].Length; j++)
            {
                if (input[i][j] == Tree)
                {
                    treeList.Add([i, j]);
                }
            }
        }
        var totalSquareCount = 0;
        foreach (var treeCoord in treeList)
        {
            var potentialX = treeList.FindAll(o => o[0] == treeCoord[0] && treeCoord[1] < o[1]);
            var potentialY = treeList.FindAll(o => o[1] == treeCoord[1] && treeCoord[0] < o[0]);
            for (var i = 0; i < potentialX.Count; i++)
            {
                for (var j = 0; j < potentialY.Count; j++)
                {
                    var distance = potentialX[i][1] - treeCoord[1];
                    if (distance == potentialY[j][0] - treeCoord[0] && input[potentialY[j][0]][potentialX[i][1]] == Tree)
                    {
                        totalSquareCount++;
                    }
                }
            }
        }
        return totalSquareCount;
    }

    public static int SecondPart(string[] input)
    {
        var treeList = new List<int[]>();
        for (var i = 0; i < input.Length; i++)
        {
            for (var j = 0; j < input[i].Length; j++)
            {
                if (input[i][j] == Tree)
                {
                    treeList.Add([i, j]);
                }
            }
        }
        var totalSquareCount = 0;
        for (var i = 0; i < treeList.Count; i++)
        {
            var treeCoord = treeList[i];
            for (var j = i + 1; j < treeList.Count; j++)
            {
                var secondCoord = treeList[j];
                var potential3X = treeCoord[0] - (secondCoord[1] - treeCoord[1]);
                var potential3Y = treeCoord[1] + (secondCoord[0] - treeCoord[0]);
                var potential4X = secondCoord[0] - (secondCoord[1] - treeCoord[1]);
                var potential4Y = secondCoord[1] + (secondCoord[0] - treeCoord[0]);

                if (!(potential3X > treeCoord[0] || (potential3X == treeCoord[0] && potential3Y > treeCoord[1]))
                 || !(potential4X > treeCoord[0] || (potential4X == treeCoord[0] && potential4Y > treeCoord[1])))
                {
                    continue;
                }

                if (potential3X >= 0 && potential3X < input.Length
                 && potential3Y >= 0 && potential3Y < input.Length
                 && input[potential3X][potential3Y] == Tree
                 && potential4X >= 0 && potential4X < input.Length
                 && potential4Y >= 0 && potential4Y < input.Length
                 && input[potential4X][potential4Y] == Tree)
                {
                    totalSquareCount++;
                }
            }
        }

        return totalSquareCount;
    }
}
