#!/usr/bin/env bash
# Tests the .NET templates: the example app (examples/dotnet-app) built with them must be clean and pass its
# tests, and the violations in tests/dotnet/violations must raise the expected diagnostics, as errors when CI=true.
set -euo pipefail

root="$(cd "$(dirname "${BASH_SOURCE[0]}")/../.." && pwd)"
templates="$root/plugins/standards/skills/tooling-sync/templates/dotnet"
work="$(mktemp -d)"
trap 'rm -rf "$work"' EXIT

export DOTNET_CLI_UI_LANGUAGE=en DOTNET_NOLOGO=1 DOTNET_CLI_TELEMETRY_OPTOUT=1
failures=0

pass() { echo "PASS: $1"; }
fail() { echo "FAIL: $1"; failures=$((failures + 1)); }

# Builds with a clean CI state: "local" never treats warnings as errors, "ci" sets CI=true
# and lets the template's Directory.Build.props detect it.
build() {
  local mode="$1" out="$2"
  shift 2
  if [[ "$mode" == "ci" ]]; then
    env -u TF_BUILD CI=true dotnet build "$@" --no-incremental -tl:off >"$out" 2>&1 || true
  else
    env -u CI -u TF_BUILD dotnet build "$@" --no-incremental -tl:off -p:ContinuousIntegrationBuild=false >"$out" 2>&1 || true
  fi
}

# expect <log> <file> <severity> <id> <label>
expect() {
  if grep -qE "$2\([0-9]+,[0-9]+\): $3 $4" "$1"; then pass "$5"; else fail "$5"; fi
}

cp -R "$root/examples/dotnet-app/." "$work/"
rm -f "$work/README.md"
cp "$templates/.editorconfig" "$templates/Directory.Build.props" \
  "$templates/Directory.Packages.props" "$templates/BannedSymbols.txt" "$work/"
# The example runs xUnit v3, whose ArchUnitNET package has its own namespace (the template's header names both).
sed -e 's/Product/Shop/g' -e 's/using ArchUnitNET\.xUnit;/using ArchUnitNET.xUnitV3;/' "$templates/ArchitectureTests.cs" \
  >"$work/tests/Shop.ArchitectureTests/ArchitectureTests.cs"
cd "$work"
dotnet --version

echo "== Clean run"
build local clean.log Shop.slnx
if grep -q "Build succeeded" clean.log && ! grep -qE ": (warning|error) [A-Z]+[0-9]+" clean.log; then
  pass "clean build has no warnings"
else
  grep -E ": (warning|error) " clean.log | sort -u || true
  fail "clean build has no warnings"
fi

if env -u CI dotnet format Shop.slnx --verify-no-changes >format.log 2>&1; then
  pass "clean code passes dotnet format --verify-no-changes"
else
  cat format.log
  fail "clean code passes dotnet format --verify-no-changes"
fi

# Microsoft.Testing.Platform (global.json): unit, integration and architecture tests. No ANSI colours, so grep reads the log on CI too.
if env -u CI dotnet test --solution Shop.slnx --no-build --no-ansi >tests.log 2>&1; then
  pass "every test passes on the clean solution"
else
  tail -30 tests.log
  fail "every test passes on the clean solution"
fi

echo "== Violation run"
cp "$root/tests/dotnet/violations/"*.cs src/Shop.Application/Orders/
dotnet add src/Shop.Application reference src/Shop.AI >/dev/null
cp "$root/tests/dotnet/violations/gateway/"*.cs src/Shop.Gateways.Alpha/
dotnet add src/Shop.Gateways.Alpha reference src/Shop.Persistence >/dev/null
cp "$root/tests/dotnet/violations/messaging/"*.cs src/Shop.Messaging/Consumers/
dotnet add src/Shop.Messaging reference src/Shop.Persistence >/dev/null
bad="BadOrderNote\.cs"
order="BadOrderSummary\.cs"

build local bad.log src/Shop.Application
expect bad.log "$bad" warning RS0030 "DateTime.UtcNow raises RS0030 as a warning"
expect bad.log "$bad" warning MA0191 "null! raises MA0191 as a warning"
expect bad.log "$bad" warning RCS0012 "missing blank line between members raises RCS0012 as a warning"
expect bad.log "$order" warning SA1204 "a static method after an instance one raises SA1204 as a warning"

env -u CI dotnet test --project tests/Shop.ArchitectureTests --no-ansi -p:ContinuousIntegrationBuild=false >arch-bad.log 2>&1 || true
for rule in Application_AnyType_DependsOnlyOnDomain Gateways_AnyType_DependOnlyOnApplicationAndDomain \
  Messaging_AnyType_DependsOnlyOnApplicationAndDomain MessagingContracts_AnyType_NameSaysCommandOrEvent \
  TransportTypes_InCore_DoNotExist; do
  if grep -qiE "failed .*$rule" arch-bad.log; then
    pass "architecture test $rule fails on the violation"
  else
    tail -20 arch-bad.log
    fail "architecture test $rule fails on the violation"
  fi
done

echo "== Violation run with CI=true"
build ci ci.log src/Shop.Application
expect ci.log "$bad" error RS0030 "RS0030 is an error with CI=true"
expect ci.log "$bad" error MA0191 "MA0191 is an error with CI=true"
expect ci.log "$bad" error RCS0012 "RCS0012 is an error with CI=true"
expect ci.log "$order" error SA1204 "SA1204 is an error with CI=true"
if grep -q "Build FAILED" ci.log; then pass "the CI build fails"; else fail "the CI build fails"; fi

if ((failures > 0)); then
  echo "$failures expectation(s) failed"
  exit 1
fi
echo "All expectations passed"
