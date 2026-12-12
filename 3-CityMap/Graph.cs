namespace CityMap;

/// <summary>
/// Represents the result of a shortest-path search between two cities.
/// </summary>
public class RouteResult
{
    public bool Found { get; init; }
    public List<string> Path { get; init; } = new();
    public int TotalDistance { get; init; }
    public string Message { get; init; } = string.Empty;
}

/// <summary>
/// Weighted undirected graph implemented with an adjacency list and Dijkstra's algorithm.
/// </summary>
public class Graph
{
    // Maps each city name (case-insensitive) to its list of (neighbor, distance) edges.
    private readonly Dictionary<string, List<(string Neighbor, int Distance)>> _adjacencyList =
        new(StringComparer.OrdinalIgnoreCase);

    // Keeps the original casing of each city name as first loaded from the file.
    private readonly Dictionary<string, string> _canonicalNames =
        new(StringComparer.OrdinalIgnoreCase);

    // Ensures a city exists in the graph and returns its stored canonical name.
    private string GetOrAddCity(string cityName)
    {
        if (_canonicalNames.TryGetValue(cityName, out string? existingName))
        {
            return existingName;
        }

        _canonicalNames[cityName] = cityName;
        _adjacencyList[cityName] = new List<(string Neighbor, int Distance)>();
        return cityName;
    }

    // Adds a two-way (undirected) road with a positive distance between two cities.
    public bool AddRoad(string city1, string city2, int distance)
    {
        if (string.IsNullOrWhiteSpace(city1) || string.IsNullOrWhiteSpace(city2) || distance <= 0)
        {
            return false;
        }

        string name1 = GetOrAddCity(city1.Trim());
        string name2 = GetOrAddCity(city2.Trim());

        if (string.Equals(name1, name2, StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        _adjacencyList[name1].Add((name2, distance));
        _adjacencyList[name2].Add((name1, distance));
        return true;
    }

    // Checks whether a city exists in the graph (case-insensitive).
    public bool ContainsCity(string cityName)
    {
        return !string.IsNullOrWhiteSpace(cityName) && _adjacencyList.ContainsKey(cityName.Trim());
    }

    // Returns all cities in alphabetical order.
    public List<string> GetAllCities()
    {
        List<string> cities = new(_canonicalNames.Values);
        cities.Sort(StringComparer.OrdinalIgnoreCase);
        return cities;
    }

    // Returns a snapshot of the adjacency list for display.
    public IReadOnlyDictionary<string, List<(string Neighbor, int Distance)>> GetAdjacencyList()
    {
        return _adjacencyList;
    }

    // Finds the shortest route between two cities using Dijkstra's algorithm.
    public RouteResult FindShortestRoute(string startCity, string destinationCity)
    {
        string startInput = startCity?.Trim() ?? string.Empty;
        string destinationInput = destinationCity?.Trim() ?? string.Empty;

        if (!_canonicalNames.TryGetValue(startInput, out string? start))
        {
            return new RouteResult
            {
                Found = false,
                Message = $"City '{startInput}' was not found in the map."
            };
        }

        if (!_canonicalNames.TryGetValue(destinationInput, out string? destination))
        {
            return new RouteResult
            {
                Found = false,
                Message = $"City '{destinationInput}' was not found in the map."
            };
        }

        if (string.Equals(start, destination, StringComparison.OrdinalIgnoreCase))
        {
            return new RouteResult
            {
                Found = false,
                Message = $"Start and destination are the same city ({start}). Total distance is 0."
            };
        }

        // Initialize shortest known distances to infinity, except the starting city (0).
        var distances = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var previous = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

        foreach (string city in _canonicalNames.Values)
        {
            distances[city] = int.MaxValue;
            previous[city] = null;
        }

        distances[start] = 0;

        // PriorityQueue orders cities by smallest current distance from start.
        var queue = new PriorityQueue<string, int>();
        queue.Enqueue(start, 0);

        while (queue.TryDequeue(out string? current, out int currentDistance))
        {
            // Ignore outdated queue entries when a shorter path was already processed.
            if (currentDistance > distances[current])
            {
                continue;
            }

            // Stop early once we reach the destination with its minimum distance.
            if (string.Equals(current, destination, StringComparison.OrdinalIgnoreCase))
            {
                break;
            }

            foreach (var (neighbor, weight) in _adjacencyList[current])
            {
                int newDistance = currentDistance + weight;

                if (newDistance < distances[neighbor])
                {
                    distances[neighbor] = newDistance;
                    previous[neighbor] = current;
                    queue.Enqueue(neighbor, newDistance);
                }
            }
        }

        // If destination distance stayed infinity, no path connects the two cities.
        if (distances[destination] == int.MaxValue)
        {
            return new RouteResult
            {
                Found = false,
                Message = $"No route exists between {start} and {destination}."
            };
        }

        // Reconstruct the route from destination back to start.
        var path = new List<string>();
        string? step = destination;
        while (step != null)
        {
            path.Add(step);
            step = previous[step];
        }

        path.Reverse();

        return new RouteResult
        {
            Found = true,
            Path = path,
            TotalDistance = distances[destination],
            Message = "Route found."
        };
    }
}
