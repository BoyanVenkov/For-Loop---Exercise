int n = int.Parse(Console.ReadLine());
int allNumbers = 0;
int maxNum = 0;


for (int i = 1; i <= n; i++)
{
    int conNum = int.Parse(Console.ReadLine());
    allNumbers += conNum;
    if (maxNum < conNum)
    {
        maxNum = conNum;
    }
}
 if (allNumbers - maxNum == maxNum)
{
    Console.WriteLine("Yes");
    Console.WriteLine($"Sum = {maxNum}");
}
if (allNumbers - maxNum != maxNum)
{
    Console.WriteLine("No");
    Console.WriteLine($"Diff = {Math.Abs(allNumbers - maxNum - maxNum)}");
}