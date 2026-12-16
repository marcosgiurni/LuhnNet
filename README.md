# LuhnNet

[![CI](https://github.com/marcosgiurni/LuhnNet/actions/workflows/ci.yml/badge.svg?branch=master)](https://github.com/marcosgiurni/LuhnNet/actions/workflows/ci.yml)
[![NuGet](https://img.shields.io/nuget/v/LuhnNet)](https://www.nuget.org/packages/LuhnNet)
[![Downloads](https://img.shields.io/nuget/dt/LuhnNet)](https://www.nuget.org/packages/LuhnNet)

Fast, allocation-free validation and check digit calculation for .NET using the [Luhn (mod 10) algorithm](https://en.wikipedia.org/wiki/Luhn_algorithm).

The Luhn algorithm is used by payment card numbers, IMEIs and many other identifiers to catch typing mistakes. It is a checksum, not a security feature: a valid number is not necessarily a real or active one.

## API at a glance

All methods are on the static class `LuhnNet.Luhn`.

| Method | Purpose | Bad input |
| --- | --- | --- |
| `bool IsValid(string number)` | Checks a number that includes its check digit, such as a full credit card number or IMEI | Throws |
| `byte CalculateCheckDigit(string number)` | Returns the check digit (0-9) to append to a number | Throws |
| `bool TryCalculateCheckDigit(string? number, out byte checkDigit)` | Same as `CalculateCheckDigit`, returns `false` instead of throwing | Returns `false` |

Each method also has a `ReadOnlySpan<char>` overload on .NET 10 or later.

## Installation

```shell
dotnet add package LuhnNet
```

## Usage

```csharp
using LuhnNet;

// Validate a number that includes its check digit. Spaces are ignored.
bool isValid = Luhn.IsValid("5555 6666 7777 8884"); // true

// Calculate the check digit of a number that does not have it yet.
byte checkDigit = Luhn.CalculateCheckDigit("5555 6666 7777 888"); // 4

// Same calculation, without exceptions for bad input.
if (Luhn.TryCalculateCheckDigit(userInput, out byte digit))
{
    // ...
}
```

On .NET 10 or later, you can also pass a `ReadOnlySpan<char>` to work on part of a larger buffer without creating substrings:

```csharp
ReadOnlySpan<char> number = line.AsSpan(10, 19);
bool isValid = Luhn.IsValid(number);
```

## Input rules

- Only the ASCII digits `0`-`9` and spaces are accepted. Spaces are ignored wherever they appear.
- Remove other separators, such as hyphens, before calling the library.
- A number made only of zeros (`"0"`, `"0000"`) is considered **invalid**, even though its sum is divisible by 10. `CalculateCheckDigit` returns 0 for such numbers, but the resulting number is still invalid.

| Input | `IsValid` / `CalculateCheckDigit` | `TryCalculateCheckDigit` |
| --- | --- | --- |
| `null` | `ArgumentNullException` | returns `false` |
| Empty or white space only | `ArgumentException` | returns `false` |
| Any other character | `FormatException` | returns `false` |

`IsValid` has no non-throwing variant. To validate untrusted input, handle `ArgumentException` and `FormatException`, or check the characters first.

## Supported frameworks

| Target | Covers |
| --- | --- |
| `net10.0` | .NET 10 and later, including the span overloads |
| `netstandard2.0` | .NET Framework 4.6.1+, .NET Core 2.0 to .NET 9, Mono, Xamarin, Unity |

The package has no dependencies.

## Performance

Version 3.0 is about 10 times faster than 2.0 and does not allocate memory.

| Method | Input | 2.0.0 | 3.0.0 | Allocated (2.0.0 → 3.0.0) |
| --- | --- | ---: | ---: | ---: |
| `IsValid` | 16 digits | 121 ns | 14 ns | 384 B → 0 B |
| `IsValid` | 16 digits with spaces | 158 ns | 15 ns | 440 B → 0 B |
| `IsValid` | 28 digits | 212 ns | 24 ns | 672 B → 0 B |
| `CalculateCheckDigit` | 16 digits | 139 ns | 15 ns | 464 B → 0 B |
| `CalculateCheckDigit` | 16 digits with spaces | 180 ns | 16 ns | 528 B → 0 B |
| `CalculateCheckDigit` | 28 digits | 245 ns | 28 ns | 776 B → 0 B |

<sub>BenchmarkDotNet 0.15.8, .NET 10.0.9, AMD Ryzen 5 5600, Windows 11. Times vary between machines.</sub>

Run the benchmarks yourself:

```shell
dotnet run -c Release --project src/LuhnNet.Benchmarks -- --filter "*"
```

## Migrating from 2.x to 3.0

If you only call `IsValid(string)` and `CalculateCheckDigit(string)` and do not depend on the exception types, upgrading needs no code changes.

| Change | 2.x | 3.0 | What to do |
| --- | --- | --- | --- |
| `IsValid(byte[])` | Obsolete | Removed | Convert to a string (see below) |
| `GetCheckDigit(byte[])` | Obsolete | Removed | Convert to a string and call `CalculateCheckDigit` |
| Empty or blank input | `ArgumentNullException` | `ArgumentException` | Catch `ArgumentException`, which covers `null` and blank input |
| Invalid character | `Exception` | `FormatException` | `catch (Exception)` still works; prefer `catch (FormatException)` |
| Invalid character position | Counted after removing spaces | Counted in the original input | Update code that parses the message |
| Numbers longer than 28 digits | Could return wrong results | Correct | Re-check any stored results for long numbers |

Replacing the `byte[]` methods, keeping the 2.x behaviour of skipping the value `255`:

```csharp
// 2.x
bool isValid = Luhn.IsValid(digits);
byte checkDigit = Luhn.GetCheckDigit(digits);
```

```csharp
// 3.0 (requires "using System.Linq;")
string number = string.Concat(digits.Where(d => d != 255));
bool isValid = Luhn.IsValid(number);
byte checkDigit = Luhn.CalculateCheckDigit(number);
```

A library compiled against 2.x that calls the removed methods will throw `MissingMethodException` at run time with 3.0. Upgrade it together with your application.

See the [changelog](https://github.com/marcosgiurni/LuhnNet/blob/master/CHANGELOG.md) for all changes.

## Contributing

See the [contributing guide](https://github.com/marcosgiurni/LuhnNet/blob/master/CONTRIBUTING.md) to build and test the project.

## License

[MIT](https://github.com/marcosgiurni/LuhnNet/blob/master/LICENSE)
