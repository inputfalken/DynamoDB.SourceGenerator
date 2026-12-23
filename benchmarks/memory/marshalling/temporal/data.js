window.BENCHMARK_DATA = {
  "lastUpdate": 1798059308100,
  "repoUrl": "https://github.com/inputfalken/DynamoDB.SourceGenerator",
  "entries": {
    "Temporal Marshalling Memory": [
      {
        "commit": {
          "author": {
            "email": "inputfalken@gmail.com",
            "name": "Robert Andersson",
            "username": "inputfalken"
          },
          "committer": {
            "email": "noreply@github.com",
            "name": "GitHub",
            "username": "web-flow"
          },
          "distinct": true,
          "id": "212ce6424914d103484183186b6aeef3a3a2e3eb",
          "message": "Cover more in the benchmarks and publish memory use (#265)\n\n* Cover more in the benchmarks and publish memory use\n\n* Show the benchmarked person on the dashboard",
          "timestamp": "2026-12-23T21:50:37+01:00",
          "tree_id": "8a63aba652144f22cdb8bff65b8530578e2c06d7",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/212ce6424914d103484183186b6aeef3a3a2e3eb"
        },
        "date": 1798059307889,
        "tool": "customSmallerIsBetter",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.TemporalBenchmarks.Unmarshall_TimeOnly",
            "value": 24,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.TemporalBenchmarks.Marshall_TimeOnly",
            "value": 360,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.TemporalBenchmarks.Unmarshall_DateOnly",
            "value": 24,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.TemporalBenchmarks.Marshall_DateOnly",
            "value": 352,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.TemporalBenchmarks.Unmarshall_DateTimeOffset",
            "value": 32,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.TemporalBenchmarks.Marshall_DateTimeOffset",
            "value": 392,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.TemporalBenchmarks.Unmarshall_DateTime",
            "value": 24,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.TemporalBenchmarks.Marshall_DateTime",
            "value": 384,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.TemporalBenchmarks.Unmarshall_TimeSpan",
            "value": 24,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.TemporalBenchmarks.Marshall_TimeSpan",
            "value": 360,
            "unit": "B"
          }
        ]
      }
    ]
  }
}