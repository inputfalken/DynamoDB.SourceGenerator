window.BENCHMARK_DATA = {
  "lastUpdate": 1798059162063,
  "repoUrl": "https://github.com/inputfalken/DynamoDB.SourceGenerator",
  "entries": {
    "Keys and Expressions": [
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
        "date": 1798059160683,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 950.3778893397405,
            "unit": "ns",
            "range": "± 6.845770496415674"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 1261.000405039106,
            "unit": "ns",
            "range": "± 7.899181267248942"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 63.138008426217475,
            "unit": "ns",
            "range": "± 1.289692952176461"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 160.09174331596918,
            "unit": "ns",
            "range": "± 1.73111138402462"
          }
        ]
      }
    ]
  }
}