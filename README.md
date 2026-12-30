# .NET 11 in one payment API

One small payment API that grows by one .NET 11 feature a day. Every lesson uses the same story: a customer pays for an order in an online store.

The code goes with my daily .NET 11 lessons on [LinkedIn](https://www.linkedin.com/in/hagarmetwalli/).

## Run it

1. Install the [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0).
2. Clone and start the app:

   ```bash
   git clone https://github.com/Hagar-Metwalli/dotnet11-features.git
   cd dotnet11-features
   dotnet run --project src/Payments.Api
   ```

3. Open http://localhost:5080, pick a lesson, and run it from the page.

### Run only one lesson

Each lesson has its own launch profile, with the same name as its folder. In Visual Studio, pick it from the list next to the Start button. In a terminal:

```bash
dotnet run --project src/Payments.Api --launch-profile Day02ExhaustiveSwitch
```

Then open http://localhost:5080, and you see that lesson alone.

## Lessons

Each lesson has a README with the problem, what solves it, and something to try yourself.

| Day | Lesson | The problem it solves |
|---|---|---|
| 1 | [Union types](src/Payments.Api/Features/Day01UnionTypes/README.md) | `Pay()` returns `false` and nobody knows why |
| 2 | [Exhaustive switch](src/Payments.Api/Features/Day02ExhaustiveSwitch/README.md) | A new payment status is added and one place forgets it |
| 3 | [Closed hierarchies](src/Payments.Api/Features/Day03ClosedHierarchies/README.md) | A cash customer is told the refund went to a card |
| 4 | [Union or closed](src/Payments.Api/Features/Day04UnionOrClosed/README.md) | A wrong order number gets a receipt for 0 EGP |

## Where each lesson is

`[DAY N]` marks show which files belong to which lesson. `[SETUP]` files only list and run the lessons.

```text
dotnet11-features
|-- Payments.slnx                               open this in Visual Studio
|-- src
|   |-- Payments.Core                           payment rules, no dependencies
|   |   |-- Payments
|   |       |-- PaymentResult.cs                [DAY 1] every way a payment can end
|   |       |-- PaymentService.cs               [DAY 1] pays, and returns one of them
|   |   |-- Refunds
|   |       |-- CompletedPayment.cs             [DAY 3] the closed list of payment kinds
|   |       |-- RefundPolicy.cs                 [DAY 3] where each refund goes
|   |   |-- Receipts
|   |       |-- ReceiptLookup.cs                [DAY 4] a union with a closed hierarchy inside
|   |       |-- Receipt.cs                      [DAY 4] reads shared data from the closed base
|   |
|   |-- Payments.Infrastructure                 in-memory orders, fake payment gateway
|   |
|   |-- Payments.Api
|       |-- Http
|       |   |-- PaymentResponses.cs             [DAY 2] the switch that handles every case
|       |   |-- ReceiptResponses.cs             [DAY 4] the switch over the receipt union
|       |   |-- ApiErrors.cs                    [SETUP] the shape of every error
|       |-- Features
|           |-- IFeature.cs                     [SETUP] what every lesson must have
|           |-- FeatureCatalog.cs               [SETUP] the list of lessons
|           |-- Day01UnionTypes
|           |   |-- README.md                   [DAY 1] problem, solution, try it
|           |   |-- UnionTypesFeature.cs        [SETUP] adds the lesson to the home page
|           |-- Day02ExhaustiveSwitch
|           |   |-- README.md                   [DAY 2] problem, solution, try it
|           |   |-- ExhaustiveSwitchFeature.cs  [DAY 2] a switch that forgets a case, on purpose
|           |-- Day03ClosedHierarchies
|           |   |-- README.md                   [DAY 3] problem, solution, try it
|           |   |-- ClosedHierarchiesFeature.cs [DAY 3] the same switch over an open base class
|           |-- Day04UnionOrClosed
|               |-- README.md                   [DAY 4] problem, solution, try it
|               |-- UnionOrClosedFeature.cs     [DAY 4] everything under one base class, wrong on purpose
|
|-- tests
    |-- Payments.Core.Tests                     tests for the payment rules
```

Open the files in this order:

- **Day 1:** [PaymentResult.cs](src/Payments.Core/Payments/PaymentResult.cs), then [PaymentService.cs](src/Payments.Core/Payments/PaymentService.cs)
- **Day 2:** [PaymentResponses.cs](src/Payments.Api/Http/PaymentResponses.cs), then [ExhaustiveSwitchFeature.cs](src/Payments.Api/Features/Day02ExhaustiveSwitch/ExhaustiveSwitchFeature.cs)
- **Day 3:** [CompletedPayment.cs](src/Payments.Core/Refunds/CompletedPayment.cs), then [RefundPolicy.cs](src/Payments.Core/Refunds/RefundPolicy.cs)
- **Day 4:** [ReceiptLookup.cs](src/Payments.Core/Receipts/ReceiptLookup.cs), then [Receipt.cs](src/Payments.Core/Receipts/Receipt.cs), then [ReceiptResponses.cs](src/Payments.Api/Http/ReceiptResponses.cs)

Run the tests with `dotnet test`. All the requests are also in `src/Payments.Api/Payments.Api.http`.

## Add a lesson

1. Create a folder in `src/Payments.Api/Features` with a class that implements `IFeature`, and a README.
2. Add the class to `FeatureCatalog`, and a profile with its day number to `launchSettings.json`.
3. Add a row to the lessons table, mark its files in the tree with `[DAY N]`, and add them to the reading order.

## Not production code

Orders live in memory, the gateway is fake, and two simultaneous requests for one order could both be charged. A real system needs a database, a concurrency check, and an idempotency key sent to the gateway.

## Questions and ideas

Found a mistake or want an example of another feature? Open an issue.

## License

[MIT](LICENSE)
