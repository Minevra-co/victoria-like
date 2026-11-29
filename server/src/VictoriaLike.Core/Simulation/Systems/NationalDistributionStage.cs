using VictoriaLike.Core.Simulation.TickPipeline;

namespace VictoriaLike.Core.Simulation.Systems;

public sealed class NationalDistributionStage : ISimulationStage
{
    public string Name => "national-distribution";

    public void Execute(SimulationContext context)
    {
        context.World.Market.ImportsLastTick.Clear();
        context.World.Market.ExportsLastTick.Clear();

        foreach (var country in context.World.Countries.Values)
        {
            foreach (var provinceId in country.ProvinceIds)
            {
                var province = context.World.Provinces[provinceId];

                foreach (var stockpileEntry in province.Stockpile.ToList())
                {
                    var reserve = Math.Max(8m, stockpileEntry.Value * 0.35m);
                    var exportable = Math.Max(0m, stockpileEntry.Value - reserve);

                    if (exportable <= 0m)
                    {
                        continue;
                    }

                    province.Stockpile[stockpileEntry.Key] -= exportable;
                    country.Stockpile[stockpileEntry.Key] = country.Stockpile.GetValueOrDefault(stockpileEntry.Key) + exportable;
                    context.World.Market.ExportsLastTick[stockpileEntry.Key] =
                        context.World.Market.ExportsLastTick.GetValueOrDefault(stockpileEntry.Key) + exportable;
                }

                // Every POP in the province buys from the same local stockpile, so import
                // against the province's total need rather than one POP's at a time.
                var provinceNeeds = province.PopulationIds
                    .Select(popId => context.World.Pops[popId])
                    .SelectMany(pop => pop.Needs.Life.Concat(pop.Needs.Everyday)
                        .Select(need => (good: need.Key, amount: need.Value * (pop.Size / 1000m))))
                    .GroupBy(need => need.good)
                    .OrderBy(group => group.Key, StringComparer.Ordinal);

                foreach (var need in provinceNeeds)
                {
                    var required = need.Sum(entry => entry.amount);
                    var local = province.Stockpile.GetValueOrDefault(need.Key);

                    if (local >= required * 0.9m)
                    {
                        continue;
                    }

                    var shortfall = required - local;
                    var national = country.Stockpile.GetValueOrDefault(need.Key);
                    var imported = Math.Min(shortfall, national);

                    if (imported <= 0m)
                    {
                        continue;
                    }

                    province.Stockpile[need.Key] = local + imported;
                    country.Stockpile[need.Key] = national - imported;
                    context.World.Market.ImportsLastTick[need.Key] =
                        context.World.Market.ImportsLastTick.GetValueOrDefault(need.Key) + imported;
                }
            }
        }
    }
}
