int tabs = int.Parse(Console.ReadLine());
int salary = int.Parse(Console.ReadLine());

for (int i = 1; i <= tabs; i++)
{
    string website = Console.ReadLine();
    if (website == "Facebook")
    {
        salary -= 150;
    }
    if (website == "Instagram")
    {
        salary -= 100;
    }
    if (website == "Reddit")
    {
        salary -= 50;
    }
    if (salary <= 0)
    {
        Console.WriteLine($"You have lost your salary.");
        break;
    }
}
if (salary > 0)
{
    Console.WriteLine(salary);
}