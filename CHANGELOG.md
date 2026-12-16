# Changelog

The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and the project follows [Semantic Versioning](https://semver.org/).

Each version section becomes the notes of its GitHub release, so use absolute links.

## [3.0.1] - 2026-12-16

No code changes.

### Changed
- Package title, description and tags, so the package is found when searching for credit card validation and check digits.
- README: added an API summary.

## [3.0.0] - 2026-12-16

See the [migration guide](https://github.com/marcosgiurni/LuhnNet/blob/master/README.md#migrating-from-2x-to-30).

### Added
- `TryCalculateCheckDigit`, which never throws.
- `ReadOnlySpan<char>` overloads on .NET 10.
- `net10.0` target, alongside `netstandard2.0`.
- XML documentation, nullable annotations, Source Link and a symbol package.

### Changed
- **Breaking:** an empty or blank number throws `ArgumentException` instead of `ArgumentNullException`.
- **Breaking:** an invalid character throws `FormatException` instead of `Exception`.
- The position in the invalid character message now refers to the original input, spaces included.
- Validation and check digit calculation no longer allocate memory and are much faster.

### Removed
- **Breaking:** the obsolete `IsValid(byte[])` and `GetCheckDigit(byte[])` methods.

### Fixed
- Wrong results for numbers longer than 28 digits, caused by a `byte` overflow in the sum.

## [2.0.0]

- Improved performance.
