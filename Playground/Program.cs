using Mapster;

var hashSetOfInts = new HashSet<int> { 1, 2, 3 };
var listOfInts = hashSetOfInts.Adapt<List<float>>();

int i = 1;
string ii = i.Adapt<string>();

listOfInts.Add(1);

var hashSetOfIntsMapped = hashSetOfInts.Adapt<HashSet<int>>();

Console.WriteLine(listOfInts.Count);
