int liliAge = int.Parse(Console.ReadLine());
double washMachPrice = double.Parse(Console.ReadLine());
int singleToyPrice = int.Parse(Console.ReadLine());

int toysCount = 0;
int birthdayMoney = 10;
int liliMoney = 0;

for (int i = 1; i <= liliAge; i++)
{
    if (i % 2 == 0)
    {
        liliMoney += birthdayMoney;
        birthdayMoney += 10;
        liliMoney--;
    }
    else 
    {
        toysCount++;
    }
}
double totalMoney = singleToyPrice * toysCount + liliMoney;
double moneyLeft = totalMoney - washMachPrice;
if (totalMoney >= washMachPrice)
{
    Console.WriteLine($"Yes! {moneyLeft:f2}");
}
else 
{
    Console.WriteLine($"No! {Math.Abs(moneyLeft):f2}");
}