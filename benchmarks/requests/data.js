window.BENCHMARK_DATA = {
  "lastUpdate": 1798502371613,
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
          "id": "203c4cb9934002583e7db2729fea0a3d0167955c",
          "message": "Support AWSConfigs.InitializeCollections when reading and saving (#264)",
          "timestamp": "2026-12-24T00:28:46+01:00",
          "tree_id": "38be7f57f59752f38b6add0dff161ca205b1ba7b",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/203c4cb9934002583e7db2729fea0a3d0167955c"
        },
        "date": 1798068665740,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 803.6894001642863,
            "unit": "ns",
            "range": "± 10.084881538666"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 1177.5034051118073,
            "unit": "ns",
            "range": "± 31.92424748454225"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 49.447687776465166,
            "unit": "ns",
            "range": "± 1.1176288215091605"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 105.8184622577999,
            "unit": "ns",
            "range": "± 2.729422453834856"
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
            "email": "robert.andersson.swe@gmail.com",
            "name": "Robert Andersson",
            "username": "inputfalken"
          },
          "distinct": true,
          "id": "b0377460f547d668241bfb0c3cc9a4bbe5153376",
          "message": "Keep read-only members that a second constructor fills, and check the resolved index keys",
          "timestamp": "2026-12-24T11:48:15+01:00",
          "tree_id": "2fd2455f02b131c99922d32bc57847225918bbe2",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/b0377460f547d668241bfb0c3cc9a4bbe5153376"
        },
        "date": 1798109431413,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 670.9708937327067,
            "unit": "ns",
            "range": "± 6.0723888178005225"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 836.6877997471736,
            "unit": "ns",
            "range": "± 7.5056817581644655"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 40.795164602994916,
            "unit": "ns",
            "range": "± 0.2906586242426382"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 98.60454673426491,
            "unit": "ns",
            "range": "± 0.34071216018252937"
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
          "id": "4120f1502b7dc162a6023d9deeab63d2525efde7",
          "message": "Merge pull request #272 from inputfalken/support-remaining-declarations\n\nSupport more declarations and report the rest with clear errors",
          "timestamp": "2026-12-24T11:51:46+01:00",
          "tree_id": "78b803bfda8a63be9d41ca2f7f30f7fd6a3c6924",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/4120f1502b7dc162a6023d9deeab63d2525efde7"
        },
        "date": 1798109801548,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 654.9082053991465,
            "unit": "ns",
            "range": "± 5.709949439042432"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 860.0798736299787,
            "unit": "ns",
            "range": "± 8.064229958455128"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 41.83191773891449,
            "unit": "ns",
            "range": "± 0.44336511878648016"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 102.4516454253878,
            "unit": "ns",
            "range": "± 0.5609424276445851"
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
          "id": "44273d07f2a651eff34959f7e45716d845b50e62",
          "message": "Remove redundant code (#274)\n\n* Report saved values that a constructor default would replace\n\n* Support more declarations and report the rest with clear errors\n\n* Fix findings from the independent review\n\n* Support types from referenced projects in the IDE and report more unusable declarations\n\n* Remove redundant code\n\n* Report entity types without type arguments with a fitting error",
          "timestamp": "2026-12-24T11:54:39+01:00",
          "tree_id": "6a52e9293722c36559faaa264b8a0cbfa4377bfe",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/44273d07f2a651eff34959f7e45716d845b50e62"
        },
        "date": 1798110135648,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 830.6708693186442,
            "unit": "ns",
            "range": "± 5.391427735059139"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 1116.0489574159894,
            "unit": "ns",
            "range": "± 6.345029625838842"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 54.504601166798516,
            "unit": "ns",
            "range": "± 0.5038961940049209"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 131.09783468927657,
            "unit": "ns",
            "range": "± 0.6764865683548692"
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
          "id": "1fed329c51a1b4cbb3fe39f6d93e2f96d06272bb",
          "message": "Improve the documentation of the public API (#275)\n\n* Describe the intent and usage of the public API\n\n* Replace internal comments with descriptive names",
          "timestamp": "2026-12-24T12:18:06+01:00",
          "tree_id": "6848521cb20bdc6d5fb21ebbd5edc003a706e878",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/1fed329c51a1b4cbb3fe39f6d93e2f96d06272bb"
        },
        "date": 1798111192232,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 495.76355416434154,
            "unit": "ns",
            "range": "± 8.10497423223256"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 701.2776868184408,
            "unit": "ns",
            "range": "± 9.250964644453601"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 28.243320878062928,
            "unit": "ns",
            "range": "± 0.40378579201114284"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 72.72474343776703,
            "unit": "ns",
            "range": "± 1.1259007870273487"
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
          "id": "a15a608acdd08e127df534107474bab76e64f9fd",
          "message": "Remove dead code and use built-in .NET and Roslyn features (#279)\n\nDrop checks that can never fail, and replace own helpers with what the framework offers. Generated code no longer repeats null checks. Behavior stays the same.",
          "timestamp": "2026-12-24T12:45:43+01:00",
          "tree_id": "fdcef118507897dc3edac09b73d0158eeff07cd7",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/a15a608acdd08e127df534107474bab76e64f9fd"
        },
        "date": 1798112877463,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 889.9444268544515,
            "unit": "ns",
            "range": "± 12.87071825674044"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 1248.6487077985491,
            "unit": "ns",
            "range": "± 16.857067717120295"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 52.46920416355133,
            "unit": "ns",
            "range": "± 0.809551290208663"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 132.03993697166442,
            "unit": "ns",
            "range": "± 1.4777312553780968"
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
          "id": "270cdbe65d01cb172899e82afa3fd86cdacfb676",
          "message": "Report structs whose read-only members would lose their values (#276)",
          "timestamp": "2026-12-24T12:49:48+01:00",
          "tree_id": "2bfcae44daea96d2f6fbb675de24ff0964ac2a1c",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/270cdbe65d01cb172899e82afa3fd86cdacfb676"
        },
        "date": 1798113259827,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 658.5043232991145,
            "unit": "ns",
            "range": "± 7.776068230732015"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 887.6318078358968,
            "unit": "ns",
            "range": "± 9.928735412715142"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 43.955242151021956,
            "unit": "ns",
            "range": "± 0.8433317124167691"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 95.84003525177637,
            "unit": "ns",
            "range": "± 0.9838704768880182"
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
          "distinct": false,
          "id": "fb52f24f9a2e34818f2beb6f050aef7aaa3770a4",
          "message": "Make error messages say what is wrong and what to do (#280)\n\n* Make the errors for keys and constructors say what to do\n\n* Make the other error messages say what is wrong and what to do\n\n* Give all error messages the same format\n\n* Correct misleading error messages and leave out key values",
          "timestamp": "2026-12-25T01:40:39+01:00",
          "tree_id": "89752ab61351d826a31479782d7955e6ee40e673",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/fb52f24f9a2e34818f2beb6f050aef7aaa3770a4"
        },
        "date": 1798159429685,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 793.8455070389641,
            "unit": "ns",
            "range": "± 16.255279055343077"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 1196.1666046142577,
            "unit": "ns",
            "range": "± 30.75847707126101"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 50.04155605324244,
            "unit": "ns",
            "range": "± 2.3249440781579778"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 106.22888556241989,
            "unit": "ns",
            "range": "± 10.632991411207945"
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
          "id": "dc85841dcb7f00fc83aeb03af1cdf5ec1ca6f66d",
          "message": "Merge pull request #281 from inputfalken/remove-unused-internal-helpers\n\nRemove internal code that the generator does not need",
          "timestamp": "2026-12-25T12:45:51+01:00",
          "tree_id": "c92864dd97e77f3e06a98ec3384057f05650c1da",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/dc85841dcb7f00fc83aeb03af1cdf5ec1ca6f66d"
        },
        "date": 1798199319492,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 885.5651905801561,
            "unit": "ns",
            "range": "± 19.00411351429354"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 1171.1565756116595,
            "unit": "ns",
            "range": "± 7.878050919146145"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 53.640277951955795,
            "unit": "ns",
            "range": "± 1.9829746160777577"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 144.31301897366842,
            "unit": "ns",
            "range": "± 1.40356797518875"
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
          "id": "30454b57750e36afaf473d06091bbe811df53175",
          "message": "Merge pull request #283 from inputfalken/speed-up-generated-code\n\nMake generated code faster with less internal code",
          "timestamp": "2026-12-25T12:49:20+01:00",
          "tree_id": "de796373b29de65cd1fa4b3b88d9f5505a3a3f71",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/30454b57750e36afaf473d06091bbe811df53175"
        },
        "date": 1798199674374,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 495.8990626653036,
            "unit": "ns",
            "range": "± 4.430324436288003"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 733.091171391805,
            "unit": "ns",
            "range": "± 9.301575057353578"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 50.24168583552043,
            "unit": "ns",
            "range": "± 0.4384022739074507"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 127.50040608958194,
            "unit": "ns",
            "range": "± 2.8828986293524617"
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
          "id": "4c4a18bcac5e1f80447630825ffd57dd3f74d63f",
          "message": "Make marshalling faster and generate less code (#285)\n\n* Move repeated generated code into shared helpers\n\n* Convert collections faster\n\n* Write objects with nullable members faster\n\n* Remove the slow start of enums stored as lower- or upper-case names\n\n* Create expressions faster for types without nested objects\n\n* Check required nested objects for null once\n\n* Test collections that inherit a built-in type",
          "timestamp": "2026-12-25T14:15:30+01:00",
          "tree_id": "7ab3585ea0a5060425ac5550805bc16b9e8a92f4",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/4c4a18bcac5e1f80447630825ffd57dd3f74d63f"
        },
        "date": 1798204655089,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 359.56986904144287,
            "unit": "ns",
            "range": "± 2.117207327608097"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 558.3175846735636,
            "unit": "ns",
            "range": "± 3.290567783788163"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 47.289897497211186,
            "unit": "ns",
            "range": "± 0.3270909712109014"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 132.87364209493,
            "unit": "ns",
            "range": "± 1.2954161753073459"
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
          "id": "0aeb88306b6cc8237f08e016771135cb57379b0d",
          "message": "Combine both NuGet packages into one (#288)\n\n* Ship the source generator in the DynamoDBGenerator package\n\n* Remove an attribute that has no effect\n\n* Only publish the combined package and test it with a single file",
          "timestamp": "2026-12-25T16:05:48+01:00",
          "tree_id": "01122772967963eb28b9901486b51d199e192b12",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/0aeb88306b6cc8237f08e016771135cb57379b0d"
        },
        "date": 1798211319332,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 197.9826830625534,
            "unit": "ns",
            "range": "± 7.308543963425314"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 290.07004392848296,
            "unit": "ns",
            "range": "± 5.873069587594861"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 31.04318067077863,
            "unit": "ns",
            "range": "± 1.4678972328281248"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 76.0845000403268,
            "unit": "ns",
            "range": "± 0.7884683039028664"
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
          "id": "1e0e8cd9e8089442f65dd318e1767b472e9b4678",
          "message": "Make expressions faster with a simpler internal API (#286)\n\n* Create expressions faster and share the key code of a marshaller\n\n* Explain why names can repeat and test it\n\n* Name the test after what it checks",
          "timestamp": "2026-12-25T16:23:05+01:00",
          "tree_id": "6cda960347c7c5bcc84b85c249737aff5c2769af",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/1e0e8cd9e8089442f65dd318e1767b472e9b4678"
        },
        "date": 1798212329376,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 244.15909198125203,
            "unit": "ns",
            "range": "± 3.2070932776687813"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 309.0694093386332,
            "unit": "ns",
            "range": "± 3.0602166278807457"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 41.82526133528778,
            "unit": "ns",
            "range": "± 1.242892513334676"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 96.85244931777318,
            "unit": "ns",
            "range": "± 1.7516611776528621"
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
          "id": "631e7937f035eacdfa379565fc9fb1704f1a23ad",
          "message": "Let generic code use the partition and range key in expressions (#290)\n\n* Let generic code use the partition and range key in expressions\n\n* Make the errors for missing keys clearer\n\n* Tell consumers not to implement the generated interfaces\n\n* Remove redundant parts from the key tests\n\n* Say why a tracker does not provide a key",
          "timestamp": "2026-12-29T00:56:29+01:00",
          "tree_id": "0b2bf36487ab77107f830ecba76feecbef1119ce",
          "url": "https://github.com/inputfalken/DynamoDB.SourceGenerator/commit/631e7937f035eacdfa379565fc9fb1704f1a23ad"
        },
        "date": 1798502370916,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Update",
            "value": 350.61639552646216,
            "unit": "ns",
            "range": "± 9.784342663522166"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Expression_Query",
            "value": 385.198025486686,
            "unit": "ns",
            "range": "± 8.853843859663831"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Primary",
            "value": 56.22581810386557,
            "unit": "ns",
            "range": "± 1.3378012879743932"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling.RequestBenchmarks.Key_Index",
            "value": 110.51527987299738,
            "unit": "ns",
            "range": "± 3.7033410517655754"
          }
        ]
      }
    ]
  }
}