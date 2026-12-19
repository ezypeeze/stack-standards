# .NET published packages

**Recommended, not mandatory** (decision 22). A repo's own `AGENTS.md`, its conventions reference and its existing shape win. Existing code keeps its shape until the user asks for a migration; then follow "Migrate a package repo" below.

## What changes from an app repo

| | App repo | Package repo |
|---|---|---|
| Templates | `tooling-sync/templates/dotnet/` at the root | The same, plus `package/Directory.Build.props` and `package/.editorconfig` in `src/` |
| `ConfigureAwait(false)` | Never (CA2007 off) | On every `await` in `src/` (CA2007 on); never in tests |
| Public API | Changes with its only callers | A contract: package validation fails the pack on a break against the last stable release |
| Doc comments | The table in `SKILL.md` | The whole public surface; the XML file ships in the package |
| Layout | Domain, Application, Persistence, optional Messaging/gateways/modules, hosts | One concern per package. A package that a consumer's Domain or Application references depends on no persistence, broker-specific, web or host package: contracts in one package (`Product.Core`), implementations in others (`Product.Core.Database.X`) |

## What breaks a consumer

From Microsoft's library change rules and package validation (read 2026-12-18):

- Adding, removing or reordering parameters, an optional one included: "while this is not a source breaking change, it is a binary breaking change. You solve this problem by adding a new overload instead of adding a parameter to the existing method" (CP0002).
- Renaming a parameter, its case included; renaming or removing a public member, a getter or a setter; changing a member's type.
- Sealing a type that was unsealed, unless it has no public or protected constructor.
- Adding an abstract member to an unsealed public type with an accessible constructor; adding an interface member needs judgment.
- Changing a synchronous API to asynchronous, or the reverse.
- Not listed by Microsoft, breaks all the same: `class` to `record` (equality becomes by value: "For `class` types, two objects are equal if they refer to the same object in memory"), a new `required` member ("The compiler issues an error if the member isn't initialized at all"), `set` to `init` (the setter goes).

To remove an API: `[Obsolete("Use X instead.")]` with the replacement in a minor, the removal in the next major. An intended break in a major: `dotnet pack -p:GenerateCompatibilitySuppressionFile=true` writes `CompatibilitySuppressions.xml`; commit it with the change, then delete it and move `PackageValidationBaselineVersion` up after the release.

## Migrate a package repo (only when the user asks)

Each step is its own PR. Steps 1 to 4 change no public signature, so they ship as patches or minors.

1. **Tooling.** Sync the root templates and `package/` (skill `tooling-sync`), new rules as warnings. Drop `LangVersion=preview`. Set `PackageValidationBaselineVersion` to the last stable release. Build, pack, record the warning count.
2. **Internals.** `DateTime.UtcNow` to `TimeProvider` through a new constructor or overload, never a changed signature; `null!` to real nullability; `catch (Exception)` to the specific type where the code is not a host loop.
3. **`ConfigureAwait(false)`** on every `await` in `src/`, until CA2007 reports nothing.
4. **Warnings as errors** in CI, as in an app repo.
5. **Breaks, in one coordinated major.** List them (records, `required`, sealing, a replaced dependency such as Swashbuckle, a feature consumers still use such as auto-validation). Mark each `[Obsolete]` in a minor first; move every consumer off it; then remove it in the major with `CompatibilitySuppressions.xml`. A feature consumers rely on goes only after the last consumer stops using it.

Stop after any step if the user wants; every intermediate release is compatible.

## Considered, not adopted

- **AssemblyVersion with the major only.** A "Consider" in Microsoft's versioning guide. The template keeps the SDK default (from `Version`), so the release tool sets one number.
- **Public API analyzers** (`Microsoft.CodeAnalysis.PublicApiAnalyzers` 5.6.0, now built from dotnet/roslyn; checked 2026-12-18). RS0016 lists every public member in `PublicAPI.Shipped.txt`/`PublicAPI.Unshipped.txt` per project, so every API change shows in review. Package validation already fails a break with no file to keep; add the analyzers when the user wants every public change reviewed.
- **Strong naming.** "Strong naming is not required for libraries that target .NET Core/5+ only."
