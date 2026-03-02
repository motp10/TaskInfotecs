using Domain.ValueObjects.Builders;

namespace Domain.ValueObjects.ResultTypes;

public abstract record MeasurementBuilderSettingResult
{
    private MeasurementBuilderSettingResult() { }

    public sealed record Success(MeasurementBuilder Builder) : MeasurementBuilderSettingResult;

    public sealed record Failure(string Message) : MeasurementBuilderSettingResult;
}