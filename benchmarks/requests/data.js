window.BENCHMARK_DATA = {
  "lastUpdate": 1798059958963,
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
        "date": 1798059591714,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 814.7011154038565,
            "unit": "ns",
            "range": "± 3.1136498419549254"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 1233.53164931706,
            "unit": "ns",
            "range": "± 10.59215179905519"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 58.09605635801951,
            "unit": "ns",
            "range": "± 0.8078603925311071"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 130.1943897008896,
            "unit": "ns",
            "range": "± 0.497029100206474"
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
        "date": 1798059958175,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 680.8871981757028,
            "unit": "ns",
            "range": "± 11.53652628614531"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 880.6108002662659,
            "unit": "ns",
            "range": "± 8.053924217557787"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 45.79768779873848,
            "unit": "ns",
            "range": "± 1.5866120663274965"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 104.33013101134982,
            "unit": "ns",
            "range": "± 1.0873347974995795"
          }
        ]
      }
    ]
  }
}