using CityMap;

namespace CityMap.Tests;

public class CityMapTests
{
    private static Graph CreateSampleGraph()
    {
        var graph = new Graph();
        graph.AddRoad("Cairo", "Alexandria", 220);
        graph.AddRoad("Cairo", "Tanta", 95);
        graph.AddRoad("Tanta", "Alexandria", 130);
        graph.AddRoad("Tanta", "Mansoura", 55);
        graph.AddRoad("Cairo", "Mansoura", 160);
        graph.AddRoad("Cairo", "Ismailia", 130);
        graph.AddRoad("Mansoura", "Damietta", 65);
        graph.AddRoad("Ismailia", "PortSaid", 85);
        return graph;
    }

    [Fact]
    public void AddRoad_AddsUndirectedWeightedEdges()
    {
        var graph = new Graph();

        bool added = graph.AddRoad("Cairo", "Tanta", 95);

        Assert.True(added);
        var adjacency = graph.GetAdjacencyList();
        Assert.Contains(("Tanta", 95), adjacency["Cairo"]);
        Assert.Contains(("Cairo", 95), adjacency["Tanta"]);
    }

    [Theory]
    [InlineData("", "Cairo", 50)]
    [InlineData("Cairo", "  ", 50)]
    [InlineData("Cairo", "Tanta", 0)]
    [InlineData("Cairo", "Tanta", -15)]
    [InlineData("Cairo", "cairo", 25)]
    public void AddRoad_InvalidInputs_ReturnsFalse(string city1, string city2, int distance)
    {
        var graph = new Graph();

        bool added = graph.AddRoad(city1, city2, distance);

        Assert.False(added);
    }

    [Fact]
    public void GetAllCities_ReturnsSortedUniqueCities()
    {
        Graph graph = CreateSampleGraph();

        List<string> cities = graph.GetAllCities();

        Assert.Equal(
            new[] { "Alexandria", "Cairo", "Damietta", "Ismailia", "Mansoura", "PortSaid", "Tanta" },
            cities);
    }

    [Fact]
    public void FindShortestRoute_CairoToDamietta_ReturnsExpectedPathAndDistance()
    {
        Graph graph = CreateSampleGraph();

        RouteResult result = graph.FindShortestRoute("Cairo", "Damietta");

        Assert.True(result.Found);
        Assert.Equal(new[] { "Cairo", "Tanta", "Mansoura", "Damietta" }, result.Path);
        Assert.Equal(215, result.TotalDistance);
    }

    [Fact]
    public void FindShortestRoute_IsUndirectedAndSymmetric()
    {
        Graph graph = CreateSampleGraph();

        RouteResult result = graph.FindShortestRoute("Damietta", "Cairo");

        Assert.True(result.Found);
        Assert.Equal(new[] { "Damietta", "Mansoura", "Tanta", "Cairo" }, result.Path);
        Assert.Equal(215, result.TotalDistance);
    }

    [Fact]
    public void FindShortestRoute_PrefersShorterDirectEdgeOverLongerDetour()
    {
        Graph graph = CreateSampleGraph();

        RouteResult result = graph.FindShortestRoute("Cairo", "Alexandria");

        Assert.True(result.Found);
        Assert.Equal(new[] { "Cairo", "Alexandria" }, result.Path);
        Assert.Equal(220, result.TotalDistance);
    }

    [Fact]
    public void FindShortestRoute_IsCaseInsensitiveAndPreservesCanonicalNames()
    {
        Graph graph = CreateSampleGraph();

        RouteResult result = graph.FindShortestRoute("  cAiRo ", "dAmIeTtA");

        Assert.True(result.Found);
        Assert.Equal(new[] { "Cairo", "Tanta", "Mansoura", "Damietta" }, result.Path);
        Assert.Equal(215, result.TotalDistance);
    }

    [Fact]
    public void FindShortestRoute_UnknownCity_ReturnsNotFoundWithMessage()
    {
        Graph graph = CreateSampleGraph();

        RouteResult missingStart = graph.FindShortestRoute("Giza", "Cairo");
        RouteResult missingDest = graph.FindShortestRoute("Cairo", "Luxor");

        Assert.False(missingStart.Found);
        Assert.Contains("Giza", missingStart.Message);
        Assert.False(missingDest.Found);
        Assert.Contains("Luxor", missingDest.Message);
    }

    [Fact]
    public void FindShortestRoute_SameCity_ReturnsNotFoundWithZeroDistanceMessage()
    {
        Graph graph = CreateSampleGraph();

        RouteResult result = graph.FindShortestRoute("Cairo", "cairo");

        Assert.False(result.Found);
        Assert.Contains("same city", result.Message, StringComparison.OrdinalIgnoreCase);
        Assert.Contains("0", result.Message);
    }

    [Fact]
    public void FindShortestRoute_DisconnectedCities_ReturnsNoRoute()
    {
        var graph = new Graph();
        graph.AddRoad("Cairo", "Giza", 20);
        graph.AddRoad("Aswan", "Luxor", 220);

        RouteResult result = graph.FindShortestRoute("Cairo", "Aswan");

        Assert.False(result.Found);
        Assert.Contains("No route exists", result.Message);
    }

    [Fact]
    public void LoadGraphFromFile_MissingFile_ReturnsFalse()
    {
        var graph = new Graph();
        string missingPath = Path.Combine(Path.GetTempPath(), $"missing_{Guid.NewGuid():N}.txt");
        using var log = new StringWriter();

        bool loaded = Program.LoadGraphFromFile(missingPath, graph, log);

        Assert.False(loaded);
        Assert.Empty(graph.GetAllCities());
        Assert.Contains("was not found", log.ToString());
    }

    [Fact]
    public void LoadGraphFromFile_SampleCitiesFile_LoadsAllCitiesAndFindsRoute()
    {
        var graph = new Graph();

        bool loaded = Program.LoadGraphFromFile("cities.txt", graph, TextWriter.Null);
        RouteResult result = graph.FindShortestRoute("Cairo", "Damietta");

        Assert.True(loaded);
        Assert.Equal(7, graph.GetAllCities().Count);
        Assert.True(result.Found);
        Assert.Equal(215, result.TotalDistance);
    }

    [Fact]
    public void LoadGraphFromFile_SkipsInvalidLinesAndLoadsValidOnes()
    {
        string tempFile = Path.Combine(Path.GetTempPath(), $"citymap_test_{Guid.NewGuid():N}.txt");
        try
        {
            File.WriteAllLines(tempFile, new[]
            {
                "",
                "BadFormatOnlyTwoWords",
                "Too Many Words Here 100",
                "Cairo Tanta abc",
                "Cairo Tanta 0",
                "Cairo Tanta -45",
                "Cairo cairo 10",
                "Cairo Giza 20",
                "Aswan Luxor 220"
            });

            var graph = new Graph();
            using var log = new StringWriter();
            bool loaded = Program.LoadGraphFromFile(tempFile, graph, log);

            Assert.True(loaded);
            Assert.Equal(new[] { "Aswan", "Cairo", "Giza", "Luxor" }, graph.GetAllCities());
            Assert.True(graph.FindShortestRoute("Cairo", "Giza").Found);
            Assert.False(graph.FindShortestRoute("Cairo", "Aswan").Found);
            Assert.Contains("Warning (line 2)", log.ToString());
        }
        finally
        {
            if (File.Exists(tempFile))
            {
                File.Delete(tempFile);
            }
        }
    }
}
