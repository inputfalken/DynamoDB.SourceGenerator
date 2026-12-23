# Benchmarks

Run these commands from the root of the repository. Published results are on the
[dashboard](https://inputfalken.github.io/DynamoDB.SourceGenerator/).

Run everything:

```shell
dotnet run --project tests/DynamoDBGenerator.SourceGenerator.Benchmarks --configuration Release -- --filter '*' --memory
```

Run one suite, such as the comparison with the AWS SDK and hand-written code:

```shell
dotnet run --project tests/DynamoDBGenerator.SourceGenerator.Benchmarks --configuration Release -- --filter '*ComparisonBenchmarks*' --memory
```

Add `--job Dry` to check that the benchmarks work without measuring them.
