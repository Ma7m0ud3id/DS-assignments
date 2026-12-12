namespace GraphTraversal;

/// <summary>
/// Represents an undirected, unweighted graph using an adjacency list.
/// </summary>
public class Graph
{
    private readonly List<int>[] _adjacencyList;

    /// <summary>
    /// Gets the total number of vertices in the graph.
    /// </summary>
    public int VertexCount { get; }

    /// <summary>
    /// Initializes a new graph with the specified number of vertices (0-based).
    /// </summary>
    public Graph(int vertexCount)
    {
        if (vertexCount < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(vertexCount), "Vertex count cannot be negative.");
        }

        VertexCount = vertexCount;
        _adjacencyList = new List<int>[vertexCount];

        for (int i = 0; i < vertexCount; i++)
        {
            _adjacencyList[i] = new List<int>();
        }
    }

    /// <summary>
    /// Checks whether a vertex index is within valid bounds [0, VertexCount - 1].
    /// </summary>
    public bool IsValidVertex(int vertex)
    {
        return vertex >= 0 && vertex < VertexCount;
    }

    /// <summary>
    /// Adds an undirected edge between vertices u and v.
    /// </summary>
    public void AddEdge(int u, int v)
    {
        if (!IsValidVertex(u))
        {
            throw new ArgumentOutOfRangeException(nameof(u), $"Vertex {u} is out of range.");
        }

        if (!IsValidVertex(v))
        {
            throw new ArgumentOutOfRangeException(nameof(v), $"Vertex {v} is out of range.");
        }

        _adjacencyList[u].Add(v);
        if (u != v)
        {
            _adjacencyList[v].Add(u);
        }
    }

    /// <summary>
    /// Sorts each vertex's neighbor list in ascending order for predictable traversal output.
    /// </summary>
    public void SortNeighbors()
    {
        for (int i = 0; i < VertexCount; i++)
        {
            _adjacencyList[i].Sort();
        }
    }

    /// <summary>
    /// Prints the adjacency list of every vertex to the console.
    /// </summary>
    public void PrintAdjacencyList()
    {
        Console.WriteLine("Adjacency List:");
        if (VertexCount == 0)
        {
            Console.WriteLine("  (empty graph)");
            return;
        }

        for (int i = 0; i < VertexCount; i++)
        {
            string neighbors = _adjacencyList[i].Count > 0
                ? string.Join(" ", _adjacencyList[i])
                : "(none)";
            Console.WriteLine($"  {i} -> {neighbors}");
        }
    }

    /// <summary>
    /// Performs a recursive Depth-First Search starting from startVertex.
    /// </summary>
    public List<int> DfsRecursive(int startVertex)
    {
        if (!IsValidVertex(startVertex))
        {
            throw new ArgumentOutOfRangeException(nameof(startVertex), $"Start vertex {startVertex} is invalid.");
        }

        bool[] visited = new bool[VertexCount];
        List<int> visitOrder = new List<int>();

        DfsRecursiveHelper(startVertex, visited, visitOrder);
        return visitOrder;
    }

    /// <summary>
    /// Helper method that recursively visits reachable unvisited neighbors.
    /// </summary>
    private void DfsRecursiveHelper(int current, bool[] visited, List<int> visitOrder)
    {
        visited[current] = true;
        visitOrder.Add(current);

        foreach (int neighbor in _adjacencyList[current])
        {
            if (!visited[neighbor])
            {
                DfsRecursiveHelper(neighbor, visited, visitOrder);
            }
        }
    }

    /// <summary>
    /// Performs an iterative Depth-First Search using an explicit stack.
    /// Pushes neighbors in reverse order and marks visited on pop to match recursive DFS order.
    /// </summary>
    public List<int> DfsIterative(int startVertex)
    {
        if (!IsValidVertex(startVertex))
        {
            throw new ArgumentOutOfRangeException(nameof(startVertex), $"Start vertex {startVertex} is invalid.");
        }

        bool[] visited = new bool[VertexCount];
        List<int> visitOrder = new List<int>();
        Stack<int> stack = new Stack<int>();

        stack.Push(startVertex);

        while (stack.Count > 0)
        {
            int current = stack.Pop();

            if (visited[current])
            {
                continue;
            }

            visited[current] = true;
            visitOrder.Add(current);

            // Push neighbors in reverse order so the smallest neighbor is popped first.
            List<int> neighbors = _adjacencyList[current];
            for (int i = neighbors.Count - 1; i >= 0; i--)
            {
                int neighbor = neighbors[i];
                if (!visited[neighbor])
                {
                    stack.Push(neighbor);
                }
            }
        }

        return visitOrder;
    }

    /// <summary>
    /// Performs a Breadth-First Search using a queue starting from startVertex.
    /// </summary>
    public List<int> Bfs(int startVertex)
    {
        if (!IsValidVertex(startVertex))
        {
            throw new ArgumentOutOfRangeException(nameof(startVertex), $"Start vertex {startVertex} is invalid.");
        }

        bool[] visited = new bool[VertexCount];
        List<int> visitOrder = new List<int>();
        Queue<int> queue = new Queue<int>();

        visited[startVertex] = true;
        queue.Enqueue(startVertex);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();
            visitOrder.Add(current);

            foreach (int neighbor in _adjacencyList[current])
            {
                if (!visited[neighbor])
                {
                    visited[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }
        }

        return visitOrder;
    }

    /// <summary>
    /// Counts the number of connected components in the graph using BFS.
    /// </summary>
    public int CountConnectedComponents()
    {
        bool[] visited = new bool[VertexCount];
        int componentCount = 0;

        for (int vertex = 0; vertex < VertexCount; vertex++)
        {
            if (!visited[vertex])
            {
                componentCount++;
                MarkComponentWithBfs(vertex, visited);
            }
        }

        return componentCount;
    }

    /// <summary>
    /// Marks all vertices belonging to the same connected component as startVertex.
    /// </summary>
    private void MarkComponentWithBfs(int startVertex, bool[] visited)
    {
        Queue<int> queue = new Queue<int>();
        visited[startVertex] = true;
        queue.Enqueue(startVertex);

        while (queue.Count > 0)
        {
            int current = queue.Dequeue();

            foreach (int neighbor in _adjacencyList[current])
            {
                if (!visited[neighbor])
                {
                    visited[neighbor] = true;
                    queue.Enqueue(neighbor);
                }
            }
        }
    }
}
