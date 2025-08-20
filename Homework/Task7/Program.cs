List<int> numbers = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9, 1, 1, 1, 4, 3, 6, 3, 7, 7, 3 };
int cnt = 0;
System.Console.Write("Past Number For Removing: ");
int b = Convert.ToInt32(Console.ReadLine());
System.Console.WriteLine("Before");
foreach (var before in numbers)
{
    System.Console.Write(before + " ");
}
System.Console.WriteLine("Remove prosseced is starting!");
cnt = numbers.RemoveAll(n => n == b);
System.Console.WriteLine("removing finish");
System.Console.Write("Count of Removed Numbers: ");
System.Console.WriteLine(cnt);
foreach (var after in numbers)
{
    System.Console.Write(after + " ");
}