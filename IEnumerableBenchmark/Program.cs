using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;

BenchmarkRunner.Run<EnumerationBenchmarks>();

[MemoryDiagnoser]
public class EnumerationBenchmarks
{
    private List<int> _list = null!;
    private IEnumerable<int> _interfaceEnumerable = null!;
    private IEnumerable<int> _linqEnumerable = null!;
    private IEnumerable<int> _yieldEnumerable = null!;

    [Params(1000, 100_000)]
    public int N;

    [GlobalSetup]
    public void Setup()
    {
        _list = Enumerable.Range(1, N).ToList();

        // Same data, but abstracted as interface
        _interfaceEnumerable = _list;

        // Deferred LINQ pipeline (iterator chain)
        _linqEnumerable = _list
            .Where(x => x % 2 == 0)
            .Select(x => x * 2);

        // yield return (state machine allocation)
        _yieldEnumerable = YieldSequence();
    }

    private IEnumerable<int> YieldSequence()
    {
        foreach (var x in _list)
        {
            if (x % 2 == 0)
                yield return x * 2;
        }
    }

    // -------------------------------
    // BASELINE – Fastest Expected
    // -------------------------------
    [Benchmark(Baseline = true)]
    public int List_For_Optimized()
    {
        int sum = 0;
        var list = _list;
        int count = list.Count;

        for (int i = 0; i < count; i++)
        {
            var x = list[i];
            if (x % 2 == 0)
                sum += x * 2;
        }

        return sum;
    }

    // -------------------------------
    // List Foreach (struct enumerator)
    // -------------------------------
    [Benchmark]
    public int List_Foreach()
    {
        int sum = 0;

        foreach (var x in _list)
        {
            if (x % 2 == 0)
                sum += x * 2;
        }

        return sum;
    }

    // -------------------------------
    // IEnumerable interface dispatch
    // -------------------------------
    [Benchmark]
    public int IEnumerable_Interface_Foreach()
    {
        int sum = 0;

        foreach (var x in _interfaceEnumerable)
        {
            if (x % 2 == 0)
                sum += x * 2;
        }

        return sum;
    }

    // -------------------------------
    // Deferred LINQ (iterator chain)
    // -------------------------------
    [Benchmark]
    public int IEnumerable_Linq_Deferred()
    {
        return _linqEnumerable.Sum();
    }

    // -------------------------------
    // yield return state machine
    // -------------------------------
    [Benchmark]
    public int Yield_Return_Enumeration()
    {
        int sum = 0;

        foreach (var x in _yieldEnumerable)
        {
            sum += x;
        }

        return sum;
    }

    // -------------------------------
    // Multiple Enumeration
    // -------------------------------
    [Benchmark]
    public int Multiple_Enumeration()
    {
        int sum = 0;

        if (_linqEnumerable.Any())   // first enumeration
        {
            foreach (var x in _linqEnumerable) // second enumeration
            {
                sum += x;
            }
        }

        return sum;
    }

    // -------------------------------
    // Span<T> (true hot path baseline)
    // -------------------------------
    [Benchmark]
    public int Span_For()
    {
        int sum = 0;
        var span = CollectionsMarshal.AsSpan(_list);

        for (int i = 0; i < span.Length; i++)
        {
            var x = span[i];
            if (x % 2 == 0)
                sum += x * 2;
        }

        return sum;
    }
}


/*using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using System;
using System.Collections.Generic;
using System.Linq;

BenchmarkRunner.Run<EnumerationBenchmarks>();

[MemoryDiagnoser] // Shows allocations
public class EnumerationBenchmarks
{
    private List<int> _list = null!;
    private IEnumerable<int> _ienumerable = null!;

    [Params(1000, 100_000)]
    public int N;

    [GlobalSetup]
    public void Setup()
    {
        _list = Enumerable.Range(1, N).ToList();
        _ienumerable = _list; // same data, different abstraction
    }

    // 1️⃣ IEnumerable + LINQ
    [Benchmark]
    public int IEnumerable_Linq()
    {
        return _ienumerable
            .Where(x => x % 2 == 0)
            .Select(x => x * 2)
            .Sum();
    }

    // 2️⃣ IEnumerable + foreach
    [Benchmark]
    public int IEnumerable_Foreach()
    {
        int sum = 0;
        foreach (var x in _ienumerable)
        {
            if (x % 2 == 0)
                sum += x * 2;
        }
        return sum;
    }

    // 3️⃣ List + foreach
    [Benchmark]
    public int List_Foreach()
    {
        int sum = 0;
        foreach (var x in _list)
        {
            if (x % 2 == 0)
                sum += x * 2;
        }
        return sum;
    }

    // 4️⃣ List + for (fastest baseline)
    [Benchmark]
    public int List_For()
    {
        int sum = 0;
        for (int i = 0; i < _list.Count; i++)
        {
            var x = _list[i];
            if (x % 2 == 0)
                sum += x * 2;
        }
        return sum;
    }
}*/