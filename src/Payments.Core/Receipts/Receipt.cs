using Payments.Core.Refunds;

namespace Payments.Core.Receipts;

/// <summary>What the customer gets for a payment that went through.</summary>
public sealed record Receipt(int OrderId, decimal Amount, string PaidWith)
{
    // Every kind of payment has an order and an amount, so they come from the base, with no switch.
    public static Receipt For(CompletedPayment payment) =>
        new(payment.OrderId, payment.Amount, PaidWithText(payment));

    private static string PaidWithText(CompletedPayment payment) => payment switch
    {
        CardPayment card => $"Card ending in {card.LastFourDigits}",
        WalletPayment wallet => $"Wallet {wallet.MobileNumber}",
        CashOnDeliveryPayment => "Cash on delivery",
    };
}
