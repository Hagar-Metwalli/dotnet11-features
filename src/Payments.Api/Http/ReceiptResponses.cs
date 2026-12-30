using Payments.Core.Payments;
using Payments.Core.Receipts;
using Payments.Core.Refunds;

namespace Payments.Api.Http;

/// <summary>The one place that turns a receipt lookup into an HTTP response.</summary>
public static class ReceiptResponses
{
    // One arm covers the whole CompletedPayment hierarchy, whatever the kind of payment.
    public static IResult From(ReceiptLookup lookup) => lookup switch
    {
        CompletedPayment payment => Results.Ok(Receipt.For(payment)),

        Pending pending => ApiErrors.Problem(
            StatusCodes.Status409Conflict, "receipt.payment_pending", "Payment not confirmed yet",
            $"The bank has not confirmed the payment for order {pending.OrderId}."),

        OrderNotFound notFound => ApiErrors.Problem(
            StatusCodes.Status404NotFound, "order.not_found", "Order not found",
            $"Order {notFound.OrderId} does not exist."),
    };
}
