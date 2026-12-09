namespace Day_2___Fulminating_Farmland;

class Program
{
    static async Task Main(string[] args)
    {
        var programs = await File.ReadAllLinesAsync("input.txt");
        var waypoints = string.Join(string.Empty, Enumerable.Repeat("roygbv", 2000));

        foreach (var program in programs)
        {
            Console.WriteLine($"Program: {program}");

            var distance1 = ExecuteProgram1(program, waypoints);
            var distance2 = ExecuteProgram2(program, waypoints);

            Console.WriteLine($"Distance1: {distance1}");
            Console.WriteLine($"Distance2: {distance2}");
        }
    }

    private static int ExecuteProgram1(string program, string waypoints)
    {
        if (program.Length == 0)
        {
            return 0;
        }

        var i = 0;
        var position = 0;

        while (i < program.Length)
        {
            position += GetDistance(waypoints[position], program[i++]);
        }

        return position;
    }

    private static int ExecuteProgram2(string program, string waypoints)
    {
        if (program.Length == 0)
        {
            return 0;
        }

        var position = 0;

        var programStack = new Stack<char>(program);
        while (programStack.Count > 0)
        {
            programStack = new Stack<char>(programStack.OrderBy(p => GetDistance(waypoints[position], p)));
            var instruction = programStack.Pop();

            position += GetDistance(waypoints[position], instruction);
        }

        return position;
    }

    private static int GetDistance(char currentWaypoint, char instruction)
    {
        const string line = "roygbv";
        if (currentWaypoint == instruction)
        {
            return line.Length;
        }

        var instructionIndex = line.IndexOf(instruction);
        var waypointIndex = line.IndexOf(currentWaypoint);

        var result = instructionIndex - waypointIndex;
        if (result < 0)
        {
            result += line.Length;
        }

        return result;
    }
}
