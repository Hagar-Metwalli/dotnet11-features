using Payments.Api.Http;
using Payments.Core.Payments;
using Payments.Core.Receipts;
using Payments.Core.Refunds;

namespace Payments.Api.Features.Day04UnionOrClosed;

public sealed class UnionOrClosedFeature : IFeature
{
    public int Day => 4;
    public string Slug => "04-union-or-closed";
    public string Title => "Union or closed: do the types share real data?";
    public string Problem => "A customer types a wrong order number and gets a receipt for 0 EGP, because 'not found' was forced to have an amount.";
    public string Solution => "Kinds of one thing that share data go in a closed hierarchy. Different answers to one question go in a union.";

    public IReadOnlyList<FeatureExample> Examples =>
    [
        new("Receipt for a paid order (order and amount come from the closed base)", $"/features/{Slug}/paid"),
        new("Receipt for an unknown order, union (404)", $"/features/{Slug}/unknown"),
        new("Receipt for an unknown order, everything under one base class (200 and 0 EGP)", $"/features/{Slug}/unknown-forced"),
    ];

    public void Map(RouteGroupBuilder group)
    {
        group.MapGet("/paid", () => ReceiptResponses.From(new CardPayment(OrderId: 1, Amount: 250m, LastFourDigits: "4242")));
        group.MapGet("/unknown", () => ReceiptResponses.From(new OrderNotFound(OrderId: 99)));
        group.MapGet("/unknown-forced", () => ReceiptFromBase(new ForcedNotFound(OrderId: 99)));
    }

    // Wrong on purpose. The list is closed, but the base promises an amount that "not found" doesn't have.
    // Reading it compiles for every child, so nothing stops this receipt.
    private static Receipt ReceiptFromBase(ForcedLookup lookup) => new(lookup.OrderId, lookup.Amount, "Unknown");

    private closed record ForcedLookup(int OrderId, decimal Amount);
    private sealed record ForcedPaid(int OrderId, decimal Amount) : ForcedLookup(OrderId, Amount);
    private sealed record ForcedNotFound(int OrderId) : ForcedLookup(OrderId, Amount: 0m);
}
