//Class practice

List<string> fructi = new List<string>() { "apple", "banana", "orange" };
int count = fructi.Count();
foreach (var sc in fructi)
{
    System.Console.WriteLine(sc);
}
fructi.Remove("banana");
foreach (var sc in fructi)
{
    System.Console.WriteLine(sc);
}
var find = fructi.Find(name => name == "apple");
System.Console.WriteLine(find);
fructi.AddRange(fructi);
fructi.Clear();
foreach (var wq in fructi)
{
    System.Console.WriteLine(wq);
}
fructi.Insert(0, "grape");
fructi.Insert(0, "asddf");
fructi.Insert(0, "dghfgh");
fructi.Insert(0, "dfge");
foreach (var fd in fructi)
{
    System.Console.WriteLine(fd);
}
List<string> hg = new List<string>() { "kipp", "lip", "jip", "kippp", "apple" };
string n = hg[2];
hg.RemoveAt(2);

foreach (var sc in hg)
{
    System.Console.WriteLine(sc);
}
System.Console.WriteLine(n);

bool g = fructi.Exists(fruct => fructi.Count == 0);
System.Console.WriteLine(g);
hg.Sort();
foreach (var sc in hg)
{
    System.Console.WriteLine(sc);
}
fructi.Reverse();
foreach (var sc in fructi)
{
    System.Console.WriteLine(sc);
}
List<string> newspisok = new List<string>();
fructi.AddRange(hg);
newspisok.AddRange(fructi);
foreach (var j in newspisok)
{
    System.Console.WriteLine(j);
}
int cnt = 0;
foreach (var prover in newspisok)
{
    if (newspisok[0] == "apple")
    {
        cnt = 0;
    }
    else if (prover == "apple")
    {
        cnt++;
    }
}
System.Console.WriteLine(cnt);

List<string> dlinas = new List<string>() { "Abubakr", "Umed", "Ismoil", "Abdubasir" };
var dlinas2 = dlinas; //  для следуещего таска такс 17!!!
int mnt = dlinas.RemoveAll(name => name.Length <= 5);
System.Console.WriteLine(mnt);
foreach (var item in dlinas)
{
    System.Console.WriteLine(item);
}

char checkingLetter = 'A';
int pnt = 0;
for (int i = 0; i < dlinas2.Count; i++)
{
    string check = dlinas2[i];
    if (check[0] == checkingLetter)
    {
        pnt++;
    }
}
System.Console.WriteLine("слова которые начинабтсья с буквы " + checkingLetter + " насчитано:  " + pnt);
List<int> num = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
num.Sort();
num.Reverse();
int sount = 0;
foreach (var item in num)
{
    System.Console.Write(item);
    sount++;
    if (sount < num.Count)
    {
        System.Console.Write(", ");
    }
}
System.Console.WriteLine();
List<int> num2 = new List<int>() { 1, 2, 3, 4, 5, 6, 7, 8, 9 };
int dount = 0;
foreach (var item in num2)
{
    System.Console.Write(item);
    dount++;
    if (dount < num.Count)
    {
        System.Console.Write(", "); 
    }
}