using Payments.Core.Payments;
using Payments.Core.Refunds;

namespace Payments.Core.Receipts;

// A union, because the answers have nothing in common: an unknown order has no amount.
// Pending and OrderNotFound are also cases of PaymentResult. A class can't have two base classes,
// but a type can be a case of many unions. CompletedPayment is one case here, and a closed hierarchy inside.

/// <summary>Every answer to "where is my receipt?".</summary>
public union ReceiptLookup(CompletedPayment, Pending, OrderNotFound);
