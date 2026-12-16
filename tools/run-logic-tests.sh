#!/usr/bin/env bash
# Compiles the engine-free game logic with Mono's C# compiler and runs the pure-C# NUnit tests.
# NOTE: this is NOT the Unity Test Runner. It proves the rules/maths only; it does not exercise
# any UnityEngine code. Requirements: mono-mcs, nunit-console, libnunit-framework2.6.3-cil
#   sudo apt-get install -y mono-mcs nunit-console libnunit-framework2.6.3-cil
set -euo pipefail
ROOT="$(cd "$(dirname "$0")/.." && pwd)"
OUT="${1:-$ROOT/TestResults}"
mkdir -p "$OUT"
S="$ROOT/Assets/NeonReels/Scripts"
NUNIT_DLL="$(find /usr/lib -name nunit.framework.dll -path '*2.6*' 2>/dev/null | head -1)"
mcs -target:library -out:"$OUT/NeonReels.Logic.dll" \
  "$S/SlotSymbol.cs" "$S/ISymbolRandom.cs" "$S/SequenceSymbolRandom.cs" "$S/SpinResult.cs" \
  "$S/SlotGameModel.cs" "$S/ReelStrip.cs" "$S/NeonReelsLayout.cs"
cp "$NUNIT_DLL" "$OUT/"
mcs -target:library -out:"$OUT/NeonReels.LogicTests.dll" -r:"$OUT/NeonReels.Logic.dll" -r:"$NUNIT_DLL" \
  "$ROOT"/Assets/NeonReels/Tests/EditMode/Logic/*.cs
( cd "$OUT" && nunit-console NeonReels.LogicTests.dll -xml=logic-test-results.xml -labels -nologo ) | tee "$OUT/logic-test-console.txt"
