#!/usr/bin/env bash
# Tests the .NET package templates on the example package (examples/dotnet-package): it packs clean with its
# symbols and passes its tests, a release without a breaking change passes package validation, and the breaking
# change and bare await in tests/dotnet-package/violations do not.
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
templates="$root/plugins/standards/skills/tooling-sync/templates/dotnet"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

export DOTNET_CLI_UI_LANGUAGE=en DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
# A fresh package cache, so the baseline restored is always the 1.0.0 packed below.
export NUGET_PACKAGES="$work/packages"
failures=0

pass() { echo "PASS: $1"; }
fail() { echo "FAIL: $1"; failures=$((failures + 1)); }

# pack <version> <log> [extra args]: a local pack, warnings never errors.
pack() {
  local version="$1" out="$2"
  shift 2
  env -u CI -u TF_BUILD dotnet pack src/Kit.Text -c Release -o feed -p:Version="$version" -tl:off "$@" >"$out" 2>&1
}

cp -R "$root/examples/dotnet-package/." "$work/"
rm -f "$work/README.md"
cp "$templates/.editorconfig" "$templates/Directory.Build.props" \
  "$templates/Directory.Packages.props" "$templates/BannedSymbols.txt" "$work/"
cp "$templates/package/Directory.Build.props" "$templates/package/.editorconfig" "$work/src/"
cd "$work"
mkdir feed
dotnet --version

echo "== Clean run"
if pack 1.0.0 v1.log && ! grep -qE ": (warning|error) [A-Z]+[0-9]+" v1.log; then
  pass "1.0.0 packs with no warnings"
else
  grep -E ": (warning|error) " v1.log | sort -u || tail -20 v1.log
  fail "1.0.0 packs with no warnings"
fi

if [[ -f feed/Kit.Text.1.0.0.snupkg ]]; then
  pass "the symbols ship as a .snupkg"
else
  ls feed
  fail "the symbols ship as a .snupkg"
fi

# Microsoft.Testing.Platform (global.json); tests sit outside src/, so CA2007 and validation skip them.
if env -u CI dotnet test --solution Kit.slnx --no-ansi >tests.log 2>&1; then
  pass "the package's tests pass"
else
  tail -30 tests.log
  fail "the package's tests pass"
fi

if pack 1.1.0 v2.log -p:PackageValidationBaselineVersion=1.0.0; then
  pass "1.1.0 without a breaking change passes package validation against 1.0.0"
else
  tail -20 v2.log
  fail "1.1.0 without a breaking change passes package validation against 1.0.0"
fi

echo "== Violation run"
cp "$root/tests/dotnet-package/violations/Greeter.cs" src/Kit.Text/
pack 1.2.0 v3.log -p:PackageValidationBaselineVersion=1.0.0 || true

if grep -qE "Greeter\.cs\(14,[0-9]+\): warning CA2007" v3.log; then
  pass "an await without ConfigureAwait raises CA2007 in a package"
else
  grep -E ": (warning|error) " v3.log | sort -u || true
  fail "an await without ConfigureAwait raises CA2007 in a package"
fi

if grep -q "error CP0002" v3.log; then
  pass "an optional parameter added to a shipped method fails package validation (CP0002)"
else
  tail -20 v3.log
  fail "an optional parameter added to a shipped method fails package validation (CP0002)"
fi

if ((failures > 0)); then
  echo "$failures expectation(s) failed"
  exit 1
fi
echo "All expectations passed"
