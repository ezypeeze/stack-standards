#!/usr/bin/env bash
# Codex installs this marketplace and sees every skill of the plugin, in a throwaway CODEX_HOME.
set -euo pipefail
root=$(cd "$(dirname "$0")/../.." && pwd)
CODEX_HOME=$(mktemp -d); export CODEX_HOME
trap 'rm -rf "$CODEX_HOME"' EXIT
codex plugin marketplace add "$root" >/dev/null
codex plugin add standards@stack-standards >/dev/null
seen=$(cd "$CODEX_HOME" && codex debug prompt-input hi 2>&1 | grep -o -E 'standards:[a-z0-9-]+' | sort -u)
fail=0
for d in "$root"/plugins/standards/skills/*/; do
  s="standards:$(basename "$d")"
  if grep -qx "$s" <<<"$seen"; then echo "PASS codex sees $s"; else echo "FAIL codex misses $s"; fail=1; fi
done
exit "$fail"
