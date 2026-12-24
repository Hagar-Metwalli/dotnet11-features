namespace Payments.Core.Orders;

public sealed class Order(int id, decimal amount)
{
    public int Id { get; } = id;
    public decimal Amount { get; } = amount;
    public DateTimeOffset? PaidAt { get; private set; }

    /// <summary>Set while the bank has not confirmed a payment yet.</summary>
    public string? PendingPaymentId { get; private set; }

    public void MarkAsPaid(DateTimeOffset paidAt)
    {
        PaidAt = paidAt;
        PendingPaymentId = null;
    }

    public void MarkAsPending(string paymentId) => PendingPaymentId = paymentId;
}
