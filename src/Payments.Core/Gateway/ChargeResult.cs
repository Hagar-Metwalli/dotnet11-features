namespace Payments.Core.Gateway;

public sealed record ChargeApproved(string ReceiptId);
public sealed record ChargeRefused(string Reason);
public sealed record ChargePending(string PaymentId);
public sealed record GatewayUnreachable;

/// <summary>Everything the payment gateway can answer.</summary>
public union ChargeResult(ChargeApproved, ChargeRefused, ChargePending, GatewayUnreachable);
