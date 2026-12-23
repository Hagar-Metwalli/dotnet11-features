namespace Payments.Core.Orders;

public interface IOrderRepository
{
    Task<Order?> FindAsync(int orderId, CancellationToken cancellationToken);

    Task SaveAsync(Order order, CancellationToken cancellationToken);
}
