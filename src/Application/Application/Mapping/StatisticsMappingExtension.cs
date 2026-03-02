using Application.Contracts.Models;
using Domain.Entities;
using Domain.ValueObjects;

namespace Application.Mapping;

public static class StatisticsMappingExtension
{
    public static StatisticsDto MapToDto(this Statistics statistics)
        => new StatisticsDto(
            statistics.TimeDelta,
            statistics.MinDate,
            statistics.AvgExecutionTime,
            statistics.AvgValue,
            statistics.MedianValue,
            statistics.MaxValue,
            statistics.MinValue);

    public static StatisticsListDto MapToDto(this IEnumerable<Statistics> statistics)
        => new StatisticsListDto(statistics.Select(s => s.MapToDto()));
}