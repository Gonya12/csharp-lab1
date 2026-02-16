using static System.Console;

WriteLine("Name: Gonzalo Leon");
WriteLine("Version: {0}", Environment.Version.ToString());

#region Working with single-dimensional arrays

string[] names;

// Allocate memory for seven strings in an array.
names = new string[7];

names[0] = "Jacob";
names[1] = "Ivan";
names[2] = "Eduard";
names[3] = "Mike";
names[4] = "Sam";
names[5] = "Jay";
names[6] = "Rick";

// Alternative syntax for creating and initializing an array.
string[] names2 = { "Jacob", "Ivan", "Eduard", "Mike", "Sam", "Jay", "Rick" };

for (int i = 0; i < names2.Length; i++)
{
    WriteLine($"{names2[i]} is at position {i}.");
}

#endregion


#region Working with multi-dimensional arrays

string[,] grid1 =
{
  { "Python", "C#", "Java", "Go" },
  { "Kean", "Rutgers", "NJIT", "MIT" },
  { "RTX 4090", "Ryzen 9", "SSD", "16GB RAM" }
};

WriteLine($"1st dimension, lower bound: {grid1.GetLowerBound(0)}");
WriteLine($"1st dimension, upper bound: {grid1.GetUpperBound(0)}");
WriteLine($"2nd dimension, lower bound: {grid1.GetLowerBound(1)}");
WriteLine($"2nd dimension, upper bound: {grid1.GetUpperBound(1)}");

for (int row = 0; row <= grid1.GetUpperBound(0); row++)
{
  for (int col = 0; col <= grid1.GetUpperBound(1); col++)
  {
    WriteLine($"Row {row}, Column {col}: {grid1[row, col]}");
  }
}

#endregion

#region Working with jagged arrays

string[][] jagged =
{
  new[] { "Minecraft", "Valorant", "CS2" },
  new[] { "Dokkan", "Legends", "Marvel Rivals", "FIFA" },
  new[] { "YouTube", "Twitch" }
};

WriteLine("Upper bound of the array of arrays is: {0}",
  jagged.GetUpperBound(0));

for (int array = 0; array <= jagged.GetUpperBound(0); array++)
{
  WriteLine("Upper bound of array {0} is: {1}",
    arg0: array,
    arg1: jagged[array].GetUpperBound(0));
}

for (int row = 0; row <= jagged.GetUpperBound(0); row++)
{
  for (int col = 0; col <= jagged[row].GetUpperBound(0); col++)
  {
    WriteLine($"Row {row}, Column {col}: {jagged[row][col]}");
  }
}

#endregion

#region List pattern matching with arrays

int[] sequentialNumbers = { 10, 20, 30, 40, 50 };
int[] oneTwoNumbers = { 5, 10 };
int[] oneTwoTenNumbers = { 5, 10, 99 };
int[] oneTwoThreeTenNumbers = { 5, 10, 15, 99 };
int[] primeNumbers = { 3, 5, 7, 11, 13 };
int[] fibonacciNumbers = { 1, 1, 2, 3, 5, 8, 13 };
int[] emptyNumbers = { };
int[] threeNumbers = { 100, 200, 300 };
int[] sixNumbers = { 9, 7, 5, 4, 2, 10 };

WriteLine($"{nameof(sequentialNumbers)}: {CheckSwitch(sequentialNumbers)}");
WriteLine($"{nameof(oneTwoNumbers)}: {CheckSwitch(oneTwoNumbers)}");
WriteLine($"{nameof(oneTwoTenNumbers)}: {CheckSwitch(oneTwoTenNumbers)}");
WriteLine($"{nameof(oneTwoThreeTenNumbers)}: {CheckSwitch(oneTwoThreeTenNumbers)}");
WriteLine($"{nameof(primeNumbers)}: {CheckSwitch(primeNumbers)}");
WriteLine($"{nameof(fibonacciNumbers)}: {CheckSwitch(fibonacciNumbers)}");
WriteLine($"{nameof(emptyNumbers)}: {CheckSwitch(emptyNumbers)}");
WriteLine($"{nameof(threeNumbers)}: {CheckSwitch(threeNumbers)}");
WriteLine($"{nameof(sixNumbers)}: {CheckSwitch(sixNumbers)}");

static string CheckSwitch(int[] values) => values switch
{
  [] => "Empty array",
  [5, 10, _, 99] => "Contains 5, 10, any single number, 99.",
  [5, 10, .., 99] => "Contains 5, 10, any range including empty, 99.",
  [5, 10] => "Contains 5 then 10.",
  [int item1, int item2, int item3] =>
    $"Contains {item1} then {item2} then {item3}.",
  [1, _] => "Starts with 1, then one other number.",
  [1, ..] => "Starts with 1, then any range of numbers.",
  [3, .. int[] others] => $"Starts with 3, then {others.Length} more numbers.",
  [..] => "Any items in any order.",
};

#endregion
