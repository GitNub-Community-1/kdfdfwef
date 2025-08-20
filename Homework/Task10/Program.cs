List<int> numbers = new List<int>();
System.Console.WriteLine("Введите рандомное число которое придёт в голову ;): ");
int cnt = 0;
while (true)
{
    int add = Convert.ToInt32(Console.ReadLine());
    cnt++;
    if (cnt >= 4)
    {
        System.Console.WriteLine("Если хотите выйти из режима ввода то наберите 103");
        cnt = 0;
    }
    if (add == 103)
    {
        System.Console.WriteLine("Вы вышли из режима ввода");
        break;
    }
    numbers.Add(add);
}
System.Console.WriteLine("Вот ваши андомные цифры которые вы ввели");
foreach (var item in numbers)
{
    System.Console.Write(item + " ");
}