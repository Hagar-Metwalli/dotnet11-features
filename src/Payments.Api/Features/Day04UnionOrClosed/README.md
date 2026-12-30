# Day 4: union or closed?

**Kinds of one thing that share data: `closed`. Different answers to one question: `union`.**

## The problem

A customer asks for a receipt and types a wrong order number. The store answers with a receipt: order 99, 0 EGP.

Someone put every answer under one closed base class. The list was complete, but the base promised an amount, and an unknown order has none:

```csharp
closed record ForcedLookup(int OrderId, decimal Amount);
sealed record ForcedNotFound(int OrderId) : ForcedLookup(OrderId, Amount: 0m);
```

`lookup.Amount` compiles for every child, so nothing stopped the empty receipt.

## What solves it

Ask one question: **do the types share data that is real for each of them?**

| | `closed` | `union` |
|---|---|---|
| The types are | Kinds of one thing | Different answers to one question |
| Shared data | Yes, in the base class | None needed |
| Existing types | Must derive from the base | Used as they are |
| One type in several lists | No, a class has one base | Yes |
| In this API | `CompletedPayment`: card, wallet, cash | `PaymentResult`, `ReceiptLookup` |

Both give you a complete list, so a switch that forgets a type stops the build.

They also work together. A completed payment is one case of this union, and a closed hierarchy inside:

```csharp
public union ReceiptLookup(CompletedPayment, Pending, OrderNotFound);
```

`Pending` and `OrderNotFound` are the same records that `PaymentResult` uses since [Day 1](../Day01UnionTypes/README.md). They were not changed.

## Run it

From the root of the repository:

```bash
dotnet run --project src/Payments.Api --launch-profile Day04UnionOrClosed
```

Then open http://localhost:5080:

| Link | Result |
|---|---|
| Paid order | 200, order 1, 250 EGP, card ending in 4242 |
| Unknown order, union | 404, `order.not_found` |
| Unknown order, one base class | 200, a receipt for 0 EGP |

## Where the code is

| File | What it shows |
|---|---|
| `src/Payments.Core/Receipts/ReceiptLookup.cs` | The union, with a closed hierarchy as one of its cases |
| `src/Payments.Core/Receipts/Receipt.cs` | Shared data read from the closed base, with no switch |
| `src/Payments.Api/Http/ReceiptResponses.cs` | The switch that turns each answer into a response |
| `src/Payments.Api/Features/Day04UnionOrClosed/UnionOrClosedFeature.cs` | Everything under one base class, wrong on purpose |

## Try it yourself

1. In `src/Payments.Api/Http/ReceiptResponses.cs`, change `Receipt.For(payment)` to `lookup.Amount`.
2. Run `dotnet build`. It fails with `CS1061`: a union has no `Amount`, so you must first check which answer you have.

## Good to know

- A union is a struct, so `default(ReceiptLookup)` exists and holds `null`. The compiler does not warn about it here, and the switch throws at run time. A closed class is a reference type, so nullable warnings help you there.
- A union stores its value as `object`, so a case that is a struct is boxed.

Sources: [union types](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/union) and [the `closed` modifier](https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/closed) in the C# reference. The question above is a rule of thumb from this lesson, not an official rule.

---

[Day 3: closed hierarchies](../Day03ClosedHierarchies/README.md) · [All lessons](../../../../README.md)
