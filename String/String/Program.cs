// See https://aka.ms/new-console-template for more information

using System.Security.Cryptography;
using System.Text;
using System.Xml.Linq;


ConcatString();
GreetUser();
GetString();
Substring();
StringBuilder1();
Search();
static void ConcatString()
{ 
    Console.WriteLine("введите слово");
string a = Console.ReadLine();
    Console.WriteLine("введите второе слово");
string b = Console.ReadLine();
string result = string.Concat(a, b);
    Console.WriteLine(result);
    Console.WriteLine();
}

static void GreetUser()
{
    string name = "Ivan";
    string ages = "50";
    Console.WriteLine($"Hello, { name} ! You are {ages} years old.");
    Console.WriteLine();
}

static void GetString()
{
    string string1 = "Hello World";
    int count = string1.Length;
    string up = string1.ToUpper();
    string low = string1.ToLower();
    Console.WriteLine($"Количество символов: {count}  \n В верхнем регистре: {up}  \n В нижнем регистре:  {low}");
    Console.WriteLine();
}

static void Substring()
{
    string string2 = "возвращаем первые 5 символов строки";
    string FiveSimbols = string2.Substring( 0, 5 );
    Console.WriteLine(FiveSimbols );
    Console.WriteLine();
}

static void StringBuilder1()
{
    string[] waha =  { "wolf", "necros", "orc", "elfs" };
    StringBuilder join = new StringBuilder();
    
    foreach (string fraction in waha)
    { join.Append(fraction).Append(" "); }
    string result = join.ToString().Trim();
    Console.WriteLine(result);
Console.WriteLine();
}

static void Search()
{
    string String3 = "Я скоро доделаю все оставшиеся домашки!!";
    string SearchWord = "все";
    string ReplaceWord = ", надеюсь,";
    string result = String3.Replace( SearchWord, ReplaceWord);
    Console.WriteLine(result);
}