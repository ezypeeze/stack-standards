#!/usr/bin/env bash
# Tests the Expo tooling templates on the example app (examples/expo).
# Clean run: every gate passes. Violation run: the deliberate bad files in tests/expo/violations are caught.
# Usage: .github/scripts/test-expo.sh [--update-lock | --fix]
#   --update-lock rewrites examples/expo/pnpm-lock.yaml; --fix formats and lint-fixes the example and copies it back.
set -euo pipefail

root=$(cd "$(dirname "$0")/../.." && pwd)
fixture="$root/examples/expo"
violations="$root/tests/expo/violations"
templates="$root/plugins/standards/skills/tooling-sync/templates/expo"
work=$(mktemp -d "${TMPDIR:-/tmp}/expo-test.XXXXXX")
trap 'rm -rf "$work"' EXIT
log="$work/.check.log"
misses=0

# Runs a command with a time limit, on Linux and macOS alike (no coreutils timeout on macOS).
limit() { perl -e 'alarm shift; exec @ARGV or die "exec: $!"' "$@"; }

pass() { echo "PASS $1"; }
miss() {
  echo "FAIL $1"
  [ -f "${2:-$log}" ] && tail -n 40 "${2:-$log}" | sed 's/^/    /'
  misses=$((misses + 1))
}

# Expects the command to succeed.
advise() {
  local name=$1
  shift
  if limit 900 "$@" >"$log" 2>&1; then pass "$name"; else tail -20 "$log"; echo "::warning::$name: Expo versions differ (Renovate updates them)"; fi
}

gate() {
  local name=$1
  shift
  if limit 900 "$@" >"$log" 2>&1; then pass "$name"; else miss "$name"; fi
}

# Expects the pattern in the captured output of the last violation command.
expect() {
  if grep -Eq "$2" "$3"; then pass "$1"; else miss "$1" "$3"; fi
}

echo "== Setting up the fixture in $work"
(cd "$fixture" && tar cf - --exclude node_modules --exclude .expo --exclude README.md .) | (cd "$work" && tar xf -)
(cd "$templates" && tar cf - --exclude package.fragment.json --exclude ci.yml .) | (cd "$work" && tar xf -)
node -e '
  const fs = require("fs");
  const [app, fragment] = process.argv.slice(1).map(f => JSON.parse(fs.readFileSync(f, "utf8")));
  delete fragment["//"];
  for (const [key, value] of Object.entries(fragment)) {
    app[key] = value && typeof value === "object" ? { ...app[key], ...value } : value;
  }
  fs.writeFileSync(process.argv[1], JSON.stringify(app, null, 2) + "\n");
' "$work/package.json" "$templates/package.fragment.json"
cd "$work"
git init -q . # husky (prepare), knip and prettier read the git setup

export CI=1
if [ "${1:-}" = "--update-lock" ]; then
  rm -f pnpm-lock.yaml # resolve afresh, so pnpm picks only versions past its release age
  pnpm install --no-frozen-lockfile
  cp pnpm-lock.yaml "$fixture/" # never copy back a minimumReleaseAgeExclude pnpm adds: wait for the age instead
  echo "Updated $fixture/pnpm-lock.yaml"
else
  gate "install --frozen-lockfile" pnpm install --frozen-lockfile
  [ "$misses" -eq 0 ] || { echo "Install failed: a stale lockfile or a pnpm policy (see above); --update-lock rebuilds it"; exit 1; }
fi

if [ "${1:-}" = "--fix" ]; then
  pnpm run format >/dev/null && { pnpm exec eslint --fix src >/dev/null || true; }
  # package.json here has the template's fragment merged in: the example keeps its own.
  (cd "$fixture" && git ls-files --cached --others --exclude-standard) | grep -vx 'package.json\|pnpm-lock.yaml' |
    while read -r f; do
      if [ -f "$work/$f" ]; then cp "$work/$f" "$fixture/$f"; fi
    done
  echo "Formatted $fixture"
  exit 0
fi

echo "== Clean run"
# Version alignment is Renovate's job: a new Expo patch is younger than pnpm's release age for a day, so these
# two only warn and never block a PR.
advise "expo install --check" pnpm exec expo install --check
advise "expo-doctor (needs the network)" pnpm run doctor
gate "format:check" pnpm run format:check
gate "lint" pnpm run lint
gate "typecheck" pnpm run typecheck
gate "test" pnpm run test --ci --testTimeout=60000 # slow first render on throttled runners
gate "deadcode" pnpm run deadcode

echo "== Violation run"
cp "$violations"/*.tsx src/components/
lint_out="$work/.lint.out"
tsc_out="$work/.tsc.out"
# One "file rule" line per finding (ESLint 9 dropped the unix formatter).
if limit 900 pnpm exec eslint --format json src >"$lint_out.json" 2>"$log"; then
  miss "lint fails on the violations"
else
  pass "lint fails on the violations"
fi
node -e '
  for (const f of JSON.parse(require("fs").readFileSync(process.argv[1], "utf8")))
    for (const m of f.messages) console.log(f.filePath, m.ruleId)
' "$lint_out.json" >"$lint_out"
expect "rules-of-hooks: hook in a condition" 'hook-in-condition\.tsx.*react-hooks/rules-of-hooks' "$lint_out"
expect "set-state-in-effect: setState in an effect" 'set-state-in-effect\.tsx.*react-hooks/set-state-in-effect' "$lint_out"
expect "no-array-index-key: index as key" 'index-key\.tsx.*react/no-array-index-key' "$lint_out"
expect "no-restricted-imports: react-native Image" 'hook-in-condition\.tsx.*no-restricted-imports' "$lint_out"
if limit 900 pnpm exec tsc --noEmit >"$tsc_out" 2>&1; then miss "tsc fails on the violations"; else pass "tsc fails on the violations"; fi
expect "tsc: mutated readonly prop" "mutated-prop\.tsx.*TS2339: Property 'push' does not exist" "$tsc_out"

echo "== $misses miss(es)"
[ "$misses" -eq 0 ]
