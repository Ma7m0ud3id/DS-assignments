namespace GraphADT.Tests;

public class GraphTests
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void NewGraph_StartsEmptyWithExpectedFlags(bool isDirected, bool isWeighted)
    {
        var graph = new Graph(isDirected, isWeighted);

        Assert.Equal(isDirected, graph.IsDirected);
        Assert.Equal(isWeighted, graph.IsWeighted);
        Assert.Equal(0, graph.VertexCount);
        Assert.False(graph.HasVertex(0));
        Assert.False(graph.HasEdge(0, 0));
        Assert.Equal(0, graph.GetEdgeWeight(0, 0));
        Assert.Empty(graph.GetNeighbors(0));
        Assert.Equal(0, graph.GetInDegree(0));
        Assert.Equal(0, graph.GetOutDegree(0));
        Assert.Equal(0, graph.GetDegree(0));
    }

    [Fact]
    public void HasVertex_ReturnsTrueOnlyForValidIndices()
    {
        var graph = new Graph(isDirected: false, isWeighted: false);
        graph.InsertVertex();
        graph.InsertVertex();

        Assert.False(graph.HasVertex(-1));
        Assert.True(graph.HasVertex(0));
        Assert.True(graph.HasVertex(1));
        Assert.False(graph.HasVertex(2));
    }

    [Fact]
    public void InsertVertex_ResizesMatrixAndPreservesExistingEdges_DirectedWeighted()
    {
        var graph = new Graph(isDirected: true, isWeighted: true);
        Assert.Equal(0, graph.InsertVertex());
        Assert.Equal(1, graph.InsertVertex());
        Assert.True(graph.InsertEdge(0, 1, 15));
        Assert.True(graph.InsertEdge(1, 1, 7));

        int v2 = graph.InsertVertex();

        Assert.Equal(2, v2);
        Assert.Equal(3, graph.VertexCount);
        Assert.Equal(15, graph.GetEdgeWeight(0, 1));
        Assert.Equal(0, graph.GetEdgeWeight(1, 0));
        Assert.Equal(7, graph.GetEdgeWeight(1, 1));
        Assert.Equal(0, graph.GetEdgeWeight(0, 2));
        Assert.Equal(0, graph.GetEdgeWeight(2, 2));
    }

    [Fact]
    public void InsertVertex_ResizesMatrixAndPreservesExistingEdges_UndirectedUnweighted()
    {
        var graph = new Graph(isDirected: false, isWeighted: false);
        graph.InsertVertex();
        graph.InsertVertex();
        Assert.True(graph.InsertEdge(0, 1));

        int v2 = graph.InsertVertex();

        Assert.Equal(2, v2);
        Assert.Equal(3, graph.VertexCount);
        Assert.True(graph.HasEdge(0, 1));
        Assert.True(graph.HasEdge(1, 0));
        Assert.Equal(1, graph.GetEdgeWeight(0, 1));
        Assert.False(graph.HasEdge(0, 2));
    }

    [Fact]
    public void InsertEdge_Unweighted_AlwaysStoresOne()
    {
        var graph = new Graph(isDirected: true, isWeighted: false);
        graph.InsertVertex();
        graph.InsertVertex();

        Assert.True(graph.InsertEdge(0, 1, 99));
        Assert.Equal(1, graph.GetEdgeWeight(0, 1));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(-50)]
    public void InsertEdge_Weighted_RejectsNonPositiveWeights(int invalidWeight)
    {
        var graph = new Graph(isDirected: true, isWeighted: true);
        graph.InsertVertex();
        graph.InsertVertex();

        Assert.False(graph.InsertEdge(0, 1, invalidWeight));
        Assert.False(graph.HasEdge(0, 1));
        Assert.Equal(0, graph.GetEdgeWeight(0, 1));
    }

    [Fact]
    public void InsertEdge_Weighted_UpdatesExistingWeight()
    {
        var graph = new Graph(isDirected: false, isWeighted: true);
        graph.InsertVertex();
        graph.InsertVertex();

        Assert.True(graph.InsertEdge(0, 1, 4));
        Assert.True(graph.InsertEdge(0, 1, 11));

        Assert.Equal(11, graph.GetEdgeWeight(0, 1));
        Assert.Equal(11, graph.GetEdgeWeight(1, 0));
    }

    [Theory]
    [InlineData(-1, 0)]
    [InlineData(0, -1)]
    [InlineData(0, 2)]
    [InlineData(2, 0)]
    public void InsertEdge_InvalidVertices_ReturnsFalse(int u, int v)
    {
        var graph = new Graph(isDirected: true, isWeighted: true);
        graph.InsertVertex();
        graph.InsertVertex();

        Assert.False(graph.InsertEdge(u, v, 5));
    }

    [Fact]
    public void InsertEdge_Directed_UpdatesOnlyOneDirection()
    {
        var graph = new Graph(isDirected: true, isWeighted: true);
        graph.InsertVertex();
        graph.InsertVertex();

        Assert.True(graph.InsertEdge(0, 1, 8));

        Assert.True(graph.HasEdge(0, 1));
        Assert.Equal(8, graph.GetEdgeWeight(0, 1));
        Assert.False(graph.HasEdge(1, 0));
        Assert.Equal(0, graph.GetEdgeWeight(1, 0));
    }

    [Fact]
    public void RemoveEdge_Directed_RemovesOnlySpecifiedDirection()
    {
        var graph = new Graph(isDirected: true, isWeighted: true);
        graph.InsertVertex();
        graph.InsertVertex();
        graph.InsertEdge(0, 1, 5);
        graph.InsertEdge(1, 0, 9);

        Assert.True(graph.RemoveEdge(0, 1));
        Assert.False(graph.HasEdge(0, 1));
        Assert.True(graph.HasEdge(1, 0));
        Assert.Equal(9, graph.GetEdgeWeight(1, 0));
    }

    [Fact]
    public void RemoveEdge_Undirected_RemovesBothDirections()
    {
        var graph = new Graph(isDirected: false, isWeighted: false);
        graph.InsertVertex();
        graph.InsertVertex();
        graph.InsertEdge(0, 1);

        Assert.True(graph.RemoveEdge(1, 0));
        Assert.False(graph.HasEdge(0, 1));
        Assert.False(graph.HasEdge(1, 0));
    }

    [Fact]
    public void RemoveEdge_MissingOrInvalid_ReturnsFalse()
    {
        var graph = new Graph(isDirected: false, isWeighted: false);
        graph.InsertVertex();
        graph.InsertVertex();

        Assert.False(graph.RemoveEdge(0, 1));
        Assert.False(graph.RemoveEdge(-1, 0));
        Assert.False(graph.RemoveEdge(0, 5));
    }

    [Fact]
    public void RemoveEdge_SelfLoop_ResetsMatrixAndDegrees()
    {
        var graph = new Graph(isDirected: false, isWeighted: false);
        graph.InsertVertex();
        graph.InsertEdge(0, 0);
        Assert.Equal(2, graph.GetDegree(0));

        Assert.True(graph.RemoveEdge(0, 0));
        Assert.False(graph.HasEdge(0, 0));
        Assert.Equal(0, graph.GetDegree(0));
    }

    [Fact]
    public void GetNeighbors_ReturnsOrderedNeighborsWithWeights()
    {
        var graph = new Graph(isDirected: true, isWeighted: true);
        graph.InsertVertex();
        graph.InsertVertex();
        graph.InsertVertex();
        graph.InsertEdge(0, 2, 12);
        graph.InsertEdge(0, 1, 5);
        graph.InsertEdge(0, 0, 3);

        var neighbors0 = graph.GetNeighbors(0);
        var neighbors1 = graph.GetNeighbors(1);
        var invalidNeighbors = graph.GetNeighbors(99);

        Assert.Equal(new List<(int, int)> { (0, 3), (1, 5), (2, 12) }, neighbors0);
        Assert.Empty(neighbors1);
        Assert.Empty(invalidNeighbors);
    }

    [Fact]
    public void Degrees_DirectedGraph_IncludesSelfLoopAsOneInAndOneOut()
    {
        var graph = new Graph(isDirected: true, isWeighted: true);
        graph.InsertVertex();
        graph.InsertVertex();
        graph.InsertVertex();

        graph.InsertEdge(0, 1, 5);
        graph.InsertEdge(0, 2, 12);
        graph.InsertEdge(1, 2, 3);
        graph.InsertEdge(2, 2, 7);

        Assert.Equal(0, graph.GetInDegree(0));
        Assert.Equal(2, graph.GetOutDegree(0));

        Assert.Equal(1, graph.GetInDegree(1));
        Assert.Equal(1, graph.GetOutDegree(1));

        Assert.Equal(3, graph.GetInDegree(2));
        Assert.Equal(1, graph.GetOutDegree(2));
    }

    [Fact]
    public void Degrees_UndirectedGraph_SelfLoopAddsTwo()
    {
        var graph = new Graph(isDirected: false, isWeighted: false);
        graph.InsertVertex();
        graph.InsertVertex();
        graph.InsertVertex();

        graph.InsertEdge(0, 1);
        graph.InsertEdge(0, 2);
        graph.InsertEdge(1, 2);
        graph.InsertEdge(2, 2);

        Assert.Equal(2, graph.GetDegree(0));
        Assert.Equal(2, graph.GetDegree(1));
        Assert.Equal(4, graph.GetDegree(2));
    }
}
