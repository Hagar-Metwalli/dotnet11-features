using Payments.Api.Features.Day01UnionTypes;
using Payments.Api.Features.Day02ExhaustiveSwitch;
using Payments.Api.Features.Day03ClosedHierarchies;
using Payments.Api.Features.Day04UnionOrClosed;

namespace Payments.Api.Features;

public static class FeatureCatalog
{
    // Add one line here for each new lesson, and a profile in launchSettings.json.
    private static readonly IFeature[] All =
    [
        new UnionTypesFeature(),
        new ExhaustiveSwitchFeature(),
        new ClosedHierarchiesFeature(),
        new UnionOrClosedFeature(),
    ];

    /// <summary>Maps every lesson, or only one when the LESSON setting holds its day number.</summary>
    public static void MapFeatures(this WebApplication app)
    {
        var day = app.Configuration.GetValue<int?>("LESSON");
        var features = All.Where(f => day is null || f.Day == day).ToArray();

        if (features.Length == 0)
            throw new InvalidOperationException($"There is no lesson for day {day}.");

        app.MapGet("/api/features", () => features.Select(f => new { f.Day, f.Title, f.Problem, f.Solution, f.Examples }));

        foreach (var feature in features)
            feature.Map(app.MapGroup($"/features/{feature.Slug}"));
    }
}
