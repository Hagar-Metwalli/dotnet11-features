using System.Runtime.CompilerServices;
using Payments.Core.Payments;
using Payments.Core.Receipts;
using Payments.Core.Refunds;
using Xunit;

namespace Payments.Core.Tests;

public class ReceiptTests
{
    public static TheoryData<CompletedPayment, string> Payments => new()
    {
        { new CardPayment(1, 250m, "4242"), "Card ending in 4242" },
        { new WalletPayment(1, 250m, "01000000000"), "Wallet 01000000000" },
        { new CashOnDeliveryPayment(1, 250m), "Cash on delivery" },
    };

    [Theory]
    [MemberData(nameof(Payments))]
    public void Every_kind_of_payment_gets_a_receipt_with_its_order_and_amount(CompletedPayment payment, string paidWith)
    {
        Assert.Equal(new Receipt(1, 250m, paidWith), Receipt.For(payment));
    }

    [Fact]
    public void The_same_case_can_belong_to_two_unions()
    {
        var notFound = new OrderNotFound(99);

        PaymentResult payment = notFound;
        ReceiptLookup lookup = notFound;

        Assert.True(payment is OrderNotFound { OrderId: 99 });
        Assert.True(lookup is OrderNotFound { OrderId: 99 });
    }

    [Fact]
    public void A_default_union_holds_null_and_no_arm_matches_it()
    {
        ReceiptLookup lookup = default;

        Assert.Throws<SwitchExpressionException>(() => lookup switch
        {
            CompletedPayment => "paid",
            Pending => "pending",
            OrderNotFound => "not found",
        });
    }
}
