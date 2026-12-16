# Contributing

Building requires the .NET 10 SDK.

```shell
dotnet build src -c Release
dotnet test src -c Release
dotnet pack src/LuhnNet -c Release
```

On Windows, the tests also run on .NET Framework 4.8. `dotnet pack` compares the public API with version 2.0.0 and fails on unintended breaking changes.

## Releasing (maintainers)

Publishing is done by the [release workflow](.github/workflows/release.yml). A version published to nuget.org cannot be replaced or deleted, only unlisted.

For each release:

1. Update `Version` and `PackageReleaseNotes` in `src/LuhnNet/LuhnNet.csproj`, and the changelog.
2. Merge into `master` and wait for CI to pass.
3. Tag the merge commit and push the tag, for example `git tag v3.0.0` then `git push origin v3.0.0`.
4. Check the workflow run and the package page on nuget.org.
