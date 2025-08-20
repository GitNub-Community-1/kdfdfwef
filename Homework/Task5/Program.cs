List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14 };
System.Console.Write("The filtered numbers are: ");
var evenNumbers = numbers.FindAll(even => even % 2 == 0);
foreach (var item in evenNumbers)
{
    System.Console.Write(item + " ");
}