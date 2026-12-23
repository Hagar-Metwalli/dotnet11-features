namespace Payments.Core.Gateway;

public interface IPaymentGateway
{
    Task<ChargeResult> ChargeAsync(string cardToken, decimal amount, CancellationToken cancellationToken);
}
