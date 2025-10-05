int openBrowsers = int.Parse(Console.ReadLine());
int salary = int.Parse(Console.ReadLine());
int browserCount = 1;
string browser = "";

for (browser = Console.ReadLine();browserCount <= openBrowsers ; browserCount++)
{
    if (browser == "Facebook")
    {
        salary -= 150;
    }
    if (browser == "Instagram")
    {
        salary -= 100;
    }
    if (browser == "Reddit")
    {
        salary -= 50;
    }
    if (salary <= 0)
    {
        Console.WriteLine($"You have lost your salary.");
        break;
    }
    browser = Console.ReadLine();

    if (salary > 0 & browserCount == openBrowsers)
    {
        Console.WriteLine(salary);
    }
}
