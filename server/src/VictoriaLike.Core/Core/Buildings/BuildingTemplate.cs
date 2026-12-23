namespace VictoriaLike.Core.Core.Buildings;

public sealed class BuildingTemplate
{
    public required string Type { get; init; }
    public decimal Cost { get; init; }
    public int BuildTicks { get; init; }
    public decimal InfrastructureDelta { get; init; }
    public Dictionary<string, decimal> OutputPerTick { get; init; } = new();
    public FactoryBuildTemplate? Factory { get; init; }
}

public sealed class FactoryBuildTemplate
{
    public required string Type { get; init; }
    public Dictionary<string, decimal> InputGoods { get; init; } = new();
    public required string OutputGood { get; init; }
    public decimal OutputPerTick { get; init; }
}

public static class BuildingTemplates
{
    public static readonly IReadOnlyDictionary<string, BuildingTemplate> All =
        new Dictionary<string, BuildingTemplate>(StringComparer.OrdinalIgnoreCase)
        {
            ["railroad"] = new()
            {
                Type = "railroad",
                Cost = 500m,
                BuildTicks = 45,
                InfrastructureDelta = 0.20m
            },
            ["tools_factory"] = new()
            {
                Type = "tools_factory",
                Cost = 1_200m,
                BuildTicks = 90,
                OutputPerTick = new() { ["tools"] = 1.0m },
                Factory = new FactoryBuildTemplate
                {
                    Type = "tools_factory",
                    InputGoods = new() { ["iron"] = 0.5m, ["coal"] = 0.2m },
                    OutputGood = "tools",
                    OutputPerTick = 1.0m
                }
            },
            ["cement_factory"] = new()
            {
                Type = "cement_factory",
                Cost = 1_000m,
                BuildTicks = 75,
                OutputPerTick = new() { ["cement"] = 1.0m },
                Factory = new FactoryBuildTemplate
                {
                    Type = "cement_factory",
                    InputGoods = new() { ["coal"] = 0.4m },
                    OutputGood = "cement",
                    OutputPerTick = 1.0m
                }
            },
            // Consumer chain, sized like the scenarios' level-1 factories (4-6 a day).
            ["textile_mill"] = new()
            {
                Type = "textile_mill",
                Cost = 1_000m,
                BuildTicks = 75,
                OutputPerTick = new() { ["fabric"] = 4.0m },
                Factory = new FactoryBuildTemplate
                {
                    Type = "textile_mill",
                    InputGoods = new() { ["cotton"] = 1.0m },
                    OutputGood = "fabric",
                    OutputPerTick = 4.0m
                }
            },
            ["clothes_factory"] = new()
            {
                Type = "clothes_factory",
                Cost = 1_100m,
                BuildTicks = 80,
                OutputPerTick = new() { ["clothes"] = 4.0m },
                Factory = new FactoryBuildTemplate
                {
                    Type = "clothes_factory",
                    InputGoods = new() { ["fabric"] = 1.0m },
                    OutputGood = "clothes",
                    OutputPerTick = 4.0m
                }
            },
            ["furniture_factory"] = new()
            {
                Type = "furniture_factory",
                Cost = 1_000m,
                BuildTicks = 75,
                OutputPerTick = new() { ["furniture"] = 4.0m },
                Factory = new FactoryBuildTemplate
                {
                    Type = "furniture_factory",
                    InputGoods = new() { ["timber"] = 1.0m },
                    OutputGood = "furniture",
                    OutputPerTick = 4.0m
                }
            },
            ["liquor_distillery"] = new()
            {
                Type = "liquor_distillery",
                Cost = 900m,
                BuildTicks = 60,
                OutputPerTick = new() { ["liquor"] = 4.0m },
                Factory = new FactoryBuildTemplate
                {
                    Type = "liquor_distillery",
                    InputGoods = new() { ["grain"] = 1.0m },
                    OutputGood = "liquor",
                    OutputPerTick = 4.0m
                }
            },
        };
}
