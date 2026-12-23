using Microsoft.AspNetCore.Mvc;
using Payments.Api.Contracts;
using Payments.Core.Payments;

namespace Payments.Api.Controllers;

[ApiController]
[Route("api/orders/{orderId:int}/payment")]
public sealed class PaymentsController(PaymentService payments) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<Paid>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status402PaymentRequired)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> Pay(int orderId, PayOrderRequest request, CancellationToken cancellationToken)
    {
        PaymentResult result = await payments.PayAsync(orderId, request.CardToken, cancellationToken);

        // No default arm on purpose: a new case must be handled here, or the build fails.
        return result switch
        {
            Paid paid => Ok(paid),

            OrderNotFound notFound => Problem(
                statusCode: StatusCodes.Status404NotFound,
                title: "Order not found",
                detail: $"Order {notFound.OrderId} does not exist."),

            AlreadyPaid already => Problem(
                statusCode: StatusCodes.Status409Conflict,
                title: "Order already paid",
                detail: $"Order {already.OrderId} was paid at {already.PaidAt:u}."),

            CardDeclined declined => Problem(
                statusCode: StatusCodes.Status402PaymentRequired,
                title: "Card declined",
                detail: declined.Reason),
                
            FraudSuspected suspected => Problem(
                statusCode: StatusCodes.Status422UnprocessableEntity,
                title: "Fraud suspected",
                detail: suspected.Reason),

            GatewayUnavailable => Problem(
                statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "Payment gateway unavailable",
                detail: "The card was not charged. Try again later."),
        };
    }
}
