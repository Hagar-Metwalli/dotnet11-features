using Payments.Core.Gateway;
using Payments.Core.Orders;
using Payments.Core.Payments;
using Xunit;

namespace Payments.Core.Tests;

public class PaymentServiceTests
{
    private readonly StubOrders _orders = new(new Order(1, 250m));

    [Fact]
    public async Task Approved_charge_returns_Paid_and_marks_the_order()
    {
        var result = await PayAsync(1, new StubGateway(new ChargeApproved("R-1")));

        Assert.True(result is Paid { ReceiptId: "R-1", Amount: 250m });
        Assert.NotNull(_orders.Order.PaidAt);
    }

    [Fact]
    public async Task Refused_charge_returns_CardDeclined_and_leaves_the_order_unpaid()
    {
        var result = await PayAsync(1, new StubGateway(new ChargeRefused("Expired")));

        Assert.True(result is CardDeclined { Reason: "Expired" });
        Assert.Null(_orders.Order.PaidAt);
    }

    [Fact]
    public async Task Unreachable_gateway_returns_GatewayUnavailable()
    {
        var result = await PayAsync(1, new StubGateway(new GatewayUnreachable()));

        Assert.True(result is GatewayUnavailable);
        Assert.Null(_orders.Order.PaidAt);
    }

    [Fact]
    public async Task Pending_charge_is_not_sent_to_the_gateway_twice()
    {
        var gateway = new StubGateway(new ChargePending("P-1"));

        var first = await PayAsync(1, gateway);
        var second = await PayAsync(1, gateway);

        Assert.True(first is Pending { PaymentId: "P-1" });
        Assert.True(second is Pending { PaymentId: "P-1" });
        Assert.Equal(1, gateway.Calls);
        Assert.Null(_orders.Order.PaidAt);
    }

    [Fact]
    public async Task Missing_order_returns_OrderNotFound_without_charging()
    {
        var gateway = new StubGateway(new ChargeApproved("R-1"));

        var result = await PayAsync(99, gateway);

        Assert.True(result is OrderNotFound { OrderId: 99 });
        Assert.Equal(0, gateway.Calls);
    }

    [Fact]
    public async Task Second_payment_returns_AlreadyPaid_without_charging_again()
    {
        var gateway = new StubGateway(new ChargeApproved("R-1"));

        await PayAsync(1, gateway);
        var second = await PayAsync(1, gateway);

        Assert.True(second is AlreadyPaid { OrderId: 1 });
        Assert.Equal(1, gateway.Calls);
    }

    [Fact]
    public async Task Large_amount_returns_FraudSuspected_without_charging()
    {
        var order = new Order(2, 15_000m);
        var gateway = new StubGateway(new ChargeApproved("R-1"));
        var service = new PaymentService(new StubOrders(order), gateway, TimeProvider.System);

        var result = await service.PayAsync(2, "any", CancellationToken.None);

        Assert.True(result is FraudSuspected { OrderId: 2 });
        Assert.Equal(0, gateway.Calls);
        Assert.Null(order.PaidAt);
    }

    private Task<PaymentResult> PayAsync(int orderId, IPaymentGateway gateway) =>
        new PaymentService(_orders, gateway, TimeProvider.System).PayAsync(orderId, "any", CancellationToken.None);

    private sealed class StubGateway(ChargeResult answer) : IPaymentGateway
    {
        public int Calls { get; private set; }

        public Task<ChargeResult> ChargeAsync(string cardToken, decimal amount, CancellationToken cancellationToken)
        {
            Calls++;
            return Task.FromResult(answer);
        }
    }

    private sealed class StubOrders(Order order) : IOrderRepository
    {
        public Order Order { get; } = order;

        public Task<Order?> FindAsync(int orderId, CancellationToken cancellationToken) =>
            Task.FromResult(orderId == Order.Id ? Order : null);

        public Task SaveAsync(Order order, CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
