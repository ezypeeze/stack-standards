#!/usr/bin/env bash
# Tests the Nuxt templates: builds examples/nuxt with them (nuxt.config.fragment.ts becomes
# the layer layers/standards), then
# (1) a clean run where every gate passes and (2) a violation run with tests/nuxt/violations where
# ESLint must report each expected rule. `--update-lock` refreshes examples/nuxt/pnpm-lock.yaml instead
# of a frozen install (run it after changing package.fragment.json); `--fix` formats and lint-fixes the
# example with the templates and copies the result back.
# Needs Node 24+, pnpm 12 (corepack reads packageManager) and git.
set -euo pipefail

stack=nuxt
root=$(cd "$(dirname "$0")/../.." && pwd)
tpl=$root/plugins/standards/skills/tooling-sync/templates/$stack
fix=$root/examples/$stack
bad=$root/tests/$stack/violations
work=$(mktemp -d "${TMPDIR:-/tmp}/test-$stack.XXXXXX")
log=$(mktemp "${TMPDIR:-/tmp}/test-$stack-log.XXXXXX")
trap 'rm -rf "$work" "$log" "$log.json" || true' EXIT
fails=0

# Rule ids (optionally `id|message part`) the violation run must report.
expected=(
  'no-restricted-imports|useFetch/useAsyncData only'
  'no-restricted-imports|Server code holds secrets'
  'no-restricted-syntax|never process.env'
  'nuxt/prefer-import-meta'
  'vue/define-props-destructuring'
  'vue/no-setup-props-reactivity-loss'
  'better-tailwindcss/no-restricted-classes|raw palette color'
  'vue/no-v-html'
  'vuejs-accessibility/alt-text'
)

# Assemble the app: the fixture, then every template file except fragments and CI.
(cd "$fix" && tar --exclude node_modules --exclude README.md -cf - .) | (cd "$work" && tar -xf -)
for f in "$tpl"/* "$tpl"/.[!.]*; do
  case $(basename "$f") in *.fragment.* | ci.yml) continue ;; esac
  cp "$f" "$work/"
done
mkdir -p "$work/layers/standards"
cp "$tpl/nuxt.config.fragment.ts" "$work/layers/standards/nuxt.config.ts"
node -e '
  const fs = require("fs")
  const [base, frag, out] = process.argv.slice(1)
  const p = JSON.parse(fs.readFileSync(base)), f = JSON.parse(fs.readFileSync(frag))
  p.scripts = { ...p.scripts, ...f.scripts }
  p.devDependencies = { ...p.devDependencies, ...f.devDependencies }
  for (const k of ["simple-git-hooks", "lint-staged"]) p[k] = f[k]
  fs.writeFileSync(out, JSON.stringify(p, null, 2) + "\n")
' "$fix/package.base.json" "$tpl/package.fragment.json" "$work/package.json"
cat "$tpl/pnpm-workspace.fragment.yaml" "$fix/pnpm-workspace.extra.yaml" > "$work/pnpm-workspace.yaml"
rm "$work/package.base.json" "$work/pnpm-workspace.extra.yaml"
cd "$work"
git init -q

if [[ ${1:-} == --update-lock ]]; then
  rm -f pnpm-lock.yaml # resolve afresh, so pnpm picks only versions past its release age
  pnpm install --no-frozen-lockfile
  cp pnpm-lock.yaml "$fix/pnpm-lock.yaml"
  echo "Updated examples/$stack/pnpm-lock.yaml"
  exit 0
fi

pnpm install --frozen-lockfile >"$log" 2>&1 || { tail -40 "$log"; echo "FAIL install"; exit 1; }
echo "PASS install (frozen lockfile)"

if [[ ${1:-} == --fix ]]; then
  pnpm run format >/dev/null && { pnpm exec eslint . --fix >/dev/null || true; }
  (cd "$fix" && git ls-files --cached --others --exclude-standard) | while read -r f; do
    if [[ -f "$work/$f" ]]; then cp "$work/$f" "$fix/$f"; fi
  done
  echo "Formatted examples/$stack"
  exit 0
fi

# (1) Clean run.
for step in format:check lint typecheck knip test build; do
  if pnpm run "$step" >"$log" 2>&1; then
    echo "PASS clean: $step"
  else
    tail -40 "$log"
    echo "FAIL clean: $step"
    fails=$((fails + 1))
  fi
done

# (2) Violation run: add the bad code, every expected rule must fire.
cp -R "$bad/." "$work/"
pnpm exec eslint . --format json --output-file "$log.json" >/dev/null 2>&1 || true
# shellcheck disable=SC2016 # JavaScript, not shell: nothing to expand
node -e '
  const results = require(process.argv[1])
  const found = results.flatMap((r) => r.messages).map((m) => `${m.ruleId}|${m.message}`)
  let missing = 0
  for (const want of process.argv.slice(2)) {
    const [id, part = ""] = want.split("|")
    const hit = found.some((f) => f.startsWith(`${id}|`) && f.includes(part))
    console.log(`${hit ? "PASS" : "FAIL"} violation: ${want}`)
    if (!hit) missing++
  }
  process.exit(missing ? 1 : 0)
' "$log.json" "${expected[@]}" || fails=$((fails + 1))

if ((fails)); then
  echo "FAIL $stack templates: $fails problem(s)"
  exit 1
fi
echo "PASS $stack templates"
