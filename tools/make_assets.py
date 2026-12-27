#!/usr/bin/env python3
"""Builds the binary files the programs need, from plain sources, so the
repository holds no binaries:

  res/vocab_mel128.bin   word list + 128 mel filters of every Whisper large-v3
                         model (what whisper.cpp's converter writes after the
                         header). Made from OpenAI's whisper assets and checked
                         against a known checksum.
  res/icon.png/.ico/.icns  the app icon, drawn here (needs Pillow).
  res/fonts/Vazirmatn-*.ttf  the Persian typeface (SIL Open Font License), so
                         Persian looks the same on every system.

Run:  python3 tools/make_assets.py            (everything)
      python3 tools/make_assets.py vocab      (only the word list)
"""

import base64
import hashlib
import io
import os
import struct
import sys
import time
import urllib.request
import zipfile

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
RES = os.path.join(ROOT, "res")
OPENAI = "https://raw.githubusercontent.com/openai/whisper/main/whisper/assets/"
VOCAB_SHA256 = "ac24a4a8e5028dbbbbf943a9341b57b2b736ba006540bc862b4861809bb39268"


def _urlopen_retry(url, tries=5):
    for attempt in range(1, tries + 1):
        try:
            with urllib.request.urlopen(url, timeout=60) as r:
                return r.read()
        except Exception as exc:
            if attempt == tries:
                raise
            wait = 2 * attempt
            print(f"retry {attempt}/{tries} for {url} after error: {exc} (sleeping {wait}s)", flush=True)
            time.sleep(wait)


def fetch(name):
    return _urlopen_retry(OPENAI + name)


def npy_float32(data):
    """The array in a .npy file (little-endian float32 only, as in mel_filters.npz)."""
    if data[:6] != b"\x93NUMPY":
        raise ValueError("not a .npy file")
    major = data[6]
    if major == 1:
        hlen = struct.unpack("<H", data[8:10])[0]
        start = 10
    else:
        hlen = struct.unpack("<I", data[8:12])[0]
        start = 12
    header = data[start:start + hlen].decode("latin-1")
    if "'descr': '<f4'" not in header or "'fortran_order': False" not in header:
        raise ValueError("unexpected .npy layout: " + header)
    shape = tuple(int(v) for v in header.split("'shape': (")[1].split(")")[0].split(",") if v.strip())
    return shape, data[start + hlen:]


def make_vocab():
    os.makedirs(RES, exist_ok=True)
    out_path = os.path.join(RES, "vocab_mel128.bin")
    if os.path.exists(out_path) and hashlib.sha256(open(out_path, "rb").read()).hexdigest() == VOCAB_SHA256:
        print("vocab_mel128.bin: up to date")
        return
    with zipfile.ZipFile(io.BytesIO(fetch("mel_filters.npz"))) as z:
        shape, mel = npy_float32(z.read("mel_128.npy"))
    if shape != (128, 201):
        raise ValueError("unexpected mel_128 shape %r" % (shape,))
    tokens = []
    for line in fetch("multilingual.tiktoken").splitlines():
        if not line.strip():
            tokens.append(b"")
            continue
        tokens.append(base64.b64decode(line.split()[0]))
    blob = bytearray(struct.pack("<ii", 128, 201))
    blob += mel[:128 * 201 * 4]
    blob += struct.pack("<i", len(tokens))
    for t in tokens:
        blob += struct.pack("<i", len(t)) + t
    digest = hashlib.sha256(blob).hexdigest()
    if digest != VOCAB_SHA256:
        raise SystemExit("vocab_mel128.bin checksum mismatch (%s): OpenAI's assets changed" % digest)
    with open(out_path, "wb") as f:
        f.write(blob)
    print("vocab_mel128.bin: %d bytes, checksum OK" % len(blob))


def _lerp_rgb(c0, c1, t):
    t = max(0.0, min(1.0, t))
    return (
        int(round(c0[0] + (c1[0] - c0[0]) * t)),
        int(round(c0[1] + (c1[1] - c0[1]) * t)),
        int(round(c0[2] + (c1[2] - c0[2]) * t)),
    )


def _multi_grad(stops, t):
    t = max(0.0, min(1.0, t))
    for i in range(len(stops) - 1):
        p0, c0 = stops[i]
        p1, c1 = stops[i + 1]
        if t <= p1:
            return _lerp_rgb(c0, c1, (t - p0) / max(1e-6, p1 - p0))
    return stops[-1][1]


