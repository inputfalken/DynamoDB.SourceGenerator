window.BENCHMARK_DATA = {
  "lastUpdate": 1798059164282,
  "repoUrl": "https://github.com/inputfalken/DynamoDB.SourceGenerator",
  "entries": {
    "Keys and Expressions Memory": [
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
        "date": 1798059163706,
        "tool": "customSmallerIsBetter",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 2560,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 2664,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 304,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 592,
            "unit": "B"
          }
        ]
      }
    ]
  }
}