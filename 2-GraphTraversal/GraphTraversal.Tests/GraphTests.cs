using GraphTraversal;

namespace GraphTraversal.Tests;

public class GraphTests
{
    private static Graph CreateSampleGraph()
    {
        Graph graph = new Graph(6);
        graph.AddEdge(0, 1);
        graph.AddEdge(0, 2);
        graph.AddEdge(1, 3);
        graph.AddEdge(1, 4);
        graph.AddEdge(2, 4);
        graph.AddEdge(3, 5);
        graph.AddEdge(4, 5);
        graph.SortNeighbors();
        return graph;
    }

    [Fact]
    public void SampleGraph_FromVertex0_MatchesExpectedTraversalsAndComponents()
    {
        Graph graph = CreateSampleGraph();

        List<int> dfsRecursive = graph.DfsRecursive(0);
        List<int> dfsIterative = graph.DfsIterative(0);
        List<int> bfs = graph.Bfs(0);
        int components = graph.CountConnectedComponents();

        Assert.Equal([0, 1, 3, 5, 4, 2], dfsRecursive);
        Assert.Equal([0, 1, 3, 5, 4, 2], dfsIterative);
        Assert.Equal([0, 1, 2, 3, 4, 5], bfs);
        Assert.Equal(1, components);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    public void SampleGraph_DfsIterativeMatchesDfsRecursive_ForEveryStartVertex(int startVertex)
    {
        Graph graph = CreateSampleGraph();

        List<int> recursive = graph.DfsRecursive(startVertex);
        List<int> iterative = graph.DfsIterative(startVertex);

        Assert.Equal(recursive, iterative);
    }

    [Fact]
    public void DisconnectedGraph_CountsComponentsAndVisitsOnlyReachableVertices()
    {
        Graph graph = new Graph(8);
        graph.AddEdge(0, 1);
        graph.AddEdge(0, 2);
        graph.AddEdge(1, 2);
        graph.AddEdge(3, 4);
        graph.AddEdge(5, 6);
        graph.SortNeighbors();

        Assert.Equal(4, graph.CountConnectedComponents());
        Assert.Equal([0, 1, 2], graph.DfsRecursive(0));
        Assert.Equal([0, 1, 2], graph.DfsIterative(0));
        Assert.Equal([3, 4], graph.Bfs(3));
        Assert.Equal([7], graph.Bfs(7));
    }

    [Fact]
    public void InvalidVertices_ThrowArgumentOutOfRangeException()
    {
        Graph graph = new Graph(3);

        Assert.False(graph.IsValidVertex(-1));
        Assert.True(graph.IsValidVertex(0));
        Assert.False(graph.IsValidVertex(3));

        Assert.Throws<ArgumentOutOfRangeException>(() => new Graph(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => graph.AddEdge(-1, 0));
        Assert.Throws<ArgumentOutOfRangeException>(() => graph.AddEdge(0, 3));
        Assert.Throws<ArgumentOutOfRangeException>(() => graph.DfsRecursive(5));
        Assert.Throws<ArgumentOutOfRangeException>(() => graph.DfsIterative(-1));
        Assert.Throws<ArgumentOutOfRangeException>(() => graph.Bfs(3));
    }

    [Fact]
    public void LoadGraphFromFile_ValidDefaultAndOtherGraphFiles_LoadSuccessfully()
    {
        string projectDir = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "..", "..", "..", ".."));
        string defaultFile = Path.Combine(projectDir, "graph.txt");
        string otherFile = Path.Combine(projectDir, "other_graph.txt");

        Graph? defaultGraph = Program.LoadGraphFromFile(defaultFile);
        Graph? otherGraph = Program.LoadGraphFromFile(otherFile);

        Assert.NotNull(defaultGraph);
        Assert.Equal(6, defaultGraph.VertexCount);
        Assert.Equal(1, defaultGraph.CountConnectedComponents());
        Assert.Equal([0, 1, 3, 5, 4, 2], defaultGraph.DfsRecursive(0));

        Assert.NotNull(otherGraph);
        Assert.Equal(8, otherGraph.VertexCount);
        Assert.Equal(4, otherGraph.CountConnectedComponents());
    }

    [Theory]
    [InlineData("", "The file is empty.")]
    [InlineData("not_a_number 2\n0 1\n", "must contain two integers")]
    [InlineData("4 2\n0 1\n2 abc\n", "Badly formatted edge")]
    [InlineData("4 2\n0 1\n2 5\n", "Invalid vertex")]
    [InlineData("4 3\n0 1\n1 2\n", "Expected 3 edge(s), but found 2.")]
    [InlineData("-1 0\n", "cannot have negative")]
    public void LoadGraphFromFile_MalformedOrInvalidInput_ReturnsNullWithoutCrashing(
        string content,
        string expectedError)
    {
        string tempFile = Path.GetTempFileName();
        TextWriter originalOut = Console.Out;
        using StringWriter capturedOut = new StringWriter();

        try
        {
            File.WriteAllText(tempFile, content);
            Console.SetOut(capturedOut);

            Graph? graph = Program.LoadGraphFromFile(tempFile);

            Assert.Null(graph);
            Assert.Contains(expectedError, capturedOut.ToString());
        }
        finally
        {
            Console.SetOut(originalOut);
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }

    [Fact]
    public void ResolveFilePath_MissingFile_ReturnsNull()
    {
        Assert.Null(Program.ResolveFilePath("definitely_missing_graph_file_12345.txt"));
    }
}