def _cubic(p0, p1, p2, p3, steps=160):
    pts = []
    for i in range(steps + 1):
        t = i / float(steps)
        mt = 1.0 - t
        x = mt**3 * p0[0] + 3 * mt**2 * t * p1[0] + 3 * mt * t**2 * p2[0] + t**3 * p3[0]
        y = mt**3 * p0[1] + 3 * mt**2 * t * p1[1] + 3 * mt * t**2 * p2[1] + t**3 * p3[1]
        pts.append((x, y))
    return pts


def _stroke_gradient(canvas, pts, width, stops, alpha=255):
    from PIL import ImageDraw
    d = ImageDraw.Draw(canvas)
    r = width / 2.0
    n = max(1, len(pts) - 1)
    for i, (x, y) in enumerate(pts):
        col = _multi_grad(stops, i / float(n)) + (alpha,)
        d.ellipse([x - r, y - r, x + r, y + r], fill=col)


def draw_icon(size):
    """Draw the AnodE WhisperX app icon matching the AnodE studio language:
    deep midnight navy squircle, glowing cyan-to-violet 'A' monogram, warm gold
    orbital swoosh, and crisp audio/subtitle accent bars at the base."""
    from PIL import Image, ImageDraw, ImageFilter
    W = 1024  # 4x supersampled from 256 -> silky smooth anti-aliasing
    s = W / 64.0

    # 1. Deep navy diagonal gradient background (#1E293B -> #0C121E) with ambient glow
    bg = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    px = bg.load()
    c_tl, c_br = (30, 41, 59), (12, 18, 30)
    cx, cy = W * 0.50, W * 0.44
    max_r = W * 0.50
    for y in range(W):
        ny = y / float(W - 1)
        dy = (y - cy) / max_r
        dy2 = dy * dy
        for x in range(W):
            nx = x / float(W - 1)
            t = 0.5 * (nx + ny)
            r = c_tl[0] + (c_br[0] - c_tl[0]) * t
            g = c_tl[1] + (c_br[1] - c_tl[1]) * t
            b = c_tl[2] + (c_br[2] - c_tl[2]) * t
            dx = (x - cx) / max_r
            dist = (dx * dx + dy2) ** 0.5
            if dist < 1.0:
                gl = (1.0 - dist) ** 2
                r += 56 * 0.24 * gl
                g += 189 * 0.24 * gl
                b += 248 * 0.24 * gl
            px[x, y] = (min(255, int(r)), min(255, int(g)), min(255, int(b)), 255)

    mask = Image.new("L", (W, W), 0)
    ImageDraw.Draw(mask).rounded_rectangle([0, 0, W - 1, W - 1], radius=int(16 * s), fill=255)
    im = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    im.paste(bg, (0, 0), mask)

    # Crisp hairline slate border
    border = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    ImageDraw.Draw(border).rounded_rectangle(
        [int(1 * s), int(1 * s), W - int(1 * s) - 1, W - int(1 * s) - 1],
        radius=int(15 * s),
        outline=(148, 163, 184, 58),
        width=max(2, int(1.2 * s)),
    )
    im.alpha_composite(border)

    # 2. Luminous cyan-to-violet 'A' monogram (slightly lifted to leave room for subtitle bars)
    leg_stops = [
        (0.00, (34, 211, 238)),   # #22D3EE
        (0.38, (56, 189, 248)),   # #38BDF8
        (0.68, (129, 140, 248)),  # #818CF8
        (1.00, (168, 85, 247)),   # #A855F7
    ]
    pts_left = _cubic((15.5 * s, 45.5 * s), (21.5 * s, 30.5 * s), (27.5 * s, 16.5 * s), (30.0 * s, 11.4 * s), 120)
    pts_apex = _cubic((30.0 * s, 11.4 * s), (31.1 * s, 9.2 * s), (32.9 * s, 9.2 * s), (34.0 * s, 11.4 * s), 40)
    pts_right = _cubic((34.0 * s, 11.4 * s), (36.5 * s, 16.5 * s), (42.5 * s, 30.5 * s), (48.5 * s, 45.5 * s), 120)
    pts_a = pts_left + pts_apex[1:] + pts_right[1:]

    # Soft outer glow behind the 'A'
    glow_layer = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    _stroke_gradient(glow_layer, pts_a, 9.6 * s, leg_stops, alpha=95)
    glow_layer = glow_layer.filter(ImageFilter.GaussianBlur(radius=2.2 * s))
    im.alpha_composite(glow_layer)

    # Sharp 'A' stroke + luminous inner crest highlight
    a_layer = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    _stroke_gradient(a_layer, pts_a, 6.8 * s, leg_stops, alpha=255)
    hi_pts = _cubic((17.5 * s, 42.5 * s), (23.0 * s, 28.5 * s), (28.0 * s, 16.2 * s), (31.4 * s, 11.4 * s), 90)
    _stroke_gradient(a_layer, hi_pts, 1.8 * s, [(0.0, (165, 243, 252)), (1.0, (240, 249, 255))], alpha=220)
    im.alpha_composite(a_layer)

    # 3. Warm gold-amber orbital swoosh crossing the 'A'
    r2_stops = [
        (0.00, (56, 189, 248)),
        (0.32, (245, 158, 11)),
        (0.62, (254, 240, 138)),
        (1.00, (192, 132, 252)),
    ]
    r1_stops = [
        (0.00, (245, 158, 11)),
        (0.55, (253, 224, 71)),
        (1.00, (251, 146, 60)),
    ]
    swoosh_up = _cubic((16.0 * s, 45.5 * s), (25.5 * s, 41.0 * s), (35.5 * s, 32.5 * s), (53.5 * s, 21.5 * s), 140)
    swoosh_arc = _cubic((13.5 * s, 33.0 * s), (10.5 * s, 26.5 * s), (18.5 * s, 23.0 * s), (27.5 * s, 27.8 * s), 80) + \
                 _cubic((27.5 * s, 27.8 * s), (34.0 * s, 31.2 * s), (39.5 * s, 35.5 * s), (46.0 * s, 32.8 * s), 80)[1:]

    swoosh_glow = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    _stroke_gradient(swoosh_glow, swoosh_up, 6.2 * s, r2_stops, alpha=95)
    _stroke_gradient(swoosh_glow, swoosh_arc, 6.6 * s, r1_stops, alpha=95)
    swoosh_glow = swoosh_glow.filter(ImageFilter.GaussianBlur(radius=1.8 * s))
    im.alpha_composite(swoosh_glow)

    swoosh = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    _stroke_gradient(swoosh, swoosh_up, 4.1 * s, r2_stops, alpha=255)
    _stroke_gradient(swoosh, swoosh_arc, 4.5 * s, r1_stops, alpha=255)
    # Bright core spark at crossover
    sd = ImageDraw.Draw(swoosh)
    scx, scy, sr = 33.4 * s, 32.4 * s, 2.6 * s
    sd.ellipse([scx - sr, scy - sr, scx + sr, scy + sr], fill=(254, 249, 195, 255))
    im.alpha_composite(swoosh)

    # 4. Crisp WhisperX subtitle/caption bars along the base (distinctive subtitle cue!)
    bars = Image.new("RGBA", (W, W), (0, 0, 0, 0))
    bd = ImageDraw.Draw(bars)
    bd.rounded_rectangle([14.5 * s, 52.0 * s, 49.5 * s, 55.2 * s], radius=1.6 * s, fill=(226, 232, 240, 235))
    bd.rounded_rectangle([22.0 * s, 57.2 * s, 42.0 * s, 59.8 * s], radius=1.3 * s, fill=(125, 211, 252, 210))
    im.alpha_composite(bars)

    return im.resize((size, size), Image.LANCZOS)


