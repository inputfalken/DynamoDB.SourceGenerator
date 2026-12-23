window.BENCHMARK_DATA = {
  "lastUpdate": 1798059108673,
  "repoUrl": "https://github.com/inputfalken/DynamoDB.SourceGenerator",
  "entries": {
    "Source Generator": [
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
        "date": 1798059107839,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 535856.1748798077,
            "unit": "ns",
            "range": "± 6210.41569106773"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 538247.91890625,
            "unit": "ns",
            "range": "± 14258.41835170361"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 125485.60363769531,
            "unit": "ns",
            "range": "± 2393.643097783168"
          }
        ]
      }
    ]
  }
}