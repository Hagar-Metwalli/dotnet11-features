using Payments.Core.Refunds;
using Xunit;

namespace Payments.Core.Tests;

public class RefundPolicyTests
{
    [Fact]
    public void Card_payment_goes_back_to_the_same_card()
    {
        var plan = RefundPolicy.For(new CardPayment(1, 100m, "4242"));

        Assert.Equal("refund.to_card", plan.Code);
        Assert.Contains("4242", plan.Message);
    }

    [Fact]
    public void Wallet_payment_goes_back_to_the_same_wallet()
    {
        var plan = RefundPolicy.For(new WalletPayment(1, 100m, "01000000000"));

        Assert.Equal("refund.to_wallet", plan.Code);
        Assert.Contains("01000000000", plan.Message);
    }

    [Fact]
    public void Cash_payment_asks_for_a_bank_account_and_keeps_the_order_and_amount()
    {
        var plan = RefundPolicy.For(new CashOnDeliveryPayment(3, 300m));

        Assert.Equal("refund.needs_bank_account", plan.Code);
        Assert.Equal(3, plan.OrderId);
        Assert.Equal(300m, plan.Amount);
    }
}
