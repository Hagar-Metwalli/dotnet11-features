namespace Payments.Core.Refunds;

/// <summary>A payment that went through. Every kind has an order and an amount, so they share a base.</summary>
public closed record CompletedPayment(int OrderId, decimal Amount);

// Sealed on purpose: closed stops other projects from deriving from the base, not from these.
public sealed record CardPayment(int OrderId, decimal Amount, string LastFourDigits) : CompletedPayment(OrderId, Amount);
public sealed record WalletPayment(int OrderId, decimal Amount, string MobileNumber) : CompletedPayment(OrderId, Amount);
public sealed record CashOnDeliveryPayment(int OrderId, decimal Amount) : CompletedPayment(OrderId, Amount);
