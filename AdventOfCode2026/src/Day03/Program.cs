using Day03;

var path = "inputPuzzle.txt";
var puzzleFile1 = File.ReadAllLines(path);

Console.WriteLine(FoggyForestSolution.FirstPart(puzzleFile1));
Console.WriteLine(FoggyForestSolution.SecondPart(puzzleFile1));