string actName = Console.ReadLine();
double academyPoints = double.Parse(Console.ReadLine());
int refCount = int.Parse(Console.ReadLine());
double finalPoints = 0;
for (int i = 1; i <= refCount; i++)
{
    string refName = Console.ReadLine();
    double refPoints = double.Parse(Console.ReadLine());

   finalPoints += refName.Length * refPoints / 2;
    if (finalPoints + academyPoints > 1250.5)
    {
        Console.WriteLine($"Congratulations, {actName} got a nominee for leading role with {(finalPoints + academyPoints):f1}!");
        return;
    }

}
Console.WriteLine($"Sorry, {actName} you need {1250.5 - (finalPoints + academyPoints):f1} more!");