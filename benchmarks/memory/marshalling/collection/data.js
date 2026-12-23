window.BENCHMARK_DATA = {
  "lastUpdate": 1798059362014,
  "repoUrl": "https://github.com/inputfalken/DynamoDB.SourceGenerator",
  "entries": {
    "Collection Marshalling Memory": [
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
        "date": 1798059361676,
        "tool": "customSmallerIsBetter",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Unmarshall_Dictionary",
            "value": 296,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Marshall_Dictionary",
            "value": 840,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Unmarshall_StringHashSet",
            "value": 200,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Marshall_StringHashSet",
            "value": 384,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Unmarshall_StringList",
            "value": 104,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Marshall_StringList",
            "value": 648,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Unmarshall_StringReadOnlyList",
            "value": 72,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Marshall_StringReadOnlyList",
            "value": 808,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Unmarshall_IntHashSet",
            "value": 192,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Marshall_IntHashSet",
            "value": 424,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Unmarshall_KeyValuePairList",
            "value": 128,
            "unit": "B"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.CollectionBenchmarks.Marshall_KeyValuePairList",
            "value": 1824,
            "unit": "B"
          }
        ]
      }
    ]
  }
}