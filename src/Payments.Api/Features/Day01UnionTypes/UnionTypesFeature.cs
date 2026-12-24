namespace Payments.Api.Features.Day01UnionTypes;

/// <summary>This lesson is the checkout itself: see PaymentResult, PaymentService and PaymentsController.</summary>
public sealed class UnionTypesFeature : IFeature
{
    public int Day => 1;
    public string Slug => "01-union-types";
    public string Title => "Union types: one return type for every payment result";
    public string Problem => "Pay() returns false. The customer sees 'Something went wrong' and nobody knows why.";
    public string Solution => "A union lists every way a payment can end, so each one gets its own clear answer.";

    public IReadOnlyList<FeatureExample> Examples =>
    [
        new("Open the checkout page", "/checkout.html"),
    ];

    public void Map(RouteGroupBuilder group) { }
}
