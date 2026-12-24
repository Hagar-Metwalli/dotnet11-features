using Payments.Core.Gateway;

namespace Payments.Infrastructure;

/// <summary>Demo gateway: the card token decides the answer, so every case is easy to reproduce.</summary>
public sealed class FakePaymentGateway : IPaymentGateway
{
    public Task<ChargeResult> ChargeAsync(string cardToken, decimal amount, CancellationToken cancellationToken)
    {
        ChargeResult result = cardToken switch
        {
            "tok_success" => new ChargeApproved($"R-{Guid.NewGuid():N}"),
            "tok_insufficient_funds" => new ChargeRefused("Insufficient funds"),
            "tok_expired_card" => new ChargeRefused("The card has expired"),
            "tok_pending" => new ChargePending($"P-{Guid.NewGuid():N}"),
            "tok_gateway_down" => new GatewayUnreachable(),
            _ => new ChargeRefused("Unknown card"),
        };

        return Task.FromResult(result);
    }
}
