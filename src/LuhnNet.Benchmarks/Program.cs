using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Configs;
using BenchmarkDotNet.Running;
using LuhnNet;
using LuhnNet.Test;

BenchmarkSwitcher.FromAssembly(typeof(LuhnBenchmarks).Assembly).Run(args);

[MemoryDiagnoser]
[GroupBenchmarksBy(BenchmarkLogicalGroupRule.ByCategory)]
[CategoriesColumn]
public class LuhnBenchmarks
{
    // 16 digits, 16 digits with spaces, and 28 digits (the longest input 2.0.0 handles correctly).
    [Params("4012001037141112", "5555 6666 7777 8884", "1234567890123456789012345678")]
    public string Number { get; set; } = "";

    [Benchmark(Baseline = true), BenchmarkCategory("IsValid")]
    public bool IsValid_2_0() => LegacyLuhn.IsValid(Number);

    [Benchmark, BenchmarkCategory("IsValid")]
    public bool IsValid_3_0() => Luhn.IsValid(Number);

    [Benchmark(Baseline = true), BenchmarkCategory("CheckDigit")]
    public byte CheckDigit_2_0() => LegacyLuhn.CalculateCheckDigit(Number);

    [Benchmark, BenchmarkCategory("CheckDigit")]
    public byte CheckDigit_3_0() => Luhn.CalculateCheckDigit(Number);
}
