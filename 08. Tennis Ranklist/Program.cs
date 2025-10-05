double tournaments = double.Parse(Console.ReadLine());
double startingPoints = double.Parse(Console.ReadLine());
string position = "";
double totalPoints = 0;
double wonTournaments = 0;
for (int i =0; i <= tournaments; i++)
{
    position = Console.ReadLine();
    if (position == "W")
    {
        totalPoints += 2000;
        wonTournaments++;
    }
    if (position == "F")
    {
        totalPoints += 1200;
    }
    if (position == "SF")
    {
        totalPoints += 720;
    }
}
Console.WriteLine($"Final points: {totalPoints+startingPoints}");
Console.WriteLine($"Average points: {Math.Floor(totalPoints - startingPoints  / tournaments) }");
Console.WriteLine($"{wonTournaments/ tournaments * 100:f2}%");
