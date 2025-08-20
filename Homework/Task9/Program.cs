List<int> numbers = new List<int>();
System.Console.WriteLine("введите числа для ввода а для выхода их режима ввода напишите '00' ");
while (true)
{
    int add = Convert.ToInt32(Console.ReadLine());
    if (add == 00)
    {
        System.Console.WriteLine("Вы вышли с режима ввода");
        break;
    }
    numbers.Add(add);
}
List<int> num = new List<int>() { 1, 2, 3, 4, 5, 6 };
System.Console.Write($"Вот все ваши числа до: ");
foreach (var item in num)
{
    System.Console.Write(item + " ");
}
System.Console.WriteLine();
num.InsertRange(0, numbers);
System.Console.Write($"Вот все ваши числа после: ");
foreach (var item in num)
{
    System.Console.Write(item + " ");
}