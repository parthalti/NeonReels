#!/usr/bin/env bash
# Type-checks the Unity-facing C# against hand-written API stubs with Mono's mcs.
# NOT a Unity compile. See UnityStubs.cs. Requires mono-mcs + libnunit-framework2.6.3-cil.
set -euo pipefail
HERE="$(cd "$(dirname "$0")" && pwd)"; S="$HERE/../../Assets/NeonReels"; OUT="${1:-$(mktemp -d)}"; mkdir -p "$OUT"
N="$(find /usr/lib -name nunit.framework.dll -path '*2.6*' | head -1)"
mcs -nowarn:0067,0169,0649,0414 -target:library -out:"$OUT/stubs.dll" "$HERE/UnityStubs.cs" -r:"$N"
mcs -target:library -out:"$OUT/rt.dll" -r:"$OUT/stubs.dll" "$S"/Scripts/*.cs
mcs -target:library -out:"$OUT/ed.dll" -r:"$OUT/stubs.dll" -r:"$OUT/rt.dll" "$S"/Editor/*.cs
mcs -target:library -out:"$OUT/tests.dll" -r:"$OUT/stubs.dll" -r:"$OUT/rt.dll" -r:"$OUT/ed.dll" -r:"$N" "$S"/Tests/EditMode/Editor/*.cs "$S"/Tests/PlayMode/*.cs
echo "STUB TYPE-CHECK PASSED (runtime, editor, tests) - this is not a Unity compile"