def make_icons():
    try:
        from PIL import Image  # noqa: F401
    except ImportError:
        raise SystemExit("Pillow is needed for the icon: pip install pillow")
    os.makedirs(RES, exist_ok=True)
    big = draw_icon(1024)
    big.resize((512, 512)).save(os.path.join(RES, "icon.png"))
    draw_icon(256).save(os.path.join(RES, "icon.ico"),
                        sizes=[(16, 16), (20, 20), (24, 24), (32, 32), (40, 40), (48, 48), (64, 64), (128, 128), (256, 256)])
    big.save(os.path.join(RES, "icon.icns"))
    print("icons: icon.png, icon.ico, icon.icns")


VAZIRMATN = "https://raw.githubusercontent.com/rastikerdar/vazirmatn/v33.003/"


def make_fonts():
    out = os.path.join(RES, "fonts")
    os.makedirs(out, exist_ok=True)
    for weight in ("Regular", "Medium", "SemiBold", "Bold"):
        name = "Vazirmatn-%s.ttf" % weight
        path = os.path.join(out, name)
        if os.path.exists(path) and os.path.getsize(path) > 50000:
            continue
        data = _urlopen_retry(VAZIRMATN + "fonts/ttf/" + name)
        if data[:4] not in (b"\x00\x01\x00\x00", b"OTTO", b"true"):
            raise SystemExit(name + " is not a font file")
        with open(path, "wb") as f:
            f.write(data)
    open(os.path.join(out, "Vazirmatn-OFL.txt"), "wb").write(_urlopen_retry(VAZIRMATN + "OFL.txt"))
    print("fonts: Vazirmatn")


if __name__ == "__main__":
    what = sys.argv[1:] or ["vocab", "icons", "fonts"]
    if "vocab" in what:
        make_vocab()
    if "icons" in what:
        make_icons()
    if "fonts" in what:
        make_fonts()
