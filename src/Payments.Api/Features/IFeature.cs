namespace Payments.Api.Features;

/// <summary>One lesson. Its endpoints live under /features/{Slug}.</summary>
public interface IFeature
{
    int Day { get; }
    string Slug { get; }
    string Title { get; }

    /// <summary>What goes wrong in the checkout without this feature.</summary>
    string Problem { get; }

    /// <summary>What the feature does about it.</summary>
    string Solution { get; }

    /// <summary>Links the home page shows, so a reader can run the lesson with one click.</summary>
    IReadOnlyList<FeatureExample> Examples { get; }

    void Map(RouteGroupBuilder group);
}

public sealed record FeatureExample(string Title, string Url);
