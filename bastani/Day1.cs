#!/usr/bin/env dotnet

//What do you get if you multiply together the three ID's which appear most often

var inputLine = File.ReadAllLines("./Day1Input.txt");
var inputCounter = new Dictionary<int, int>();
foreach (var input in inputLine)
{
	var inputNumber = int.Parse(input);
	if (!inputCounter.TryAdd(inputNumber, 1))
	{
		inputCounter[inputNumber]++;
	}
}

var topThree = inputCounter.OrderByDescending(x => x.Value).Take(3).Select(x => x.Key).ToArray();
var bottomThree = inputCounter.OrderBy(x => x.Value).Take(3).Select(x => x.Key).ToArray();

var result1 = topThree[0] * topThree[1] * topThree[2];
var result2 = bottomThree[0] * bottomThree[1] * bottomThree[2];

Console.WriteLine($"Result1: {result1}");

Console.WriteLine($"Result2 Values: {bottomThree[0]} * {bottomThree[1]} * {bottomThree[2]}");
Console.WriteLine($"Result2: {result2}");