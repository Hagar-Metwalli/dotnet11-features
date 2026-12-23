# C# 15 union types in a payment API

A small ASP.NET Core API on .NET 11 that shows one idea: **a method can say every way it can end, and the compiler checks that you handled each one.**

## The problem

```csharp
bool Pay(int orderId, string cardToken);
```

It returns `false`. Was the card declined? Is the order already paid? Is the gateway down? The caller can't know, so the user sees "Something went wrong".

## The same method with a union

```csharp
public union PaymentResult(Paid, OrderNotFound, AlreadyPaid, CardDeclined, GatewayUnavailable, FraudSuspected);
```

The service returns one of these cases, and the controller turns each one into a clear response:

| Case | HTTP status | What the client can do |
|---|---|---|
| `Paid` | 200 | Show the receipt |
| `CardDeclined` | 402 | Ask for another card |
| `OrderNotFound` | 404 | Check the order number |
| `AlreadyPaid` | 409 | Stop, nothing to pay |
| `FraudSuspected` | 422 | Wait for a manual review |
| `GatewayUnavailable` | 503 | Try again later |

## Run it

You need the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0).

```bash
git clone https://github.com/Hagar-Metwalli/dotnet11-features.git
cd dotnet11-features/01-union-types
dotnet run --project src/Payments.Api
```

Open http://localhost:5080, choose an order and a card, and pay. The page shows what the customer sees, and the union case behind it. Orders reset when the app restarts. The same requests are in `src/Payments.Api/Payments.Api.http`.

Run the tests from the same folder:

```bash
dotnet test
```

## See what the union gives you

1. In `src/Payments.Core/Payments/PaymentResult.cs`, add a case:

   ```csharp
   public sealed record InstallmentsRequired(int Months);

   public union PaymentResult(Paid, OrderNotFound, AlreadyPaid, CardDeclined, GatewayUnavailable, FraudSuspected, InstallmentsRequired);
   ```

2. Run `dotnet build`. It fails with `CS8509` and points at the `switch` in `PaymentsController`, the place that doesn't handle the new case yet.
3. Add the missing arm, and the build passes.

By default `CS8509` is only a warning, and an unhandled case throws at run time. This repository turns it into an error in `Directory.Build.props`.

## Structure

```text
src/
  Payments.Core            Orders, payment rules, and the two unions. No dependencies.
  Payments.Infrastructure  In-memory orders and a fake payment gateway.
  Payments.Api             Controller, HTTP mapping, and a small test page.
tests/
  Payments.Core.Tests      Tests for the payment rules.
```

There are two unions on purpose. `ChargeResult` is what the gateway can answer, and `PaymentResult` is what a payment can end as. The service translates one into the other, so gateway details never reach the controller.

## When not to use a union

Expected outcomes belong in the union. Real surprises, such as a lost database connection, are still exceptions.

## Not production code

Orders live in memory, the gateway is fake, and two simultaneous requests for one order could both be charged. A real system needs a database, a concurrency check, and an idempotency key sent to the gateway.

---

[Back to all lessons](../README.md)
