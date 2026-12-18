#!/usr/bin/env bash
# Fast checks for every commit and PR: secrets, JSON, skill shape and size.
set -euo pipefail
cd "$(dirname "$0")/.."
fail=0
err() { echo "FAIL: $*" >&2; fail=1; }

gitleaks dir . --no-banner --redact >/dev/null || err "gitleaks found a secret"

while IFS= read -r f; do
  jq -e . "$f" >/dev/null 2>&1 || err "$f is not valid JSON"
done < <(git ls-files '*.json' ':!:**/tsconfig*.json') # tsconfig files are JSONC: tsc checks them in the template tests

for d in plugins/standards/skills/*/; do
  s="$d/SKILL.md"; name=$(basename "$d")
  [ -f "$s" ] || { err "$d has no SKILL.md"; continue; }
  fm=$(awk 'NR == 1 && $0 != "---" { exit } NR > 1 && $0 == "---" { exit } NR > 1' "$s")
  grep -qx "name: $name" <<<"$fm" || err "$s: name must be $name"
  grep -q '^description: .\{40,\}' <<<"$fm" || err "$s: description missing or too short"
  lines=$(wc -l < "$s")
  [ "$lines" -le 170 ] || err "$s has $lines lines (limit 170)"
done

# Every example has a README whose rule table points only at files that exist.
for d in examples/*/; do
  readme="$d/README.md"
  [ -f "$readme" ] || { err "$d has no README.md"; continue; }
  while IFS= read -r path; do
    [ -e "$d/$path" ] || err "$readme points at $path, which does not exist"
  done < <(awk -F'|' '/^\|/ && NF > 2 { print $(NF - 1) }' "$readme" | grep -o '`[^`]*`' | tr -d '`')
done

v1=$(jq -r .version plugins/standards/.claude-plugin/plugin.json)
v2=$(jq -r .metadata.version .claude-plugin/marketplace.json)
[ "$v1" = "$v2" ] || err "plugin.json ($v1) and marketplace.json ($v2) versions differ"

[ "$fail" = 0 ] && echo "check.sh: all passed"
exit "$fail"
