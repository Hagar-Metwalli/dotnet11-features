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

## Structure

```text
src/
  Payments.Core            Orders, payment rules, and the unions. No dependencies.
  Payments.Infrastructure  In-memory orders and a fake payment gateway.
  Payments.Api             The API, the pages, and one folder for each lesson in Features/.
tests/
  Payments.Core.Tests      Tests for the payment rules.
```

Run the tests with `dotnet test`. All the requests are also in `src/Payments.Api/Payments.Api.http`.

## Add a lesson

1. Create a folder in `src/Payments.Api/Features` with a class that implements `IFeature`, and a README.
2. Add the class to `FeatureCatalog`, and a profile with its day number to `launchSettings.json`.
3. Add a row to the table above.

## Not production code

Orders live in memory, the gateway is fake, and two simultaneous requests for one order could both be charged. A real system needs a database, a concurrency check, and an idempotency key sent to the gateway.

## Questions and ideas

Found a mistake or want an example of another feature? Open an issue.

## License

[MIT](LICENSE)
