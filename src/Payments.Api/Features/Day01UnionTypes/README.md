# Day 1: union types

**A method can say every way it can end, and the compiler checks that you handled each one.**

## The problem

```csharp
bool Pay(int orderId, string cardToken);
```

It returns `false`. Was the card declined? Is the order already paid? Is the gateway down? The caller can't know, so the user sees "Something went wrong".

## What solves it

```csharp
public union PaymentResult(Paid, OrderNotFound, AlreadyPaid, CardDeclined, FraudSuspected, GatewayUnavailable);
```

The service returns one of these cases, and one switch turns each one into a clear response with a stable error code, such as `payment.card_declined`:

| Case | HTTP status | What the client can do |
|---|---|---|
| `Paid` | 200 | Show the receipt |
| `CardDeclined` | 402 | Ask for another card |
| `OrderNotFound` | 404 | Check the order number |
| `AlreadyPaid` | 409 | Stop, nothing to pay |
| `FraudSuspected` | 422 | Wait for a manual review |
| `GatewayUnavailable` | 503 | Try again later |

## Run it

From the root of the repository:

```bash
dotnet run --project src/Payments.Api --launch-profile Day01UnionTypes
```

Then open http://localhost:5080 and choose the checkout page. Pick an order and a card, and pay. The page shows what the customer sees, and the union case behind it.

## Where the code is

| File | What it shows |
|---|---|
| `src/Payments.Core/Payments/PaymentResult.cs` | The union: every way a payment can end |
| `src/Payments.Core/Payments/PaymentService.cs` | The service that returns it |
| `src/Payments.Api/Http/PaymentResponses.cs` | The one switch that turns it into an HTTP response |

There are two unions on purpose. `ChargeResult` is what the gateway can answer, and `PaymentResult` is what a payment can end as. The service translates one into the other, so gateway details never reach the API.

## Try it yourself

In the checkout page, pay for order 2. It is refused because the amount is above the review limit in `PaymentService`. Change the limit, run again, and see which case you get.

## When not to use a union

Expected outcomes belong in the union. Real surprises, such as a lost database connection, are still exceptions.

## Not production code

Orders live in memory, the gateway is fake, and two simultaneous requests for one order could both be charged. A real system needs a database, a concurrency check, and an idempotency key sent to the gateway.

---

[All lessons](../../../../README.md) · [Day 2: exhaustive switch](../Day02ExhaustiveSwitch/README.md)
