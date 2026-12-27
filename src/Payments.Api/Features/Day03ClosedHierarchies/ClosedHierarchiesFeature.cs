using Payments.Core.Refunds;

namespace Payments.Api.Features.Day03ClosedHierarchies;

public sealed class ClosedHierarchiesFeature : IFeature
{
    public int Day => 3;
    public string Slug => "03-closed-hierarchies";
    public string Title => "Closed hierarchies: a base class with a known list of children";
    public string Problem => "A customer paid in cash and returned the order. The refund code never heard of cash, so it answers 'the money goes back to your card'.";
    public string Solution => "A closed base class fixes the list of payment kinds, so the compiler names the one that the refund code forgot.";

    public IReadOnlyList<FeatureExample> Examples =>
    [
        new("Cash refund, closed base class (asks for a bank account)", $"/features/{Slug}/closed"),
        new("Cash refund, open base class (sends it to a card that does not exist)", $"/features/{Slug}/open"),
    ];

    public void Map(RouteGroupBuilder group)
    {
        group.MapGet("/closed", () => RefundPolicy.For(new CashOnDeliveryPayment(OrderId: 3, Amount: 300m)));
        group.MapGet("/open", () => RefundWithDefaultArm(new OpenCashPayment(OrderId: 3, Amount: 300m)));
    }

    // Wrong on purpose. Any project can derive from an abstract class, so the compiler can't know
    // the full list and asks for a default arm. Cash was added later, and fell into it silently.
    private static RefundPlan RefundWithDefaultArm(OpenPayment payment) => payment switch
    {
        OpenWalletPayment => new(payment.OrderId, payment.Amount, "refund.to_wallet", "The money goes back to your wallet."),
        _ => new(payment.OrderId, payment.Amount, "refund.to_card", "The money goes back to your card."),
    };

    private abstract record OpenPayment(int OrderId, decimal Amount);
    private sealed record OpenCardPayment(int OrderId, decimal Amount) : OpenPayment(OrderId, Amount);
    private sealed record OpenWalletPayment(int OrderId, decimal Amount) : OpenPayment(OrderId, Amount);
    private sealed record OpenCashPayment(int OrderId, decimal Amount) : OpenPayment(OrderId, Amount);
}
