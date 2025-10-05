int lillyAge = int.Parse(Console.ReadLine());
double washMachPrice = double.Parse(Console.ReadLine());
double toyPrice = double.Parse(Console.ReadLine());

int birthdayMoney = 0;
int toyCount = 0;
double lillyMoney = 0;

for (int i = 1; i <= lillyAge; i++)
{
    if (i % 2 == 0)
    {
        birthdayMoney += 10;
        lillyMoney += birthdayMoney;
        lillyMoney--;

    }
    else
    {
        toyCount++;
    }
}
double total = lillyMoney + (toyPrice * toyCount) - washMachPrice;
if (total >= 0)
{
    Console.WriteLine($"Yes! {total:f2}");
}
else
{
    Console.WriteLine($"No! {Math.Abs(total):f2}");
}