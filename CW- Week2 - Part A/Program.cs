using System.Text;
using static System.Net.Mime.MediaTypeNames;
Console.OutputEncoding = Encoding.UTF8;
//تمرین 1:بزرگ کردن حرف اول کلمات یک جمله
string title = "بزرگ کردن حرف اول کلمات یک جمله'";
Console.WriteLine("========================================================================================================");
Console.WriteLine("                                           🧮 " + new string(title.Reverse().ToArray()) + "🧮      ");
Console.WriteLine("========================================================================================================");
string sentence = "  یک جمله را وارد کنید:";
Console.SetCursorPosition(50, Console.CursorTop);
Console.WriteLine(new string(sentence.Reverse().ToArray()));
Console.SetCursorPosition(50, Console.CursorTop);
string sentenceUser = Console.ReadLine() ?? "";
string[] sentenceInput = sentenceUser.Split(" ");
string[] sentenceUppercase = new string[sentenceInput.Length];
int i = 0;

foreach (string word in sentenceInput)
{
    sentenceUppercase[i] = word.Substring(0, 1).ToUpper() + word.Substring(1).ToLower();
    i++;
}

foreach (string word in sentenceUppercase)
{

    Console.Write($" {word} ");

}

//تمرین: 2 چاپ اعداد زوج
//کاربر در ورودی عددی مثبت و صحیح وارد میکند. 
//برنامه ای بنویسیدکه تمام اعداد زوج کوچکتر عدد وارد شده را پیدا و در خروجی چاپ کند


string titleٍEven = "چاپ اعداد زوج";

Console.WriteLine("========================================================================================================");
Console.WriteLine("                                           🧮 " + new string(titleٍEven.Reverse().ToArray()) + " 🧮");
Console.WriteLine("========================================================================================================");

string sentenceEven = "یک عدد مثبت و صحیح را وارد کنید:";

Console.SetCursorPosition(40, Console.CursorTop);
Console.WriteLine(new string(sentenceEven.Reverse().ToArray()));

Console.SetCursorPosition(50, Console.CursorTop);

string numberUser = Console.ReadLine() ?? "";

bool check = int.TryParse(numberUser, out int number);


if (check && number > 0)
{
    // پیدا کردن تعداد اعداد زوج
    int count = 0;

    for (int i = number - 1; i > 0; i--)
    {
        if (i % 2 == 0)
        {
            count++;
        }
    }


    // ساخت آرایه با اندازه درست
    int[] arrayNumber = new int[count];


    // ذخیره اعداد زوج داخل آرایه
    int j = 0;

    for (int i = number - 1; i > 0; i--)
    {
        if (i % 2 == 0)
        {
            arrayNumber[j] = i;
            j++;
        }
    }


    // چاپ خروجی
    Console.WriteLine();

    string resultTitle = "اعداد زوج کوچکتر از عدد وارد شده:";

    Console.SetCursorPosition(30, Console.CursorTop);
    Console.WriteLine(new string(resultTitle.Reverse().ToArray()));


    foreach (int numbers in arrayNumber)
    {
        Console.Write($" {numbers} ");
    }
}
else
{
    Console.WriteLine();

    string sentenceError = "ورودی نامعتبر! لطفاً عدد صحیح مثبت وارد کنید. ⚠️";

    Console.SetCursorPosition(30, Console.CursorTop);
    Console.WriteLine(new string(sentenceError.Reverse().ToArray()));
}



//تمرین: 3 معکوس یک عدد
//برنامه ای بنویسید که یک عدد صحیح مثبت را از کاربر دریافت کند و معکوس آن را در خروجی چاپ کند

string title = "معکوس یک عدد";

Console.WriteLine("========================================================================================================");
Console.WriteLine("                                           🧮 " + new string(title.Reverse().ToArray()) + " 🧮");
Console.WriteLine("========================================================================================================");
string sentence = "یک عدد  دو رقمی یا بیشتر مثبت و صحیح را وارد کنید:";
bool check = false;
string numberUser = null;
while (!check)
{
    Console.SetCursorPosition(30, Console.CursorTop);
    Console.WriteLine(new string(sentence.Reverse().ToArray()));
    Console.SetCursorPosition(50, Console.CursorTop);
    numberUser = Console.ReadLine() ?? "";
    Console.SetCursorPosition(30, Console.CursorTop);
    bool checkInt = int.TryParse(numberUser, out int numbers);
    if (checkInt && numbers > 0)
    {
        check = true;
    }
}
string[] arrayNumber = new string[numberUser.Length];
for (int i = 0; i < numberUser.Length; i++)
{
    arrayNumber[i] = numberUser[i].ToString();
}

