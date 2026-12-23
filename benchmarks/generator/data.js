window.BENCHMARK_DATA = {
  "lastUpdate": 1798059882792,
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
        "date": 1798059526222,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 740883.7734375,
            "unit": "ns",
            "range": "± 2967.6757618811575"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 745784.6305803572,
            "unit": "ns",
            "range": "± 7534.908966668162"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 196732.96072823662,
            "unit": "ns",
            "range": "± 925.9387276138805"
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
          "id": "3230b835a68e655cf13a7666e8689bbb438b4f6b",
          "message": "Report every pair of members that share an attribute name (#263)",
          "timestamp": "2026-12-23T22:01:18+01:00",
          "tree_id": "c10dd15f940cf2864c149b083e03ed10ab8d16dd",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/3230b835a68e655cf13a7666e8689bbb438b4f6b"
        },
        "date": 1798059881675,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 1012187.4988659275,
            "unit": "ns",
            "range": "± 25946.544514160327"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 1012721.1375558035,
            "unit": "ns",
            "range": "± 9526.633875982241"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 294635.11658653844,
            "unit": "ns",
            "range": "± 1175.4658029756583"
          }
        ]
      }
    ]
  }
}