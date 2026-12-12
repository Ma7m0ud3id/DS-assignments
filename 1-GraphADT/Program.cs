namespace GraphADT;

public static class Program
{
    /// <summary>
    /// Entry point: configures the graph type and runs the interactive menu loop.
    /// </summary>
    public static void Main()
    {
        Console.WriteLine("=== Graph ADT (Adjacency Matrix) ===");
        Console.WriteLine();

        bool isDirected = AskChoice(
            "Choose graph direction:",
            "1. Directed",
            "2. Undirected"
        );

        bool isWeighted = AskChoice(
            "Choose graph weighting:",
            "1. Weighted",
            "2. Unweighted"
        );

        var graph = new Graph(isDirected, isWeighted);
        Console.WriteLine();
        Console.WriteLine($"Created an empty {(isDirected ? "Directed" : "Undirected")}, {(isWeighted ? "Weighted" : "Unweighted")} graph.");

        bool running = true;
        while (running)
        {
            PrintMenu(graph);
            int? choice = ReadInt("Enter your choice: ");
            if (choice is null)
            {
                break;
            }

            Console.WriteLine();
            switch (choice.Value)
            {
                case 1:
                    HandleInsertVertex(graph);
                    break;
                case 2:
                    HandleInsertEdge(graph);
                    break;
                case 3:
                    HandleRemoveEdge(graph);
                    break;
                case 4:
                    PrintAdjacencyMatrix(graph);
                    break;
                case 5:
                    PrintAdjacencyList(graph);
                    break;
                case 6:
                    PrintDegrees(graph);
                    break;
                case 0:
                    Console.WriteLine("Exiting program. Goodbye!");
                    running = false;
                    break;
                default:
                    Console.WriteLine("Invalid option. Please choose a number from 0 to 6.");
                    break;
            }
        }
    }

    /// <summary>
    /// Prompts the user to pick between option 1 (returns true) and option 2 (returns false).
    /// </summary>
    private static bool AskChoice(string prompt, string option1, string option2)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            Console.WriteLine($"  {option1}");
            Console.WriteLine($"  {option2}");
            Console.Write("Selection (1 or 2): ");

            string? input = Console.ReadLine();
            if (input is null)
            {
                return false;
            }

            string trimmed = input.Trim();
            if (trimmed == "1")
            {
                return true;
            }

            if (trimmed == "2")
            {
                return false;
            }

            Console.WriteLine("Invalid input. Please enter 1 or 2.");
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Displays the main menu options.
    /// </summary>
    private static void PrintMenu(Graph graph)
    {
        Console.WriteLine();
        Console.WriteLine($"--- Menu (Vertices: {graph.VertexCount}) ---");
        Console.WriteLine("1. Insert vertex");
        Console.WriteLine("2. Insert edge");
        Console.WriteLine("3. Remove edge");
        Console.WriteLine("4. Print adjacency matrix");
        Console.WriteLine("5. Print adjacency list");
        Console.WriteLine("6. Print degrees");
        Console.WriteLine("0. Exit");
    }

    /// <summary>
    /// Safely reads an integer from the console, re-prompting on non-numeric input.
    /// Returns null only if the input stream ends.
    /// </summary>
    private static int? ReadInt(string prompt)
    {
        while (true)
        {
            Console.Write(prompt);
            string? input = Console.ReadLine();
            if (input is null)
            {
                return null;
            }

            if (int.TryParse(input.Trim(), out int value))
            {
                return value;
            }

            Console.WriteLine("Invalid number. Please enter a valid integer.");
        }
    }

    /// <summary>
    /// Safely reads a valid vertex index that exists in the graph.
    /// </summary>
    private static int? ReadExistingVertex(Graph graph, string prompt)
    {
        while (true)
        {
            int? vertex = ReadInt(prompt);
            if (vertex is null)
            {
                return null;
            }

            if (graph.HasVertex(vertex.Value))
            {
                return vertex.Value;
            }

            Console.WriteLine($"Vertex {vertex.Value} does not exist. Valid vertices: 0 to {graph.VertexCount - 1}.");
        }
    }

    /// <summary>
    /// Inserts a new vertex into the graph.
    /// </summary>
    private static void HandleInsertVertex(Graph graph)
    {
        int newVertex = graph.InsertVertex();
        Console.WriteLine($"Inserted vertex {newVertex}. Total vertices: {graph.VertexCount}.");
    }

    /// <summary>
    /// Prompts for source/destination vertices (and weight if weighted) and inserts an edge.
    /// </summary>
    private static void HandleInsertEdge(Graph graph)
    {
        if (graph.VertexCount == 0)
        {
            Console.WriteLine("The graph is empty. Please insert at least one vertex first.");
            return;
        }

        int? u = ReadExistingVertex(graph, $"Enter source vertex (0..{graph.VertexCount - 1}): ");
        if (u is null)
        {
            return;
        }

        int? v = ReadExistingVertex(graph, $"Enter destination vertex (0..{graph.VertexCount - 1}): ");
        if (v is null)
        {
            return;
        }

        int weight = 1;
        if (graph.IsWeighted)
        {
            while (true)
            {
                int? inputWeight = ReadInt("Enter edge weight (positive integer): ");
                if (inputWeight is null)
                {
                    return;
                }

                if (inputWeight.Value > 0)
                {
                    weight = inputWeight.Value;
                    break;
                }

                Console.WriteLine("Weight must be a positive integer (greater than 0).");
            }
        }

        bool hadEdge = graph.HasEdge(u.Value, v.Value);
        graph.InsertEdge(u.Value, v.Value, weight);

        string arrow = graph.IsDirected ? "->" : "--";
        string action = hadEdge ? "Updated" : "Inserted";
        string weightText = graph.IsWeighted ? $" with weight {weight}" : "";
        Console.WriteLine($"{action} edge {u.Value} {arrow} {v.Value}{weightText}.");
    }

