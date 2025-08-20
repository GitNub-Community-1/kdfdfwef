List<string> words = new List<string>();
System.Console.Write("Введите слова или же букву q чтоб остановить ввод: ");
while (true)
{
    string input = Console.ReadLine();
    if (input == "q")
    {
        break;
    }
    words.Add(input);
}
System.Console.Write("Введите слово для поиска: ");
string search = Console.ReadLine();
List<string> foundwords = words.FindAll(n => n == search);

System.Console.WriteLine($"Найдено {foundwords.Count} совпадний: ");
foreach (var item in foundwords)
{
    System.Console.Write(item + " ");
}