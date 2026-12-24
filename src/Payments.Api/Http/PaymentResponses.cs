using Payments.Core.Payments;

namespace Payments.Api.Http;

/// <summary>The one place that turns a payment result into an HTTP response.</summary>
public static class PaymentResponses
{
    // No default arm on purpose: a new case must be handled here, or the build fails.
    public static IResult From(PaymentResult result) => result switch
    {
        Paid paid => Results.Ok(paid),
        Pending pending => Results.Accepted(value: pending),

        CardDeclined declined => Error(
            StatusCodes.Status402PaymentRequired, "payment.card_declined", "Card declined", declined.Reason),

        OrderNotFound notFound => Error(
            StatusCodes.Status404NotFound, "order.not_found", "Order not found",
            $"Order {notFound.OrderId} does not exist."),

        AlreadyPaid already => Error(
            StatusCodes.Status409Conflict, "payment.already_paid", "Order already paid",
            $"Order {already.OrderId} was paid at {already.PaidAt:u}."),

        FraudSuspected suspected => Error(
            StatusCodes.Status422UnprocessableEntity, "payment.fraud_suspected", "Fraud suspected", suspected.Reason),

        GatewayUnavailable => Error(
            StatusCodes.Status503ServiceUnavailable, "payment.gateway_unavailable", "Payment gateway unavailable",
            "The card was not charged. Try again later."),
    };

    // Clients should depend on the code. The title and detail are for people and may change.
    private static IResult Error(int status, string code, string title, string detail) =>
        Results.Problem(
            statusCode: status,
            title: title,
            detail: detail,
            extensions: new Dictionary<string, object?> { ["code"] = code });
}
