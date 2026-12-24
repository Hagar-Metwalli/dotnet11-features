namespace Payments.Core.Payments;

public sealed record Paid(int OrderId, string ReceiptId, decimal Amount, DateTimeOffset PaidAt);
public sealed record OrderNotFound(int OrderId);
public sealed record AlreadyPaid(int OrderId, DateTimeOffset PaidAt);
public sealed record CardDeclined(string Reason);
public sealed record FraudSuspected(int OrderId, string Reason);
public sealed record GatewayUnavailable;
public sealed record Pending(int OrderId, string PaymentId);

/// <summary>Every way a payment attempt can end.</summary>
public union PaymentResult(Paid, OrderNotFound, AlreadyPaid, CardDeclined, FraudSuspected, GatewayUnavailable, Pending);
