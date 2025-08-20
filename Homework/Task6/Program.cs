List<bool> values = new List<bool> { true, true, true };
var allTrue = false;
foreach (var item in values)
{
    allTrue = values.All(n => n == true);
}
Console.WriteLine("Are all the values in the list true? " + allTrue);