string[] arrayNumberFinal = new string[numberUser.Length];
for (int i = 0; i <= numberUser.Length - 1; i++)
{
    arrayNumberFinal[i] = arrayNumber[numberUser.Length - 1 - i];
}
Console.Write("========================================================================================================");
foreach (string numerFinal in arrayNumberFinal)
{
    Console.Write(" ");
    Console.Write(numerFinal);

}


//تمرین: 4 محاسبه میانگین
//برنامه ای بنویسید که اعداد را از کاربر دریافت کند و تا زمانی که کاربر عدد ۰ را وارد کند، میانگین آن اعداد را محاسبه کند 
//درپایان اعداد به همراه میانگین آن را چاپ کند
string title = "محاسبه میانگین";

Console.WriteLine("========================================================================================================");
Console.WriteLine("                                            🧮 " + new string(title.Reverse().ToArray()) + " 🧮");
Console.WriteLine("========================================================================================================");
bool isFinish = false;
double number = 0;
int count = 0;
int[] arrayNumber = new int[1000];
while (!isFinish)
{
    string sentence = "یک عدد را وارد کنید:";
    Console.SetCursorPosition(45, Console.CursorTop);
    Console.WriteLine(new string(sentence.Reverse().ToArray()));
    Console.SetCursorPosition(55, Console.CursorTop);
    string numberUser = Console.ReadLine() ?? "";
    Console.SetCursorPosition(30, Console.CursorTop);
    bool checkInt = int.TryParse(numberUser, out int numbers);
    if (checkInt && numbers != 0)
    {
        number += numbers;
        arrayNumber[count] = numbers;
        count++;
    }
    else if (checkInt && numbers == 0)
    {
        isFinish = true;
    }
    else
    {
        isFinish = false;

    }
}
if (count != 0)
{
    double avarage = number / count;

    Console.WriteLine("  ");

    Console.Write(" ");
    for (int i = 0; i < count; i++)
    {
        Console.WriteLine(" ");
        Console.Write(arrayNumber[i]);
    }

    Console.Write("==========>");
    string sentenceResult = $":میانگین ";
    Console.WriteLine(new string(sentenceResult.Reverse().ToArray()) + "  " + avarage);
    Console.SetCursorPosition(10, Console.CursorTop);
}
else
{
    Console.WriteLine();
    string sentenceError = "میانگین ندارید. ⚠️";
    Console.SetCursorPosition(30, Console.CursorTop);
    Console.WriteLine(new string(sentenceError.Reverse().ToArray()));
}


//جدول ضرب تمرین 5
//برنامه ای بنویسید که جدول ضرب یک عدد )ورودی از کاربر( را تا ۱۰ چاپ کند .



string title = "جدول ضرب";
Console.WriteLine("========================================================================================================");
Console.WriteLine("                                            🧮 " + new string(title.Reverse().ToArray()) + " 🧮");
Console.WriteLine("========================================================================================================");
string sentence = "یک عدد را وارد کنید:";
Console.SetCursorPosition(45, Console.CursorTop);
Console.WriteLine(new string(sentence.Reverse().ToArray()));
Console.SetCursorPosition(55, Console.CursorTop);
string numberUser = Console.ReadLine() ?? "";
Console.SetCursorPosition(30, Console.CursorTop);
bool checkInt = int.TryParse(numberUser, out int numbers);
if (checkInt && numbers > 0)
{
    for (int i = 0; i <= 10; i++)
    {
        Console.WriteLine($"{numbers} × {i} = {numbers* i}");
    }
}
else
{
    Console.WriteLine();
    string sentenceError = "ورودی نامعتبر! لطفاً  یک عدد صحیح وارد کنید. ⚠️";
    Console.SetCursorPosition(30, Console.CursorTop);
    Console.WriteLine(new string(sentenceError.Reverse().ToArray()));
    
}



