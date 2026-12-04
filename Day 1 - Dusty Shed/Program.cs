namespace Day_1___Dusty_Shed;

class Program
{
    static async Task Main(string[] args)
    {
        var numbers = await GetNumbersFromInputAsync("input.txt", 3, false).ToListAsync();

        var result = numbers.Aggregate(1, (acc, x) => acc * x);

        Console.WriteLine("common IDs:");
        Console.WriteLine(string.Join(", ", numbers));

        Console.WriteLine("Result:");
        Console.WriteLine(result);
    }

    private static async IAsyncEnumerable<int> GetNumbersFromInputAsync(string filename, int count = 3, bool descending = true)
    {
        var input = await File.ReadAllLinesAsync(filename);

        var numbers = input
            .Select(int.Parse)
            .GroupBy(x => x);

        numbers = descending
            ? numbers.OrderByDescending(x => x.Count())
            : numbers.OrderBy(x => x.Count());

        foreach (var number in numbers.Take(count))
        {
            yield return number.Key;
        }
    }
}
