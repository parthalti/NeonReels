#!/usr/bin/env python3
"""Re-measures the supplied artwork and checks Assets/NeonReels/Scripts/NeonReelsLayout.cs against it.
Usage: python3 -I tools/verify_art_layout.py   (needs Pillow, numpy, scipy)"""
import re, sys, pathlib
import numpy as np
from PIL import Image
from scipy import ndimage as ndi

root = pathlib.Path(__file__).resolve().parent.parent
art = root / "Assets/NeonReels/Art"
src = (root / "Assets/NeonReels/Scripts/NeonReelsLayout.cs").read_text()

def const(name):
    return float(re.search(r"const float %s\s*=\s*([0-9.]+)f" % name, src).group(1))

lefts = [float(x) for x in re.search(r"WindowLeftPx\s*=\s*\{([^}]*)\}", src).group(1).replace("f", "").split(",")]
fails = []
def check(label, got, want):
    ok = abs(got - want) < 1e-6
    print(("PASS " if ok else "FAIL ") + f"{label}: art={got} code={want}")
    if not ok: fails.append(label)

# 1. reel windows = fully transparent enclosed holes in slot-machine4.png
a = np.array(Image.open(art / "slot-machine4.png").convert("RGBA"))[:, :, 3]
check("art width", a.shape[1], const("ArtWidth")); check("art height", a.shape[0], const("ArtHeight"))
lab, n = ndi.label(a < 8)
holes = []
for i in range(1, n + 1):
    ys, xs = np.where(lab == i)
    touches_border = xs.min() == 0 or ys.min() == 0 or xs.max() == a.shape[1] - 1 or ys.max() == a.shape[0] - 1
    if len(ys) > 500 and not touches_border:   # enclosed holes only; the outer margins touch the border
        holes.append((xs.min(), ys.min(), xs.max() - xs.min() + 1, ys.max() - ys.min() + 1))
holes.sort()
check("window count", len(holes), 3)
for i, (x, y, w, h) in enumerate(holes):
    check(f"window {i+1} left", x, lefts[i]); check(f"window {i+1} top", y, const("WindowTopPx"))
    check(f"window {i+1} width", w, const("WindowWidth")); check(f"window {i+1} height", h, const("WindowHeight"))

# 2. lever arm = opaque bbox of slot-machine2.png
l = np.array(Image.open(art / "slot-machine2.png").convert("RGBA"))[:, :, 3]
ys, xs = np.where(l > 8)
check("lever left", xs.min(), const("LeverLeftPx")); check("lever top", ys.min(), const("LeverTopPx"))
check("lever width", xs.max() - xs.min() + 1, const("LeverWidth")); check("lever height", ys.max() - ys.min() + 1, const("LeverHeight"))

# 3. symbols are square 96px, background-free
for i in range(1, 5):
    im = Image.open(art / f"slot-symbol{i}.png"); check(f"symbol{i} size", im.size == (96, 96), True)

# 4. reel strip art (slot-machine5) occupies exactly the three windows
s5 = np.array(Image.open(art / "slot-machine5.png").convert("RGBA"))[:, :, 3]
ys, xs = np.where(s5 > 8)
check("machine5 left", xs.min(), lefts[0]); check("machine5 right", xs.max() + 1, lefts[2] + const("WindowWidth"))

print("\nALL LAYOUT CHECKS PASSED" if not fails else f"\n{len(fails)} CHECK(S) FAILED")
sys.exit(1 if fails else 0)
