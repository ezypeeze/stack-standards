# .NET package example

A small NuGet package with the `dotnet` skill's rules for published packages on top of the app rules.

Run it with the templates using `.github/scripts/test-dotnet-package.sh`. It does the following:

1. Packs 1.0.0 with no warnings and checks its `.snupkg`.
2. Runs the tests.
3. Packs 1.1.0 against the 1.0.0 baseline.
4. Checks the breaking change and the bare `await` in `tests/dotnet-package/violations/`.

## Rules → files

| Rule (skill section) | Where |
|---|---|
| The package template under `src/`: package validation against a baseline, symbols as `.snupkg`, CA2007 (Published packages) | `src/Kit.Text/Kit.Text.csproj`, with the package template that the test script copies to `src/` |
| An overload instead of a new parameter, even an optional one (Published packages) | `src/Kit.Text/Greeter.cs` |
| Removal in two steps: `[Obsolete("Use X instead.")]` first (Published packages) | `src/Kit.Text/Greeter.cs` |
| `sealed` new public types (Published packages) | `src/Kit.Text/Greeter.cs` |
| `ConfigureAwait(false)` on every `await` in `src/`, never in tests (Published packages) | `src/Kit.Text/Greeter.cs`, `tests/Kit.Text.Tests/GreeterTests.cs` |
| The whole public surface documented, one sentence each (Doc comments) | `src/Kit.Text/Greeter.cs`, `src/Kit.Text/StringExtensions.cs` |
| One `<Type>Extensions` class per extended type, receiver named `source`; `partial` only for `[GeneratedRegex]` (Style) | `src/Kit.Text/StringExtensions.cs` |
| `TimeProvider` injected; `FakeTimeProvider` in tests; xUnit v3 on Microsoft.Testing.Platform (Contracts and time, Tests) | `src/Kit.Text/Greeter.cs`, `tests/Kit.Text.Tests/GreeterTests.cs`, `global.json` |

No dependencies, so no version ranges to show: when it has one, it states a minimum version only (`Version="1.2.3"`). `CompatibilitySuppressions.xml` appears only with an intended break in a major.
