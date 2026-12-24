using Payments.Api.Http;
using Payments.Core.Payments;

namespace Payments.Api.Features.Day02ExhaustiveSwitch;

public sealed class ExhaustiveSwitchFeature : IFeature
{
    private static readonly PaymentResult BankHasNotConfirmed = new Pending(OrderId: 3, PaymentId: "P-1004");

    public int Day => 2;
    public string Slug => "02-exhaustive-switch";
    public string Title => "Exhaustive switch: the compiler finds the case you forgot";
    public string Problem => "The bank starts answering 'not confirmed yet'. One forgotten switch turns that into a 500, and the customer may pay twice.";
    public string Solution => "The compiler names the case that a switch over a union does not handle, and this project makes that an error.";

    public IReadOnlyList<FeatureExample> Examples =>
    [
        new("New case handled (202)", $"/features/{Slug}/handled"),
        new("New case forgotten (500)", $"/features/{Slug}/forgotten"),
    ];

    public void Map(RouteGroupBuilder group)
    {
        group.MapGet("/handled", () => PaymentResponses.From(BankHasNotConfirmed));
        group.MapGet("/forgotten", () => ForgetsPending(BankHasNotConfirmed));
    }

    // Wrong on purpose. Without the pragma this switch breaks the build with CS8509,
    // because nothing handles Pending. Ignoring it means an exception at run time.
#pragma warning disable CS8509
    private static IResult ForgetsPending(PaymentResult result) => result switch
    {
        Paid paid => Results.Ok(paid),
        OrderNotFound or AlreadyPaid or CardDeclined or FraudSuspected or GatewayUnavailable
            => PaymentResponses.From(result),
    };
#pragma warning restore CS8509
}
