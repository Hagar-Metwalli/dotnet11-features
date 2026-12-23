namespace Payments.Core.Orders;

public sealed class Order(int id, decimal amount)
{
    public int Id { get; } = id;
    public decimal Amount { get; } = amount;
    public DateTimeOffset? PaidAt { get; private set; }

    public void MarkAsPaid(DateTimeOffset paidAt) => PaidAt = paidAt;
}
