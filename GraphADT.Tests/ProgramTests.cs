namespace GraphADT.Tests;

[CollectionDefinition("ConsoleTests", DisableParallelization = true)]
public class ConsoleTestsCollection
{
}

[Collection("ConsoleTests")]
public class ProgramTests
{
    private static string RunConsoleSession(params string[] lines)
    {
        TextReader originalIn = Console.In;
        TextWriter originalOut = Console.Out;

        try
        {
            string input = string.Join(Environment.NewLine, lines) + Environment.NewLine;
            using var reader = new StringReader(input);
            using var writer = new StringWriter();
            Console.SetIn(reader);
            Console.SetOut(writer);

            Program.Main();
            return writer.ToString();
        }
        finally
        {
            Console.SetIn(originalIn);
            Console.SetOut(originalOut);
        }
    }

    [Fact]
    public void Main_DirectedWeighted_HandlesInvalidInputAndPrintsTables()
    {
        string output = RunConsoleSession(
            "bad", "1",       // Invalid startup option, then Directed
            "1",              // Weighted
            "4", "2", "3", "5", "6", // Empty graph checks
            "99",             // Invalid menu option
            "1", "1", "1",    // Insert vertices 0, 1, 2
            "2", "abc", "5", "0", "1", "0", "5", // Invalid number, missing vertex, weight 0, then 0->1 (5)
            "2", "2", "2", "7", // Self-loop 2->2 (7)
            "4",              // Print matrix
            "5",              // Print adjacency list
            "6",              // Print degrees
            "3", "0", "1",    // Remove edge 0->1
            "3", "0", "1",    // Remove missing edge
            "0"               // Exit
        );

        Assert.Contains("Created an empty Directed, Weighted graph.", output);
        Assert.Contains("The graph is empty.", output);
        Assert.Contains("Invalid option. Please choose a number from 0 to 6.", output);
        Assert.Contains("Invalid number. Please enter a valid integer.", output);
        Assert.Contains("Vertex 5 does not exist.", output);
        Assert.Contains("Weight must be a positive integer", output);
        Assert.Contains("0 -> 1 (w: 5)", output);
        Assert.Contains("2 -> 2 (w: 7)", output);
        Assert.Contains("Vertex | In-Degree | Out-Degree", output);
        Assert.Contains("Removed edge 0 -> 1.", output);
        Assert.Contains("No edge exists for 0 -> 1.", output);
        Assert.Contains("Exiting program. Goodbye!", output);
    }

    [Fact]
    public void Main_UndirectedUnweighted_SkipsWeightPromptAndCountsSelfLoopAsTwo()
    {
        string output = RunConsoleSession(
            "2", // Undirected
            "2", // Unweighted
            "1", "1", // Insert vertices 0, 1
            "2", "0", "1", // Edge 0 -- 1 (no weight prompt)
            "2", "1", "1", // Self-loop 1 -- 1
            "4", // Matrix
            "5", // Adjacency list
            "6", // Degrees
            "0"  // Exit
        );

        Assert.Contains("Created an empty Undirected, Unweighted graph.", output);
        Assert.DoesNotContain("Enter edge weight", output);
        Assert.Contains("0 -> 1", output);
        Assert.Contains("1 -> 0, 1", output);
        Assert.Contains("Vertex | Degree", output);
        Assert.Contains("1 |      3", output);
        Assert.Contains("Exiting program. Goodbye!", output);
    }
}
