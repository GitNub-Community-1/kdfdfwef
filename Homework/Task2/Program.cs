using System.ComponentModel;

List<string> words = new List<string>{ "hello", "world", "!" };
string concat = "";
foreach (var item in words)
{
    concat = concat + item;
}
Console.WriteLine("The concatenated string is: " + concat);