namespace GraphADT;

/// <summary>
/// Represents a Graph ADT backed solely by a 2D adjacency matrix.
/// Supports directed/undirected and weighted/unweighted graphs.
/// </summary>
public class Graph
{
    private int[,] matrix;
    private int vertexCount;

    /// <summary>
    /// Gets whether the graph is directed.
    /// </summary>
    public bool IsDirected { get; }

    /// <summary>
    /// Gets whether the graph is weighted.
    /// </summary>
    public bool IsWeighted { get; }

    /// <summary>
    /// Gets the current number of vertices in the graph (numbered 0 to VertexCount - 1).
    /// </summary>
    public int VertexCount => vertexCount;

    /// <summary>
    /// Initializes a new empty graph with the specified type.
    /// </summary>
    public Graph(bool isDirected, bool isWeighted)
    {
        IsDirected = isDirected;
        IsWeighted = isWeighted;
        vertexCount = 0;
        matrix = new int[0, 0];
    }

    /// <summary>
    /// Checks whether a vertex index exists in the graph.
    /// </summary>
    public bool HasVertex(int vertex)
    {
        return vertex >= 0 && vertex < vertexCount;
    }

    /// <summary>
    /// Checks whether an edge exists from vertex u to vertex v.
    /// </summary>
    public bool HasEdge(int u, int v)
    {
        if (!HasVertex(u) || !HasVertex(v))
        {
            return false;
        }

        return matrix[u, v] != 0;
    }

    /// <summary>
    /// Gets the value stored in the adjacency matrix at [u, v] (0 means no edge).
    /// </summary>
    public int GetEdgeWeight(int u, int v)
    {
        if (!HasVertex(u) || !HasVertex(v))
        {
            return 0;
        }

        return matrix[u, v];
    }

    /// <summary>
    /// Inserts a new vertex at the next index by resizing the adjacency matrix
    /// and copying all existing edges. Returns the new vertex index.
    /// </summary>
    public int InsertVertex()
    {
        int newSize = vertexCount + 1;
        int[,] newMatrix = new int[newSize, newSize];

        // Copy existing edges into the resized matrix.
        for (int i = 0; i < vertexCount; i++)
        {
            for (int j = 0; j < vertexCount; j++)
            {
                newMatrix[i, j] = matrix[i, j];
            }
        }

        matrix = newMatrix;
        vertexCount = newSize;
        return vertexCount - 1;
    }

    /// <summary>
    /// Inserts or updates an edge from u to v.
    /// Unweighted graphs always store 1; weighted graphs require a positive integer weight.
    /// For undirected graphs, both [u, v] and [v, u] are updated.
    /// </summary>
    public bool InsertEdge(int u, int v, int weight = 1)
    {
        if (!HasVertex(u) || !HasVertex(v))
        {
            return false;
        }

        if (IsWeighted && weight <= 0)
        {
            return false;
        }

        int storedWeight = IsWeighted ? weight : 1;
        matrix[u, v] = storedWeight;

        if (!IsDirected)
        {
            matrix[v, u] = storedWeight;
        }

        return true;
    }

    /// <summary>
    /// Removes an existing edge between u and v by setting its matrix entry to 0.
    /// Returns false if either vertex is invalid or the edge does not exist.
    /// </summary>
    public bool RemoveEdge(int u, int v)
    {
        if (!HasVertex(u) || !HasVertex(v))
        {
            return false;
        }

        if (matrix[u, v] == 0)
        {
            return false;
        }

        matrix[u, v] = 0;

        if (!IsDirected)
        {
            matrix[v, u] = 0;
        }

        return true;
    }

    /// <summary>
    /// Generates the adjacency list entries for a given vertex directly from the matrix.
    /// </summary>
    public List<(int Neighbor, int Weight)> GetNeighbors(int vertex)
    {
        var neighbors = new List<(int Neighbor, int Weight)>();

        if (!HasVertex(vertex))
        {
            return neighbors;
        }

        for (int j = 0; j < vertexCount; j++)
        {
            if (matrix[vertex, j] != 0)
            {
                neighbors.Add((j, matrix[vertex, j]));
            }
        }

        return neighbors;
    }

    /// <summary>
    /// Calculates the in-degree of a vertex (incoming edges, including self-loops as 1).
    /// </summary>
    public int GetInDegree(int vertex)
    {
        if (!HasVertex(vertex))
        {
            return 0;
        }

        int inDegree = 0;
        for (int i = 0; i < vertexCount; i++)
        {
            if (matrix[i, vertex] != 0)
            {
                inDegree++;
            }
        }

        return inDegree;
    }

    /// <summary>
    /// Calculates the out-degree of a vertex (outgoing edges, including self-loops as 1).
    /// </summary>
    public int GetOutDegree(int vertex)
    {
        if (!HasVertex(vertex))
        {
            return 0;
        }

        int outDegree = 0;
        for (int j = 0; j < vertexCount; j++)
        {
            if (matrix[vertex, j] != 0)
            {
                outDegree++;
            }
        }

        return outDegree;
    }

    /// <summary>
    /// Calculates the total degree of a vertex in an undirected graph.
    /// A self-loop adds 2 to the degree.
    /// </summary>
    public int GetDegree(int vertex)
    {
        if (!HasVertex(vertex))
        {
            return 0;
        }

        int degree = 0;
        for (int j = 0; j < vertexCount; j++)
        {
            if (matrix[vertex, j] != 0)
            {
                degree += (j == vertex) ? 2 : 1;
            }
        }

        return degree;
    }
}
