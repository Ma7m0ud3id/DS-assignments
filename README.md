# Data Structures Graph Assignments

## Requirement

- .NET 10 SDK (all three projects target `net10.0`).

## 1-GraphADT

This console app implements a Graph ADT backed by a 2D adjacency matrix.

Run it from the root folder:

```powershell
dotnet run --project 1-GraphADT
```

When it starts, pick `1` or `2` to choose Directed or Undirected, then `1` or `2` for Weighted or Unweighted. After that, use the menu (`1` Insert vertex, `2` Insert edge, `3` Remove edge, `4` Print adjacency matrix, `5` Print adjacency list, `6` Print degrees, `0` Exit). Vertices are numbered starting from `0`, and weights must be positive integers.

## 2-GraphTraversal

This console app loads an undirected, unweighted graph into an adjacency list and runs DFS, BFS, and connected-components counting.

Run it from the root folder with the default graph file (`graph.txt`) or the second sample (`other_graph.txt`):

```powershell
dotnet run --project 2-GraphTraversal -- 2-GraphTraversal/graph.txt
```

You can also go into the folder so it picks up `graph.txt` automatically:

```powershell
cd 2-GraphTraversal
dotnet run
```

To use the other sample file from inside `2-GraphTraversal`, run `dotnet run -- other_graph.txt`.

Use the menu to print the adjacency list (`1`), run recursive DFS (`2`), iterative DFS with a stack (`3`), BFS with a queue (`4`), count connected components (`5`), or exit (`0`). For traversals, enter a start vertex from `0` to `vertexCount - 1`.

Input file format (`graph.txt` / `other_graph.txt`):
- First non-empty line: `<vertexCount> <edgeCount>`
- Remaining lines: `<u> <v>` for each edge (zero-based vertex indices, matching `edgeCount`)

Example:

```text
6 7
0 1
0 2
```

## 3-CityMap

This console app loads a weighted undirected map of cities and uses Dijkstra's algorithm to find the shortest route between two cities.

Run it from the root folder (`cities.txt` is copied to the output folder automatically):

```powershell
dotnet run --project 3-CityMap
```

To load a different map file from the root folder, pass its path:

```powershell
dotnet run --project 3-CityMap -- path/to/map.txt
```

Use the menu to print all cities (`1`), print the adjacency list with distances (`2`), find the shortest route between a start and destination city (`3`, case-insensitive city names), or exit (`0`).

Input file format (`cities.txt`):
- Each non-empty line: `<City1> <City2> <distance>`
- `distance` must be a positive integer, and `City1` and `City2` cannot be the same; invalid lines print a warning and are skipped.

Example:

```text
Cairo Alexandria 220
Cairo Tanta 95
```
