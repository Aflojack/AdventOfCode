using Day01;

string path = "inputPuzzle.txt";
string[] inputs = File.ReadAllLines(path);

Console.WriteLine(DustyShedSolution.FirstPart(inputs));
Console.WriteLine(DustyShedSolution.SecondPart(inputs));