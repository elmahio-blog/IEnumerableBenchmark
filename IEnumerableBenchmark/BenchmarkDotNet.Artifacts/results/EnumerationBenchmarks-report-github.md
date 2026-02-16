```

BenchmarkDotNet v0.15.8, Windows 11 (10.0.26100.7840/24H2/2024Update/HudsonValley)
Intel Core i5-6300U CPU 2.40GHz (Max: 2.50GHz) (Skylake), 1 CPU, 4 logical and 2 physical cores
.NET SDK 10.0.100
  [Host]     : .NET 10.0.0 (10.0.0, 10.0.25.52411), X64 RyuJIT x86-64-v3
  DefaultJob : .NET 10.0.0 (10.0.0, 10.0.25.52411), X64 RyuJIT x86-64-v3


```
| Method               | N      | Mean         | Error        | StdDev       | Median       | Ratio | RatioSD | Gen0   | Allocated | Alloc Ratio |
|--------------------- |------- |-------------:|-------------:|-------------:|-------------:|------:|--------:|-------:|----------:|------------:|
| **List_For**             | **1000**   |     **947.1 ns** |     **25.18 ns** |     **71.02 ns** |     **913.9 ns** |  **1.01** |    **0.10** |      **-** |         **-** |          **NA** |
| List_Foreach         | 1000   |   1,440.0 ns |     22.55 ns |     32.35 ns |   1,430.4 ns |  1.53 |    0.11 |      - |         - |          NA |
| IEnumerable_Foreach  | 1000   |   6,403.0 ns |    162.87 ns |    454.01 ns |   6,226.6 ns |  6.79 |    0.66 | 0.0229 |      40 B |          NA |
| Array_Foreach        | 1000   |     597.3 ns |      7.20 ns |      6.38 ns |     593.6 ns |  0.63 |    0.04 |      - |         - |          NA |
| Linq_Deferred        | 1000   |   4,369.0 ns |    150.76 ns |    422.75 ns |   4,182.4 ns |  4.64 |    0.55 | 0.0610 |     104 B |          NA |
| Yield_Enumeration    | 1000   |   2,432.6 ns |     48.58 ns |     59.66 ns |   2,442.2 ns |  2.58 |    0.18 |      - |         - |          NA |
| Multiple_Enumeration | 1000   |   4,019.0 ns |    178.31 ns |    497.06 ns |   3,804.7 ns |  4.26 |    0.60 | 0.0916 |     144 B |          NA |
| Span_For             | 1000   |   1,402.8 ns |     18.98 ns |     16.82 ns |   1,398.6 ns |  1.49 |    0.10 |      - |         - |          NA |
|                      |        |              |              |              |              |       |         |        |           |             |
| **List_For**             | **100000** |  **89,711.5 ns** |  **1,742.02 ns** |  **1,710.89 ns** |  **89,168.9 ns** |  **1.00** |    **0.03** |      **-** |         **-** |          **NA** |
| List_Foreach         | 100000 |  75,348.1 ns |  1,448.29 ns |  1,283.88 ns |  75,069.7 ns |  0.84 |    0.02 |      - |         - |          NA |
| IEnumerable_Foreach  | 100000 | 634,501.9 ns | 12,681.35 ns | 34,928.14 ns | 649,132.0 ns |  7.08 |    0.41 |      - |      40 B |          NA |
| Array_Foreach        | 100000 |  58,740.2 ns |    503.23 ns |    470.72 ns |  58,436.1 ns |  0.65 |    0.01 |      - |         - |          NA |
| Linq_Deferred        | 100000 |           NA |           NA |           NA |           NA |     ? |       ? |     NA |        NA |           ? |
| Yield_Enumeration    | 100000 | 230,605.9 ns |  1,503.42 ns |  1,332.75 ns | 230,244.8 ns |  2.57 |    0.05 |      - |         - |          NA |
| Multiple_Enumeration | 100000 | 415,383.4 ns |  3,803.65 ns |  3,176.22 ns | 414,026.6 ns |  4.63 |    0.09 |      - |     144 B |          NA |
| Span_For             | 100000 |  58,595.5 ns |    999.37 ns |    981.51 ns |  58,176.1 ns |  0.65 |    0.02 |      - |         - |          NA |

Benchmarks with issues:
  EnumerationBenchmarks.Linq_Deferred: DefaultJob [N=100000]
