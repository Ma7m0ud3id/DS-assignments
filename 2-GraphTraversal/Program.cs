namespace GraphTraversal;

/// <summary>
/// Console entry point for loading a graph from file and running traversal operations.
/// </summary>
public class Program
{
    private const string DefaultFileName = "graph.txt";

    private static void Main(string[] args)
    {
        string requestedPath = args.Length > 0 ? args[0] : DefaultFileName;
        string? resolvedPath = ResolveFilePath(requestedPath);

        if (resolvedPath is null)
        {
            Console.WriteLine($"Error: File '{requestedPath}' was not found.");
            return;
        }

        Graph? graph = LoadGraphFromFile(resolvedPath);
        if (graph is null)
        {
            return;
        }

        Console.WriteLine($"Loaded graph from '{resolvedPath}' ({graph.VertexCount} vertices).");
        RunMenu(graph);
    }

    /// <summary>
    /// Resolves the input file path in the current directory or the application base directory.
    /// </summary>
    public static string? ResolveFilePath(string filePath)
    {
        if (File.Exists(filePath))
        {
            return filePath;
        }

        if (!Path.IsPathRooted(filePath))
        {
            string baseDirPath = Path.Combine(AppContext.BaseDirectory, filePath);
            if (File.Exists(baseDirPath))
            {
                return baseDirPath;
            }
        }

        return null;
    }

    /// <summary>
    /// Reads and validates a graph definition file, returning null if any error occurs.
    /// </summary>
    public static Graph? LoadGraphFromFile(string filePath)
    {
        string[] lines;
        try
        {
            lines = File.ReadAllLines(filePath);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error reading file '{filePath}': {ex.Message}");
            return null;
        }

        int lineIndex = 0;
        while (lineIndex < lines.Length && string.IsNullOrWhiteSpace(lines[lineIndex]))
        {
            lineIndex++;
        }

        if (lineIndex >= lines.Length)
        {
            Console.WriteLine("Error: The file is empty.");
            return null;
        }

        if (!TryParseTwoIntegers(lines[lineIndex], out int vertexCount, out int edgeCount))
        {
            Console.WriteLine($"Error: Line {lineIndex + 1} must contain two integers (vertices and edges).");
            return null;
        }

        if (vertexCount < 0 || edgeCount < 0)
        {
            Console.WriteLine($"Error: Line {lineIndex + 1} cannot have negative vertex or edge counts.");
            return null;
        }

        Graph graph = new Graph(vertexCount);
        int edgesRead = 0;

        for (int i = lineIndex + 1; i < lines.Length; i++)
        {
            string line = lines[i];
            if (string.IsNullOrWhiteSpace(line))
            {
                continue;
            }

            if (!TryParseTwoIntegers(line, out int u, out int v))
            {
                Console.WriteLine($"Error: Badly formatted edge on line {i + 1}: '{line.Trim()}'.");
                return null;
            }

            if (!graph.IsValidVertex(u) || !graph.IsValidVertex(v))
            {
                Console.WriteLine($"Error: Invalid vertex on line {i + 1}: '{line.Trim()}'. Valid range is 0 to {vertexCount - 1}.");
                return null;
            }

            graph.AddEdge(u, v);
            edgesRead++;
        }

        if (edgesRead != edgeCount)
        {
            Console.WriteLine($"Error: Expected {edgeCount} edge(s), but found {edgesRead}.");
            return null;
        }

        graph.SortNeighbors();
        return graph;
    }

    /// <summary>
    /// Parses a whitespace-separated line containing exactly two integers.
    /// </summary>
    private static bool TryParseTwoIntegers(string line, out int first, out int second)
    {
        first = 0;
        second = 0;

        string[] parts = line.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries);
        if (parts.Length != 2)
        {
            return false;
        }

        return int.TryParse(parts[0], out first) && int.TryParse(parts[1], out second);
    }

    /// <summary>
    /// Displays the interactive menu and handles user selections until Exit.
    /// </summary>
    private static void RunMenu(Graph graph)
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Graph Traversal Menu ===");
            Console.WriteLine("1. Print adjacency list");
            Console.WriteLine("2. DFS using recursion");
            Console.WriteLine("3. DFS using an explicit stack");
            Console.WriteLine("4. BFS using a queue");
            Console.WriteLine("5. Count connected components");
            Console.WriteLine("0. Exit");
            Console.Write("Choose an option: ");

            string? input = Console.ReadLine();
            if (input is null)
            {
                return;
            }

            if (!int.TryParse(input.Trim(), out int choice))
            {
                Console.WriteLine("Invalid input. Please enter a number between 0 and 5.");
                continue;
            }

            switch (choice)
            {
                case 1:
                    graph.PrintAdjacencyList();
                    break;
                case 2:
                    RunTraversal(graph, "DFS (Recursive)", graph.DfsRecursive);
                    break;
                case 3:
                    RunTraversal(graph, "DFS (Iterative Stack)", graph.DfsIterative);
                    break;
                case 4:
                    RunTraversal(graph, "BFS (Queue)", graph.Bfs);
                    break;
                case 5:
                    int components = graph.CountConnectedComponents();
                    Console.WriteLine($"Connected components: {components}");
                    break;
                case 0:
                    Console.WriteLine("Goodbye!");
                    return;
                default:
                    Console.WriteLine("Invalid option. Please choose between 0 and 5.");
                    break;
            }
        }
    }

    /// <summary>
    /// Prompts for a valid start vertex, runs the selected traversal, and prints the visit order.
    /// </summary>
    private static void RunTraversal(Graph graph, string label, Func<int, List<int>> traversalMethod)
    {
        if (graph.VertexCount == 0)
        {
            Console.WriteLine("The graph has no vertices to traverse.");
            return;
        }

        int? startVertex = ReadStartVertex(graph.VertexCount);
        if (startVertex is null)
        {
            return;
        }

        List<int> order = traversalMethod(startVertex.Value);
        Console.WriteLine($"{label}: {string.Join(" ", order)}");
    }

    /// <summary>
    /// Prompts the user until a valid 0-based vertex index is entered or input ends.
    /// </summary>
    private static int? ReadStartVertex(int vertexCount)
    {
        while (true)
        {
            Console.Write($"Enter start vertex (0 to {vertexCount - 1}): ");
            string? input = Console.ReadLine();
            if (input is null)
            {
                return null;
            }

            if (!int.TryParse(input.Trim(), out int vertex))
            {
                Console.WriteLine("Invalid input. Please enter a valid integer.");
                continue;
            }

            if (vertex < 0 || vertex >= vertexCount)
            {
                Console.WriteLine($"Invalid vertex. Please enter a value between 0 and {vertexCount - 1}.");
                continue;
            }

            return vertex;
        }
    }
}
