# Day 2: exhaustive switch

**When you add a new case to a union, the compiler shows you each switch expression that doesn't handle it.**

## The problem

The payment API knows how to answer "paid", "declined" and "already paid". Then the bank adds a new answer: "not confirmed yet".

If one switch forgets it, the API returns 500. The customer thinks the payment failed, and may pay again.

## What solves it

`PaymentResult` is a union, so the compiler knows the full list of cases. We added `Pending`, and the switch that didn't handle it gave this:

```text
CS8509: The switch expression does not handle all possible values of its input type
(it is not exhaustive). For example, the pattern 'Pending' is not covered.
```

By default this is only a warning. If you ignore it and the case happens, .NET throws `SwitchExpressionException`. This project turns it into an error in `Directory.Build.props`, so the build stops:

```xml
<WarningsAsErrors>CS8509</WarningsAsErrors>
```

## Run it

From the root of the repository:

```bash
dotnet run --project src/Payments.Api --launch-profile Day02ExhaustiveSwitch
```

Then open http://localhost:5080:

| Link | Result |
|---|---|
| New case handled | 202, with the payment number |
| New case forgotten | 500, because one switch ignored the warning |

You can also open the checkout page and pay with "The bank confirms later". Pay again, and you get the same payment number with no second charge.

## Where the code is

| File | What it shows |
|---|---|
| `src/Payments.Api/Http/PaymentResponses.cs` | The switch that handles every case |
| `src/Payments.Api/Features/Day02ExhaustiveSwitch/ExhaustiveSwitchFeature.cs` | The switch that forgets one, on purpose |

## Try it yourself

1. In `src/Payments.Core/Payments/PaymentResult.cs`, add a record and put it in the union:

   ```csharp
   public sealed record InstallmentsRequired(int Months);
   ```

2. Run `dotnet build`. It fails with `CS8509` and points at `PaymentResponses`.
3. Add the missing arm, and the build passes.

## Good to know

- A `_` arm hides this check, because it accepts every new case. Use it only when all other cases really share one answer.
- A union with no value holds `null`, and the compiler does not always warn about it. If that can happen in your code, add a `null` arm.

---

[Day 1: union types](../Day01UnionTypes/README.md) · [All lessons](../../../../README.md) · [Day 3: closed hierarchies](../Day03ClosedHierarchies/README.md)
