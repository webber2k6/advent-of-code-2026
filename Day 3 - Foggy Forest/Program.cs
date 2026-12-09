using System.Drawing;

namespace Day_3___Foggy_Forest;

class Program
{
    static async Task Main(string[] args)
    {
        var map = (await File.ReadAllLinesAsync("input.txt")).Select(line => line.ToCharArray()).ToArray();
        PrintMap(map);

        var count = CountSquares(map);
        Console.WriteLine($"Count: {count}");
    }

    private static int CountSquares(char[][] map)
    {
        var count = 0;
        for (var r = 0; r < map.Length; r++)
        {
            for (var c = 0; c < map[r].Length; c++)
            {
                var p1 = new Point(c, r); // top left
                if (map[p1.Y][p1.X] == '#')
                {
                    for (var yDist = 0; p1.Y + yDist < map.Length; yDist++)
                    {
                        for (var xDist = 1; p1.X + xDist < map[p1.Y + yDist].Length; xDist++)
                        {
                            if (yDist + xDist <= 0 || ((xDist + yDist) & 1) != 0) continue;

                            var p2 = new Point(p1.X + xDist, p1.Y + yDist); // bottom right

                            if (map[p2.Y][p2.X] != '#') continue;

                            var p3 = new Point((p1.X + p2.X + yDist) / 2, (p1.Y + p2.Y - xDist) / 2);  // top right
                            var p4 = new Point((p1.X + p2.X - yDist) / 2, (p1.Y + p2.Y + xDist) / 2); // bottom left
                            if (p3.Y < 0 || p3.Y >= map.Length ||
                                p3.X < 0 || p3.X >= map[p3.Y].Length ||
                                map[p3.Y][p3.X] != '#' ||
                                p4.Y < 0 || p4.Y >= map.Length ||
                                p4.X < 0 || p4.X >= map[p4.Y].Length ||
                                map[p4.Y][p4.X] != '#')
                            {
                                continue;
                            }

                            // Console.WriteLine($"P1({p1.X}, {p1.Y}), P2({p2.X}, {p2.Y}), P3({p3.X}, {p3.Y}), P4({p4.X}, {p4.Y})");
                            count++;
                        }
                    }
                }
            }
        }

        return count;
    }

    private static void PrintMap(char[][] map)
    {
        foreach (var row in map)
        {
            Console.WriteLine(new string(row));
        }
    }
}
