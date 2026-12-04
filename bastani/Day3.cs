#!/usr/bin/env dotnet

using System.Numerics;

//How many squares does the map contain?
var inputProgram = File.ReadAllLines("./Day3Input.txt");
var width = inputProgram[0].Length;
var height = inputProgram.Length;
var gridArray = new bool[width, height];
var numberOfSquares = 0;

for (var i = 0; i < inputProgram.Length; i++)
{
	var line = inputProgram[i];
	for (var j = 0; j < line.Length; j++)
	{
		var isTree = line[j] == '#';
		gridArray[j, i] = isTree;
	}
}

//Part1

for (var x = 0; x < gridArray.GetLength(0); x++)
for (var y = 0; y < gridArray.GetLength(1); y++)
{
	var isTree = gridArray[x, y];
	if (!isTree)
		continue;

	for (int x2 = x + 1; x2 < gridArray.GetLength(0); x2++)
	{
		var isTreeAlso = gridArray[x2, y];
		if (!isTreeAlso)
			continue;

		var distance = x2 - x;
		var newY = y + distance;
		if (newY < height && gridArray[x, newY] && gridArray[x2, newY])
			numberOfSquares++;
	}
}

Console.WriteLine($"Number of Squares Part1: {numberOfSquares}");

//Part2
var numberOfSquares2 = 0;
var listOfSquares = new HashSet<SortedSet<Vector2>>(1000, EqualityComparer<SortedSet<Vector2>>
	.Create(
		(x,y) => x.SetEquals(y), 
		x => (int) x.Sum(x => x.X + x.Y)));

for (var y = 0; y < gridArray.GetLength(1); y++)
for (var x = 0; x < gridArray.GetLength(0); x++)
{
	var isTree = gridArray[x, y];
	if (!isTree)
		continue;

	for (int z = y * width + x + 1; z < gridArray.Length; z++)
	{
		var x2 = z % width;
		var y2 = z / width;
		var isTreeAlso = gridArray[x2, y2];
		if (!isTreeAlso)
			continue;

		var distanceX = x2 - x; //3
		var distanceY = y2 - y; //1

		var newX = x - distanceY;
		var newY = y + distanceX;

		if (newX < 0 || newX >= width || newY >= height || newY < 0)
			continue;

		var isNewTree = gridArray[newX, newY];
		if (!isNewTree)
			continue;

		var newX2 = newX + distanceX;
		var newY2 = newY + distanceY;

		if (newX2 < 0 || newX2 >= width || newY2 >= height || newY2 < 0)
			continue;

		var isNewTreeAlso = gridArray[newX2, newY2];
		if (isNewTreeAlso)
		{
			var sortedSet = new SortedSet<Vector2>(Comparer<Vector2>.Create((v1, v2) =>
			{
				var val1 = v1.Y * width + v1.X;
				var val2 = v2.Y * width + v2.X;
				return val1.CompareTo(val2);
			}))
			{
				new(x, y),
				new(x2, y2),
				new(newX, newY),
				new(newX2, newY2)
			};

			if (listOfSquares.Add(sortedSet))
			{
				Console.WriteLine($"{x},{y} {x2},{y2} {newX},{newY} {newX2},{newY2}");
				numberOfSquares2++;
			}
		}
	}
}

Console.WriteLine($"Number of Squares Part2: {numberOfSquares2}");