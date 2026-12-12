namespace CityMap;

public static class Program
{
    private const string DefaultFileName = "cities.txt";

    // Entry point: loads the map file and runs the interactive menu.
    private static void Main(string[] args)
    {
        string filePath = args.Length > 0 ? args[0] : DefaultFileName;
        var graph = new Graph();

        if (!LoadGraphFromFile(filePath, graph))
        {
            return;
        }

        RunMenu(graph);
    }

    // Resolves the file path (current directory first, then executable directory).
    private static string? ResolveFilePath(string filePath)
    {
        if (File.Exists(filePath))
        {
            return filePath;
        }

        string inAppDirectory = Path.Combine(AppContext.BaseDirectory, filePath);
        if (File.Exists(inAppDirectory))
        {
            return inAppDirectory;
        }

        return null;
    }

    // Reads roads from the text file and builds the graph while skipping invalid lines.
    public static bool LoadGraphFromFile(string filePath, Graph graph, TextWriter? output = null)
    {
        TextWriter writer = output ?? Console.Out;
        string? resolvedPath = ResolveFilePath(filePath);
        if (resolvedPath == null)
        {
            writer.WriteLine($"Error: File '{filePath}' was not found.");
            return false;
        }

        string[] lines;
        try
        {
            lines = File.ReadAllLines(resolvedPath);
        }
        catch (Exception ex)
        {
            writer.WriteLine($"Error reading file '{filePath}': {ex.Message}");
            return false;
        }

        int loadedRoads = 0;

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (string.IsNullOrEmpty(line))
            {
                continue;
            }

            string[] parts = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length != 3)
            {
                writer.WriteLine($"Warning (line {i + 1}): Invalid format '{line}'. Expected: City1 City2 distance.");
                continue;
            }

            string city1 = parts[0];
            string city2 = parts[1];

            if (!int.TryParse(parts[2], out int distance))
            {
                writer.WriteLine($"Warning (line {i + 1}): Invalid distance '{parts[2]}'.");
                continue;
            }

            if (distance <= 0)
            {
                writer.WriteLine($"Warning (line {i + 1}): Distance must be a positive integer (got {distance}).");
                continue;
            }

            if (string.Equals(city1, city2, StringComparison.OrdinalIgnoreCase))
            {
                writer.WriteLine($"Warning (line {i + 1}): Road cannot start and end at the same city '{city1}'.");
                continue;
            }

            if (graph.AddRoad(city1, city2, distance))
            {
                loadedRoads++;
            }
        }

        if (loadedRoads == 0)
        {
            writer.WriteLine("Warning: No valid roads were loaded from the file.");
        }
        else
        {
            writer.WriteLine($"Loaded {loadedRoads} road(s) from '{filePath}'.");
        }

        return true;
    }

    // Displays the main menu and handles user selections in a loop.
    private static void RunMenu(Graph graph)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== City Map Navigation ===");
            Console.WriteLine("1. Print all cities");
            Console.WriteLine("2. Print adjacency list with distances");
            Console.WriteLine("3. Find the shortest route between two cities");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            string? choice = Console.ReadLine();
            if (choice == null)
            {
                break;
            }

            Console.WriteLine();

            switch (choice.Trim())
            {
                case "1":
                    PrintAllCities(graph);
                    break;
                case "2":
                    PrintAdjacencyList(graph);
                    break;
                case "3":
                    HandleShortestRoute(graph);
                    break;
                case "0":
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid option. Please enter 0, 1, 2, or 3.");
                    break;
            }
        }
    }

    // Prints all unique cities sorted alphabetically.
    private static void PrintAllCities(Graph graph)
    {
        List<string> cities = graph.GetAllCities();
        if (cities.Count == 0)
        {
            Console.WriteLine("No cities available.");
            return;
        }

        Console.WriteLine($"Cities ({cities.Count}):");
        foreach (string city in cities)
        {
            Console.WriteLine($"- {city}");
        }
    }

    // Prints each city followed by its connected neighbors and road distances.
    private static void PrintAdjacencyList(Graph graph)
    {
        List<string> cities = graph.GetAllCities();
        if (cities.Count == 0)
        {
            Console.WriteLine("No cities available.");
            return;
        }

        var adjacencyList = graph.GetAdjacencyList();
        Console.WriteLine("Adjacency List:");

        foreach (string city in cities)
        {
            var neighbors = adjacencyList[city];
            if (neighbors.Count == 0)
            {
                Console.WriteLine($"{city}: (no roads)");
                continue;
            }

            string formattedNeighbors = string.Join(", ", neighbors.Select(edge => $"{edge.Neighbor} ({edge.Distance})"));
            Console.WriteLine($"{city}: {formattedNeighbors}");
        }
    }

    // Prompts for start and destination cities and prints the shortest path result.
    private static void HandleShortestRoute(Graph graph)
    {
        if (graph.GetAllCities().Count == 0)
        {
            Console.WriteLine("No cities available in the map.");
            return;
        }

        Console.Write("Enter start city: ");
        string? start = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(start))
        {
            Console.WriteLine("Error: Start city cannot be empty.");
            return;
        }

        Console.Write("Enter destination city: ");
        string? destination = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(destination))
        {
            Console.WriteLine("Error: Destination city cannot be empty.");
            return;
        }

        RouteResult result = graph.FindShortestRoute(start, destination);
        if (!result.Found)
        {
            Console.WriteLine(result.Message);
            return;
        }

        Console.WriteLine($"Shortest route: {string.Join(" -> ", result.Path)}");
        Console.WriteLine($"Total distance: {result.TotalDistance}");
    }
}
