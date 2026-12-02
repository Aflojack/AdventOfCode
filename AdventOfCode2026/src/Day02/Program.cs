using Day02;

var pathProgram = "inputPuzzle.txt";
var inputProgram = File.ReadAllLines(pathProgram)[0];
var pathPattern = "pattern.txt";
var inputPattern = File.ReadAllLines(pathPattern)[0];

Console.WriteLine(FulminatingFarmlandSolution.FirstPart(inputPattern, inputProgram));
Console.WriteLine(FulminatingFarmlandSolution.SecondPart(inputPattern, inputProgram));