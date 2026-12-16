#!/usr/bin/env python3
"""Composites the supplied art with the SAME coordinates/draw order as NeonReelsSceneBuilder.
This is a PIL simulation of the intended layout - it is NOT a Unity screenshot."""
import re, sys, pathlib
from PIL import Image, ImageDraw, ImageFont
root = pathlib.Path(__file__).resolve().parent.parent
art = root / "Assets/NeonReels/Art"
src = (root / "Assets/NeonReels/Scripts/NeonReelsLayout.cs").read_text()
c = lambda n: float(re.search(r"const float %s\s*=\s*(-?[0-9.]+)f" % n, src).group(1))
lefts = [float(x) for x in re.search(r"WindowLeftPx\s*=\s*\{([^}]*)\}", src).group(1).replace("f", "").split(",")]
W, H = int(c("ReferenceWidth")), int(c("ReferenceHeight"))
AW, AH, WW, WH = c("ArtWidth"), c("ArtHeight"), c("WindowWidth"), c("WindowHeight")
cabY = c("CabinetY")
load = lambda n: Image.open(art / n).convert("RGBA")
def font(sz, bold=True):
    for p in ["/usr/share/fonts/truetype/dejavu/DejaVuSans-Bold.ttf", "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf"]:
        try: return ImageFont.truetype(p, sz)
        except OSError: pass
    return ImageFont.load_default()
def to_px(cx, cy, w, h):  # canvas coords (origin centre, +y up) -> top-left pixel box
    return int(round(W / 2 + cx - w / 2)), int(round(H / 2 - cy - h / 2))
def paste(img, spr, cx, cy, size=None):
    if size: spr = spr.resize((int(round(size[0])), int(round(size[1]))), Image.LANCZOS)
    img.alpha_composite(spr, to_px(cx, cy, *spr.size))
def text(img, s, cx, cy, sz, fill):
    d = ImageDraw.Draw(img); f = font(sz); w = d.textlength(s, font=f)
    d.text((W / 2 + cx - w / 2 + 2, H / 2 - cy - sz / 2 + 2), s, font=f, fill=(0, 0, 0, 160))
    d.text((W / 2 + cx - w / 2, H / 2 - cy - sz / 2), s, font=f, fill=fill)

def render(symbols, score, status, lever_down=False, win=False, path="out.png"):
    img = Image.new("RGBA", (W, H), (8, 5, 25, 255))
    img.alpha_composite(load("bg_gradient.png").resize((W, H)), (0, 0))
    text(img, "NEON REELS", 0, c("TitleY"), 64, (158, 217, 255, 255))
    paste(img, load("slot-machine1.png"), 0, cabY)
    paste(img, load("slot-machine3.png" if lever_down else "slot-machine2.png"), 0, cabY)
    syms = [load(f"slot-symbol{i}.png") for i in range(1, 5)]
    ry = cabY + AH / 2 - (c("WindowTopPx") + WH / 2)
    fillers = [[1, 3], [2, 0], [3, 1]]
    for i in range(3):
        rx = lefts[i] + WW / 2 - AW / 2
        layer = Image.new("RGBA", (int(WW), int(WH)), (0, 0, 0, 0))   # RectMask2D window
        for slot, sym in ((-1, fillers[i][0]), (0, symbols[i]), (1, fillers[i][1])):
            s = syms[sym].copy(); a = 255 if slot == 0 else int(255 * 0.55)
            s.putalpha(s.getchannel("A").point(lambda v: v * a // 255))
            layer.alpha_composite(s, (int((WW - 96) / 2), int(WH / 2 - slot * c("CellHeight") - 48)))
        img.alpha_composite(layer, to_px(rx, ry, WW, WH))
    pw = lefts[2] + WW - lefts[0]; px = (lefts[0] + lefts[2] + WW) / 2 - AW / 2
    col = (255, 242, 102, 255) if win else (255, 115, 51, 140)
    ov = Image.new("RGBA", (int(pw), int(c("PaylineThickness"))), col); img.alpha_composite(ov, to_px(px, ry, *ov.size))
    paste(img, load("slot-machine4.png"), 0, cabY)
    pop = load("popup.png"); paste(img, pop, 0, c("ScorePanelY"), (430 * 1730 / 1565, 110 * 873 / 737))
    text(img, f"POINTS  {score}", 0, c("ScorePanelY"), 46, (255, 255, 255, 255))
    text(img, status, 0, c("StatusY"), 30, (184, 230, 255, 255))
    box = load("slot_machine_Middle_box.png")
    for label, sx, tint in (("SPIN (10 PTS)", -c("ButtonOffsetX"), (255, 255, 255)), ("NEW GAME", c("ButtonOffsetX"), (199, 230, 255))):
        b = box.resize((int(300 * 658 / 566), int(84 * 277 / 206)), Image.LANCZOS)
        r, g, bl, a = b.split()
        b = Image.merge("RGBA", (r.point(lambda v: v * tint[0] // 255), g.point(lambda v: v * tint[1] // 255), bl.point(lambda v: v * tint[2] // 255), a))
        paste(img, b, sx, c("ButtonsY")); text(img, label, sx, c("ButtonsY"), 30, (255, 255, 255, 255))
    d = ImageDraw.Draw(img)
    d.text((10, 8), "LAYOUT PREVIEW (PIL composite of the real art + builder coordinates) - NOT a Unity screenshot", font=font(14), fill=(255, 90, 90, 255))
    img.convert("RGB").save(path)

out = root / "docs/images"
render([0, 1, 2], 100, "PRESS SPIN OR PULL THE LEVER", path=str(out / "layout-preview-idle.png"))
render([0, 0, 0], 190, "JACKPOT! THREE SEVENS  +100 POINTS", win=True, path=str(out / "layout-preview-win.png"))
render([0, 2, 3], 0, "NO MATCH - OUT OF POINTS. PRESS NEW GAME", path=str(out / "layout-preview-out-of-points.png"))
print("rendered")
