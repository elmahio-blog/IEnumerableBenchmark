```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26100.7840/24H2/2024Update/HudsonValley)
Intel Core i5-6300U CPU 2.40GHz (Max: 2.50GHz) (Skylake), 1 CPU, 4 logical and 2 physical cores
.NET SDK 10.0.100
  [Host]     : .NET 10.0.0 (10.0.0, 10.0.25.52411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.0 (10.0.0, 10.0.25.52411), X64 RyuJIT x86-64-v3


```
| Method                        | N      | Mean         | Error        | StdDev        | Median       | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|------------------------------ |------- |-------------:|-------------:|--------------:|-------------:|------:|--------:|-------:|----------:|------------:|
| **List_For_Optimized**            | **1000**   |   **1,482.9 ns** |     **29.62 ns** |      **42.48 ns** |   **1,478.7 ns** |  **1.00** |    **0.04** |      **-** |         **-** |          **NA** |
| List_Foreach                  | 1000   |     769.2 ns |     15.35 ns |      28.84 ns |     760.7 ns |  0.52 |    0.02 |      - |         - |          NA |
| IEnumerable_Interface_Foreach | 1000   |     996.3 ns |     29.60 ns |      85.86 ns |     969.5 ns |  0.67 |    0.06 |      - |         - |          NA |
| IEnumerable_Linq_Deferred     | 1000   |   4,565.3 ns |    268.40 ns |     791.37 ns |   4,528.8 ns |  3.08 |    0.54 | 0.0458 |      80 B |          NA |
| Yield_Return_Enumeration      | 1000   |   4,295.3 ns |    208.15 ns |     613.75 ns |   4,125.1 ns |  2.90 |    0.42 |      - |         - |          NA |
| Multiple_Enumeration          | 1000   |   3,877.1 ns |    127.64 ns |     366.21 ns |   3,773.7 ns |  2.62 |    0.26 | 0.0458 |      80 B |          NA |
| Span_For                      | 1000   |     877.7 ns |      9.05 ns |       8.47 ns |     874.6 ns |  0.59 |    0.02 |      - |         - |          NA |
|                               |        |              |              |               |              |       |         |        |           |             |
| **List_For_Optimized**            | **100000** | **137,005.1 ns** |    **538.31 ns** |     **503.54 ns** | **136,956.3 ns** |  **1.00** |    **0.01** |      **-** |         **-** |          **NA** |
| List_Foreach                  | 100000 | 140,313.2 ns |  2,558.67 ns |   2,393.38 ns | 140,472.3 ns |  1.02 |    0.02 |      - |         - |          NA |
| IEnumerable_Interface_Foreach | 100000 | 128,770.5 ns |  9,130.38 ns |  26,921.14 ns | 126,787.4 ns |  0.94 |    0.20 |      - |         - |          NA |
| IEnumerable_Linq_Deferred     | 100000 |           NA |           NA |            NA |           NA |     ? |       ? |     NA |        NA |           ? |
| Yield_Return_Enumeration      | 100000 | 471,503.3 ns | 28,348.66 ns |  83,586.67 ns | 460,538.8 ns |  3.44 |    0.61 |      - |         - |          NA |
| Multiple_Enumeration          | 100000 | 549,135.7 ns | 37,791.19 ns | 111,428.19 ns | 592,920.6 ns |  4.01 |    0.81 |      - |      80 B |          NA |
| Span_For                      | 100000 |  89,248.6 ns |  1,764.96 ns |   2,101.06 ns |  88,238.3 ns |  0.65 |    0.02 |      - |         - |          NA |

Benchmarks with issues:
  EnumerationBenchmarks.IEnumerable_Linq_Deferred: DefaultJob [N=100000]
