# Day 3: closed hierarchies

**Mark a base class `closed`, and the compiler knows all its direct children. A switch that forgets one stops the build.**

## The problem

A customer paid in cash on delivery, then returned the order. The store answers: "The money goes back to your card." Which card?

The refund code was written when customers paid by card or wallet. Cash was added later. The base class was a normal `abstract` record, so the compiler could not know the full list of children, and the switch needed a default arm:

```csharp
_ => "The money goes back to your card."
```

Cash fell into it. No error, no warning, only a wrong answer with status 200.

## What solves it

```csharp
public closed record CompletedPayment(int OrderId, decimal Amount);

public sealed record CardPayment(int OrderId, decimal Amount, string LastFourDigits) : CompletedPayment(OrderId, Amount);
public sealed record WalletPayment(int OrderId, decimal Amount, string MobileNumber) : CompletedPayment(OrderId, Amount);
public sealed record CashOnDeliveryPayment(int OrderId, decimal Amount) : CompletedPayment(OrderId, Amount);
```

Only this project can derive from `CompletedPayment`, so the list is complete and the switch needs no default arm. Each kind of payment gets a stable code:

| Payment | Code | What the customer is told |
|---|---|---|
| `CardPayment` | `refund.to_card` | The card the money goes back to |
| `WalletPayment` | `refund.to_wallet` | The wallet the money goes back to |
| `CashOnDeliveryPayment` | `refund.needs_bank_account` | To send a bank account |

## Run it

From the root of the repository:

```bash
dotnet run --project src/Payments.Api --launch-profile Day03ClosedHierarchies
```

Then open http://localhost:5080:

| Link | Result |
|---|---|
| Cash refund, closed base class | `refund.needs_bank_account` |
| Cash refund, open base class | `refund.to_card`, for a customer who has no card |

## Where the code is

| File | What it shows |
|---|---|
| `src/Payments.Core/Refunds/CompletedPayment.cs` | The closed base record and its children |
| `src/Payments.Core/Refunds/RefundPolicy.cs` | The switch that handles every child |
| `src/Payments.Api/Features/Day03ClosedHierarchies/ClosedHierarchiesFeature.cs` | The same switch over an open base class, wrong on purpose |

## Try it yourself

1. In `src/Payments.Core/Refunds/CompletedPayment.cs`, add a new kind of payment:

   ```csharp
   public sealed record GiftCardPayment(int OrderId, decimal Amount) : CompletedPayment(OrderId, Amount);
   ```

2. Run `dotnet build`. It fails with `CS8509` and names `GiftCardPayment`.
3. Move the record to `src/Payments.Api` and add `using Payments.Core.Refunds;`. Now the error is `CS9382`: another project can't derive from a closed class.

`CS8509` is a warning by default. This project makes it an error in `Directory.Build.props`, as [Day 2](../Day02ExhaustiveSwitch/README.md) explains.

## Good to know

- `closed` protects direct children only. If a child is not `sealed`, or `closed` itself, another project can still derive from it. That is why every child here is `sealed`.
- A closed class is already `abstract`, so you can't create one, and you don't write `abstract` next to it.
- If other projects must add their own payment kinds, such as plugins, a closed class is the wrong choice.

Source: [the `closed` modifier](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/closed) in the C# reference.

## Credits

[Claude](https://claude.com/claude-code) wrote the code and text of this lesson, from a brief by Hagar Metwalli.

---

[Day 2: exhaustive switch](../Day02ExhaustiveSwitch/README.md) · [All lessons](../../../../README.md) · [Day 4: union or closed](../Day04UnionOrClosed/README.md)
