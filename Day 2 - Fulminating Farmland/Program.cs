namespace Day_2___Fulminating_Farmland;

class Program
{
    static async Task Main(string[] args)
    {

        var programs = await File.ReadAllLinesAsync("input.txt");

        foreach (var program in programs)
        {
            var waypoints = GetWaypoints(program.Length).ToList();
            Console.WriteLine($"Waypoints: {string.Join("", waypoints)}, Program: {program}");

            var distance = ExecuteProgram(program, waypoints);

            Console.WriteLine($"Distance: {distance}");
        }
    }

    private static int ExecuteProgram(string program, IEnumerable<char> waypoints)
    {
        if (program.Length == 0)
        {
            return 0;
        }

        using var enumerator = waypoints.GetEnumerator();
        if (!enumerator.MoveNext())
        {
            return 0;
        }

        var distance = 0;
        var i = 0;

        while (i < program.Length)
        {
            var instruction = program[i++];
            while(enumerator.MoveNext())
            {
                distance++;
                if (enumerator.Current == instruction)
                {
                    break;
                }
            }
        }

        return distance;
    }

    private static IEnumerable<char> GetWaypoints(int length)
    {
        var i = 0;
        while (i < length)
        {
            yield return 'r';
            yield return 'o';
            yield return 'y';
            yield return 'g';
            yield return 'b';
            yield return 'v';
            i++;
        }
    }
}
