using Payments.Core.Gateway;
using Payments.Core.Orders;

namespace Payments.Core.Payments;

public sealed class PaymentService(IOrderRepository orders, IPaymentGateway gateway, TimeProvider clock)
{
    public async Task<PaymentResult> PayAsync(int orderId, string cardToken, CancellationToken cancellationToken)
    {
        var order = await orders.FindAsync(orderId, cancellationToken);

        if (order is null)
            return new OrderNotFound(orderId);

        if (order.PaidAt is { } paidAt)
            return new AlreadyPaid(orderId, paidAt);

        if (order.PendingPaymentId is { } pendingId)
            return new Pending(orderId, pendingId); // Never charge twice while the bank decides.

        if (order.Amount > 1000)
            return new FraudSuspected(order.Id, "Amount too large");

        ChargeResult charge = await gateway.ChargeAsync(cardToken, order.Amount, cancellationToken);

        return charge switch
        {
            ChargeApproved approved => await CompleteAsync(order, approved.ReceiptId, cancellationToken),
            ChargeRefused refused => new CardDeclined(refused.Reason),
            ChargePending pending => await WaitAsync(order, pending.PaymentId, cancellationToken),
            GatewayUnreachable => new GatewayUnavailable(),
        };
    }

    private async Task<PaymentResult> CompleteAsync(Order order, string receiptId, CancellationToken cancellationToken)
    {
        var paidAt = clock.GetUtcNow();

        order.MarkAsPaid(paidAt);
        await orders.SaveAsync(order, cancellationToken);

        return new Paid(order.Id, receiptId, order.Amount, paidAt);
    }

    private async Task<PaymentResult> WaitAsync(Order order, string paymentId, CancellationToken cancellationToken)
    {
        order.MarkAsPending(paymentId);
        await orders.SaveAsync(order, cancellationToken);

        return new Pending(order.Id, paymentId);
    }
}
