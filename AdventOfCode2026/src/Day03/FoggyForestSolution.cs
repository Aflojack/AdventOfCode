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
}
