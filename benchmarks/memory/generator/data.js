window.BENCHMARK_DATA = {
  "lastUpdate": 1798059529739,
  "repoUrl": "https://github.com/inputfalken/DynamoDB.SourceGenerator",
  "entries": {
    "Source Generator Memory": [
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
        "date": 1798059110163,
        "tool": "customSmallerIsBetter",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 436177,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 431377,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 59667,
            "unit": "B"
          }
        ]
      },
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
          "id": "3e78c7b449879f8a5ff83e6a9871bd0162981694",
          "message": "Keep values that a constructor default or another constructor replaced (#262)",
          "timestamp": "2026-12-23T21:55:13+01:00",
          "tree_id": "0aef3971aae5e37c2820ff5f456f93b111b9e46d",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/3e78c7b449879f8a5ff83e6a9871bd0162981694"
        },
        "date": 1798059529141,
        "tool": "customSmallerIsBetter",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 435673,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 431305,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 59947,
            "unit": "B"
          }
        ]
      }
    ]
  }
}