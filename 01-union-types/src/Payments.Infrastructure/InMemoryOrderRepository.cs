using System.Collections.Concurrent;
using Payments.Core.Orders;

namespace Payments.Infrastructure;

/// <summary>Demo storage. Replace it with EF Core in a real application.</summary>
public sealed class InMemoryOrderRepository : IOrderRepository
{
    private readonly ConcurrentDictionary<int, Order> _orders = new()
    {
        [1] = new Order(1, amount: 100m),    // Phone case
        [2] = new Order(2, amount: 15_000m), // Wireless mouse
        [3] = new Order(3, amount: 300m),    // Headphones
    };

    public Task<Order?> FindAsync(int orderId, CancellationToken cancellationToken) =>
        Task.FromResult(_orders.GetValueOrDefault(orderId));

    public Task SaveAsync(Order order, CancellationToken cancellationToken)
    {
        _orders[order.Id] = order;
        return Task.CompletedTask;
    }
}
