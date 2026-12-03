// See https://aka.ms/new-console-template for more information
public class Program
{

    public static void Main()
    {
        var lines = ReadFile();
        var waypointText = "roygbv";
        var waypoint = waypointText.ToCharArray().Select(c => c.ToString()).ToList();
        var waypointIndex = 0;
        var lastIndex = 0;
        var distanceTraveled = 0;
        var totalDistance = 0;
        var lettersRemoved = new List<string>();

        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            var lineArray = line.ToCharArray().Select(c => c.ToString()).ToList();
            while(lineArray.Count != 0)
            {
                var waypointChar = waypoint[waypointIndex];

                if (lineArray.Contains(waypointChar))
                {
                    lineArray.Remove(waypointChar);
                    if (lastIndex != waypointIndex)
                    {
                        if (waypointIndex < lastIndex)
                        {
                            totalDistance += waypoint.Count() - lastIndex + waypointIndex;
                        }
                        else
                        {
                            totalDistance += waypointIndex - lastIndex;
                        }
                    } else
                    {
                        totalDistance += waypoint.Count();
                    }
                    lastIndex = waypointIndex;
                    Console.Write(waypointChar);
                }
                else
                {  
                    var nextWaypoint = GetNextWaypointValue(waypoint, waypointChar, lettersRemoved);
                    lettersRemoved.Add(waypointChar);
                    while(!lineArray.Contains(nextWaypoint))
                    {
                        lettersRemoved.Add(nextWaypoint);
                        nextWaypoint = GetNextWaypointValue(waypoint, nextWaypoint, lettersRemoved);
                    }
                    waypointIndex = waypoint.IndexOf(nextWaypoint);
                }
            }
        }
        Console.WriteLine();
        Console.WriteLine($"Result: {totalDistance}");
        Console.ReadLine();
    }

    private static string GetNextWaypointValue(List<string> waypoint, string currentWaypoint, List<string> excludedWaypoints)
    {
        var done = false;
        var index = 0;
        while(!done)
        {
            if (waypoint[index] == currentWaypoint)
            {
                index = index - 1;
                if (index < 0)
                {
                    index += waypoint.Count();
                }
                if (!excludedWaypoints.Contains(waypoint[index]))
                {
                    done = true;
                    break;
                }
            }
            index++;
            if (index > waypoint.Count() - 1)
            {
                index = 0;
            }
        }
        return waypoint[index];
    }

    private static string[] ReadFile()
    {
        string text = System.IO.File.ReadAllText(@"./input.txt");
        return text.Split("\n");
    }
}