    /// <summary>
    /// Prompts for two vertices and removes the edge between them if it exists.
    /// </summary>
    private static void HandleRemoveEdge(Graph graph)
    {
        if (graph.VertexCount == 0)
        {
            Console.WriteLine("The graph is empty. There are no edges to remove.");
            return;
        }

        int? u = ReadExistingVertex(graph, $"Enter source vertex (0..{graph.VertexCount - 1}): ");
        if (u is null)
        {
            return;
        }

        int? v = ReadExistingVertex(graph, $"Enter destination vertex (0..{graph.VertexCount - 1}): ");
        if (v is null)
        {
            return;
        }

        if (graph.RemoveEdge(u.Value, v.Value))
        {
            string arrow = graph.IsDirected ? "->" : "--";
            Console.WriteLine($"Removed edge {u.Value} {arrow} {v.Value}.");
        }
        else
        {
            string arrow = graph.IsDirected ? "->" : "--";
            Console.WriteLine($"No edge exists for {u.Value} {arrow} {v.Value}.");
        }
    }

    /// <summary>
    /// Prints the adjacency matrix as an aligned table with row and column headers.
    /// </summary>
    private static void PrintAdjacencyMatrix(Graph graph)
    {
        if (graph.VertexCount == 0)
        {
            Console.WriteLine("The graph is empty. Nothing to display.");
            return;
        }

        // Determine column width so vertex indices and large weights stay aligned.
        int colWidth = Math.Max(3, (graph.VertexCount - 1).ToString().Length + 1);
        for (int i = 0; i < graph.VertexCount; i++)
        {
            for (int j = 0; j < graph.VertexCount; j++)
            {
                int valWidth = graph.GetEdgeWeight(i, j).ToString().Length + 1;
                if (valWidth > colWidth)
                {
                    colWidth = valWidth;
                }
            }
        }

        int rowHeaderWidth = Math.Max(3, (graph.VertexCount - 1).ToString().Length);

        Console.WriteLine("Adjacency Matrix:");
        Console.Write(new string(' ', rowHeaderWidth) + " |");
        for (int j = 0; j < graph.VertexCount; j++)
        {
            Console.Write(j.ToString().PadLeft(colWidth));
        }
        Console.WriteLine();

        Console.Write(new string('-', rowHeaderWidth) + "-+");
        Console.WriteLine(new string('-', graph.VertexCount * colWidth));

        for (int i = 0; i < graph.VertexCount; i++)
        {
            Console.Write(i.ToString().PadLeft(rowHeaderWidth) + " |");
            for (int j = 0; j < graph.VertexCount; j++)
            {
                Console.Write(graph.GetEdgeWeight(i, j).ToString().PadLeft(colWidth));
            }
            Console.WriteLine();
        }
    }

    /// <summary>
    /// Prints the adjacency list generated directly from the adjacency matrix.
    /// </summary>
    private static void PrintAdjacencyList(Graph graph)
    {
        if (graph.VertexCount == 0)
        {
            Console.WriteLine("The graph is empty. Nothing to display.");
            return;
        }

        int rowHeaderWidth = (graph.VertexCount - 1).ToString().Length;
        Console.WriteLine("Adjacency List:");

        for (int i = 0; i < graph.VertexCount; i++)
        {
            List<(int Neighbor, int Weight)> neighbors = graph.GetNeighbors(i);
            Console.Write($"  {i.ToString().PadLeft(rowHeaderWidth)} -> ");

            if (neighbors.Count == 0)
            {
                Console.WriteLine("(none)");
                continue;
            }

            if (graph.IsWeighted)
            {
                Console.WriteLine(string.Join(", ", neighbors.Select(n => $"{n.Neighbor} (w: {n.Weight})")));
            }
            else
            {
                Console.WriteLine(string.Join(", ", neighbors.Select(n => n.Neighbor.ToString())));
            }
        }
    }

    /// <summary>
    /// Prints a formatted table of vertex degrees (In/Out for directed, Degree for undirected).
    /// </summary>
    private static void PrintDegrees(Graph graph)
    {
        if (graph.VertexCount == 0)
        {
            Console.WriteLine("The graph is empty. Nothing to display.");
            return;
        }

        Console.WriteLine("Vertex Degrees:");

        if (graph.IsDirected)
        {
            Console.WriteLine("  Vertex | In-Degree | Out-Degree");
            Console.WriteLine("  -------+-----------+-----------");
            for (int i = 0; i < graph.VertexCount; i++)
            {
                int inDeg = graph.GetInDegree(i);
                int outDeg = graph.GetOutDegree(i);
                Console.WriteLine($"  {i,6} | {inDeg,9} | {outDeg,10}");
            }
        }
        else
        {
            Console.WriteLine("  Vertex | Degree");
            Console.WriteLine("  -------+-------");
            for (int i = 0; i < graph.VertexCount; i++)
            {
                int deg = graph.GetDegree(i);
                Console.WriteLine($"  {i,6} | {deg,6}");
            }
        }
    }
}
