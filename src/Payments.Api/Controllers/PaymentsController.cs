using Microsoft.AspNetCore.Mvc;
using Payments.Api.Contracts;
using Payments.Api.Http;
using Payments.Core.Payments;

namespace Payments.Api.Controllers;

[ApiController]
[Route("api/orders/{orderId:int}/payment")]
public sealed class PaymentsController(PaymentService payments) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType<Paid>(StatusCodes.Status200OK)]
    [ProducesResponseType<Pending>(StatusCodes.Status202Accepted)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status402PaymentRequired)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IResult> Pay(int orderId, PayOrderRequest request, CancellationToken cancellationToken) =>
        PaymentResponses.From(await payments.PayAsync(orderId, request.CardToken, cancellationToken));
}
