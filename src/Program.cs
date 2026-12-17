using System.Diagnostics;

var catalog = new Catalog(10_000);
if (args.Contains("--measure"))
{
    var keys = Enumerable.Range(0, 2000).Select(i => i * 7919 % 10001).ToArray();
    Console.WriteLine($"Runtime {Environment.Version}, {keys.Length} lookups per round");
    Measure("scan", catalog.Scan, keys);
    Measure("index", catalog.Indexed, keys);
    return;
}

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
app.MapGet("/scan/{id:int}", (int id) => Respond(catalog.Scan(id)));
app.MapGet("/index/{id:int}", (int id) => Respond(catalog.Indexed(id)));
app.Run();

static IResult Respond(Item? item) => item is null ? Results.NotFound() : Results.Ok(item);

static void Measure(string label, Func<int, Item?> lookup, int[] keys)
{
    long Run()
    {
        long total = 0;
        foreach (var key in keys) total += lookup(key)?.Cents ?? 0;
        return total;
    }
    Run();
    var samples = new double[9];
    long checksum = 0;
    for (int i = 0; i < samples.Length; i++)
    {
        var start = Stopwatch.GetTimestamp();
        checksum = Run();
        samples[i] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    }
    Array.Sort(samples);
    Console.WriteLine($"{label}: median {samples[4]:F3} ms per round, checksum {checksum}");
}

public record Item(int Id, int Cents);

public sealed class Catalog
{
    private readonly Item[] items;
    private readonly Dictionary<int, Item> index;

    public Catalog(int count)
    {
        items = Enumerable.Range(1, count).Select(id => new Item(id, id * 3)).ToArray();
        index = items.ToDictionary(item => item.Id);
    }

    public Item? Scan(int key)
    {
        foreach (var item in items)
            if (item.Id == key) return item;
        return null;
    }

    public Item? Indexed(int key) => index.GetValueOrDefault(key);
}
