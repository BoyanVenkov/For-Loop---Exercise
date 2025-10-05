string actorName = Console.ReadLine();
double startingPoints = double.Parse(Console.ReadLine());
int juryCount = int.Parse(Console.ReadLine());

double totalPoints = startingPoints;

for (int i = 1; i <= juryCount; i++)
{
    string juryName = Console.ReadLine();
    double actorPoints = double.Parse(Console.ReadLine());
    totalPoints += juryName.Length * actorPoints / 2;
    if (totalPoints >= 1250.5)
    {
        Console.WriteLine($"Congratulations, {actorName} got a nominee for leading role with {totalPoints:f1}!");
        break;
    }
    if(i >= juryCount && totalPoints < 1250.5)
    {
        Console.WriteLine($"Sorry, {actorName} you need {1250.5 - totalPoints:f1} more!"); 
        break;
    }
}