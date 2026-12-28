window.BENCHMARK_DATA = {
  "lastUpdate": 1798502267330,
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
        "date": 1798068612485,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 997929.4342447916,
            "unit": "ns",
            "range": "± 1423.4922866043055"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 976802.2140625,
            "unit": "ns",
            "range": "± 2803.4766333044204"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 298969.0505719866,
            "unit": "ns",
            "range": "± 2347.6500916054083"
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
        "date": 1798109390950,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 792900.1634615385,
            "unit": "ns",
            "range": "± 3464.941028485753"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 811897.9849330357,
            "unit": "ns",
            "range": "± 2057.254493898024"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 142652.1639873798,
            "unit": "ns",
            "range": "± 574.1433152678707"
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
        "date": 1798109763151,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 1382390.18203125,
            "unit": "ns",
            "range": "± 22589.390016459132"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 1385440.7559895834,
            "unit": "ns",
            "range": "± 12059.670901887308"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 317454.58567708335,
            "unit": "ns",
            "range": "± 2039.541671748095"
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
        "date": 1798110094114,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 1414454.5369591345,
            "unit": "ns",
            "range": "± 18881.04338765676"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 1397800.8959821428,
            "unit": "ns",
            "range": "± 44844.34130350759"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 315214.72630208335,
            "unit": "ns",
            "range": "± 4178.247076786519"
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
        "date": 1798111161982,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 1216195.2256433824,
            "unit": "ns",
            "range": "± 21993.139355238214"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 1228546.4744318181,
            "unit": "ns",
            "range": "± 40362.143673581966"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 182115.28955078125,
            "unit": "ns",
            "range": "± 1080.7969140865293"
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
        "date": 1798112825929,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 815720.5305232558,
            "unit": "ns",
            "range": "± 30212.22703058477"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 778115.9534040178,
            "unit": "ns",
            "range": "± 30557.44268873851"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 135442.88739013672,
            "unit": "ns",
            "range": "± 2479.2661669410354"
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
        "date": 1798113213292,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 1073037.1807154606,
            "unit": "ns",
            "range": "± 35106.984036790855"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 1062270.1158405172,
            "unit": "ns",
            "range": "± 29981.421624473704"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 205273.26701472356,
            "unit": "ns",
            "range": "± 747.9597262977493"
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
        "date": 1798159314757,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 783524.28125,
            "unit": "ns",
            "range": "± 25534.027280295646"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 778845.2058293269,
            "unit": "ns",
            "range": "± 20526.757334460115"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 128246.32822963169,
            "unit": "ns",
            "range": "± 1406.8428982362284"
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
        "date": 1798199254623,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 1381346.5561899038,
            "unit": "ns",
            "range": "± 16695.44757199323"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 1392744.5359375,
            "unit": "ns",
            "range": "± 16698.23435278477"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 316865.7812825521,
            "unit": "ns",
            "range": "± 1837.2097714423307"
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
        "date": 1798199624155,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 1059647.9207589286,
            "unit": "ns",
            "range": "± 3140.2732746437723"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 1057036.1918945312,
            "unit": "ns",
            "range": "± 19534.324475472207"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 151332.27291666667,
            "unit": "ns",
            "range": "± 1375.9772796449836"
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
        "date": 1798204628376,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 1303627.0648674243,
            "unit": "ns",
            "range": "± 37257.45721004177"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 1285035.640904018,
            "unit": "ns",
            "range": "± 3418.706083639293"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 259306.29649939903,
            "unit": "ns",
            "range": "± 1060.7861827299091"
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
        "date": 1798211223242,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 772018.1359707447,
            "unit": "ns",
            "range": "± 28478.440451013445"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 764774.8745888158,
            "unit": "ns",
            "range": "± 11802.096037355219"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 132033.51470947266,
            "unit": "ns",
            "range": "± 2451.780865763996"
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
        "date": 1798212253680,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 719138.4356617647,
            "unit": "ns",
            "range": "± 14307.571516440361"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 728605.6286621094,
            "unit": "ns",
            "range": "± 22087.640912274357"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 125347.48583984375,
            "unit": "ns",
            "range": "± 779.2373705201458"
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
        "date": 1798502266639,
        "tool": "benchmarkdotnet",
        "benches": [
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_FirstRun",
            "value": 1025258.4544270834,
            "unit": "ns",
            "range": "± 3074.2408800405415"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterPropertyEdit",
            "value": 998960.4046875,
            "unit": "ns",
            "range": "± 4138.274287383694"
          },
          {
            "name": "DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation.GeneratorBenchmarks.Generate_AfterMethodEdit",
            "value": 206649.7195638021,
            "unit": "ns",
            "range": "± 1568.8271117384068"
          }
        ]
      }
    ]
  }
}