namespace Payments.Core.Refunds;

/// <summary>Where the money goes back. Clients should depend on the code. The message is for people and may change.</summary>
public sealed record RefundPlan(int OrderId, decimal Amount, string Code, string Message);

/// <summary>The one place that decides where a refund goes.</summary>
public static class RefundPolicy
{
    // No default arm on purpose: a new kind of payment must be handled here, or the build fails.
    public static RefundPlan For(CompletedPayment payment) => payment switch
    {
        CardPayment card => Plan(card, "refund.to_card", $"The money goes back to the card ending in {card.LastFourDigits}."),
        WalletPayment wallet => Plan(wallet, "refund.to_wallet", $"The money goes back to the wallet {wallet.MobileNumber}."),
        CashOnDeliveryPayment cash => Plan(cash, "refund.needs_bank_account", "You paid in cash. Tell us which bank account to use."),
    };

    // Amount and OrderId come from the base, so this works for every kind of payment.
    private static RefundPlan Plan(CompletedPayment payment, string code, string message) =>
        new(payment.OrderId, payment.Amount, code, message);
}
