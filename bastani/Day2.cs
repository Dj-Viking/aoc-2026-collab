#!/usr/bin/env dotnet

//Starting at a red waypoint, what distance would the program cause the robot to travel?

var inputProgram = File.ReadAllText("./Day2Input.txt");
var locations = "roygbv";
var currentPosition = 0;
var distanceTraveled = 0;

foreach (var input in inputProgram)
{
	var position = locations.IndexOf(input);
	if (position > currentPosition)
	{
		distanceTraveled += position - currentPosition;
	}
	else
	{
		distanceTraveled += 6 - currentPosition + position;
	}
	currentPosition = position;
}
Console.WriteLine($"Result: {distanceTraveled}");

currentPosition = 0;
distanceTraveled = 0;
var dictionary = new Dictionary<char, int>();

foreach (var input in inputProgram)
{
	if (!dictionary.TryAdd(input, 1))
	{
		dictionary[input]++;
	}
}

for (var i = 0; i < inputProgram.Length; i++)
{
	var character = locations[currentPosition];
	if (dictionary.ContainsKey(character))
	{
		dictionary[character]--;
		distanceTraveled += 6;
		
		if (dictionary[character] == 0)
		{
			dictionary.Remove(character);
		}
		continue;
	}

	var newCharacter = dictionary.MaxBy(kvp =>
	{
		var position = locations.IndexOf(kvp.Key);
		return position > currentPosition 
			? position - currentPosition 
			: 6 - currentPosition + position;
	}).Key;
	
	var position = locations.IndexOf(newCharacter);
	if (position > currentPosition)
	{
		distanceTraveled += position - currentPosition;
	}
	else
	{
		distanceTraveled += 6 - currentPosition + position;
	}
	currentPosition = position;
}
Console.WriteLine($"Result: {distanceTraveled}");