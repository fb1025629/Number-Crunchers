int Sum = 0;
int x = 0;
int y = 0;
int[] Numbers = { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };
Random Random = new Random();
for (int z = 1; z < 10; z++)
{
    Numbers[z] = Random.Next(1, 100);
    Array.Sort(Numbers);
    Console.WriteLine(Numbers[z]);
}
foreach (int Number in Numbers)
{
    Sum = Numbers[x] + Sum;
    x++;
}
int mean = Sum / 10;
int Median = (Numbers[5] + Numbers[6]) / 2;
Console.WriteLine($"The mean is: {mean}");
Console.WriteLine($"The sum is: {Sum}");
Console.WriteLine($"The median is: {Median}");
Console.Write("The mode is: ");
for (int a = 1; a < 10; a++)
{
    if (Numbers[y] == Numbers[y + 1])
    {
        Console.WriteLine(Numbers[y+1]);
    }
    y++;
}