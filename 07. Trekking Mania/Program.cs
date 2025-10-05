int groupsCount = int.Parse(Console.ReadLine());
int totalPpl = 0;
int musalaPpl = 0;
int monblanPpl = 0;
int kilimandjaroPpl = 0;
int k2Ppl = 0;
int everestPpl = 0;
for (int i = 1; i <= groupsCount; i++)
{
    int ppl = int.Parse(Console.ReadLine());
    totalPpl += ppl;
    if (ppl >= 41)
    {
        everestPpl += ppl;
    }
    if (ppl >= 26 && ppl <= 40)
    {
        k2Ppl += ppl;
    }
    if (ppl >= 13 && ppl <= 25)
    {
        kilimandjaroPpl += ppl;
    }
    if (ppl >= 6 && ppl <= 12)
    {
        monblanPpl += ppl;
    }
    if (ppl <= 5)
    {
        musalaPpl += ppl;
    }
}
Console.WriteLine($"{(double)musalaPpl / totalPpl * 100:f2}%");
Console.WriteLine($"{(double)monblanPpl / totalPpl * 100:f2}%");
Console.WriteLine($"{(double)kilimandjaroPpl / totalPpl * 100:f2}%");
Console.WriteLine($"{(double)k2Ppl / totalPpl * 100:f2}%");
Console.WriteLine($"{(double)everestPpl / totalPpl * 100:f2}%");


