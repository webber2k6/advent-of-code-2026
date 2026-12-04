namespace Day_1___Dusty_Shed;

class Program
{
    static async Task Main(string[] args)
    {
        var input = await File.ReadAllLinesAsync("input.txt");

        var numbers = input
            .Select(int.Parse)
            .GroupBy(x => x)
            .OrderByDescending(x => x.Count())
            .Take(3)
            .ToList();

        var result = numbers.Aggregate(1, (acc, x) => acc * x.Key);

        Console.WriteLine("common IDs:");
        Console.WriteLine(string.Join(", ", numbers.Select(x => x.Key)));

        Console.WriteLine("Result:");
        Console.WriteLine(result);
    }
}
