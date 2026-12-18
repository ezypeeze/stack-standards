#!/usr/bin/env bash
# A PR that changes what a stack's standard says (its skill or its templates) also changes its example,
# so examples/ always shows the standard. A change with nothing to show, such as a typo, carries the
# example-unchanged label (EXAMPLE_UNCHANGED=true). Usage: check-examples.sh <base ref>.
set -euo pipefail

base="${1:?usage: check-examples.sh <base ref>}"
skills=plugins/standards/skills
changed=$(git diff --name-only "$base"...HEAD)
fails=0

# "<path prefixes>|<examples, any of which shows them>"; an example not written yet is skipped.
groups=(
  "$skills/vue-nuxt/|vue nuxt"
  "$skills/tooling-sync/templates/vue/|vue"
  "$skills/tooling-sync/templates/nuxt/|nuxt"
  "$skills/expo-react/ $skills/tooling-sync/templates/expo/|expo"
  "$skills/tooling-sync/templates/dotnet/package/|dotnet-package"
  "$skills/dotnet/ $skills/tooling-sync/templates/dotnet/|dotnet-app dotnet-package"
)

for group in "${groups[@]}"; do
  read -ra prefixes <<<"${group%%|*}"
  read -ra examples <<<"${group#*|}"
  touched=""
  for prefix in "${prefixes[@]}"; do
    touched+=$(grep "^$prefix" <<<"$changed" || true)
  done
  [[ -n "$touched" ]] || continue

  existing=0 shown=0
  for example in "${examples[@]}"; do
    [[ -d "examples/$example" ]] || continue
    existing=1
    if grep -q "^examples/$example/" <<<"$changed"; then shown=1; fi
  done
  if ((existing && !shown)); then
    echo "FAIL: ${prefixes[*]} changed but none of examples/{$(IFS=,; echo "${examples[*]}")} did"
    fails=1
  fi
done

if ((fails)) && [[ "${EXAMPLE_UNCHANGED:-}" == true ]]; then
  echo "The example-unchanged label is set: passing."
  exit 0
fi
if ((fails)); then
  echo "Update the example in this PR, or add the example-unchanged label when there is nothing to show."
  exit 1
fi
echo "check-examples.sh: every changed standard has its example"
