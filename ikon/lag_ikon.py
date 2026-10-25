import sys
from PIL import Image, ImageDraw, ImageFilter, ImageChops
# Lager Exsitec-ikonet til Konverteringsfabrikken.
# Bruk: python lag_ikon.py docs/brukerveiledning/image67.png ikon
logo, ut = sys.argv[1], sys.argv[2]
S = 1024
def lag(markbredde, inset, r):
    # Diagonal gradient like the brukerveiledning cover: light violet -> brand purple -> deep indigo
    def lerp(a, b, t): return tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3))
    stops = [(0.0, (0x9B, 0x6B, 0xF7)), (0.45, (0x51, 0x12, 0xAD)), (1.0, (0x14, 0x0C, 0x3C))]
    g = Image.new('RGB', (S, S))
    px = g.load()
    for y in range(S):
        for x in range(S):
            t = (x * 0.35 + y * 0.65) / S
            for (t0, c0), (t1, c1) in zip(stops, stops[1:]):
                if t <= t1:
                    px[x, y] = lerp(c0, c1, (t - t0) / (t1 - t0)); break
            else:
                px[x, y] = stops[-1][1]
    # soft glow top-left
    glow = Image.new('L', (S, S), 0)
    ImageDraw.Draw(glow).ellipse((-300, -350, 650, 550), fill=90)
    glow = glow.filter(ImageFilter.GaussianBlur(160))
    g = Image.composite(Image.new('RGB', (S, S), (0xC9, 0xB5, 0xFF)), g, glow)
    # rounded-square mask
    m = Image.new('L', (S, S), 0)
    ImageDraw.Draw(m).rounded_rectangle((inset, inset, S - 1 - inset, S - 1 - inset), radius=r, fill=255)
    tile = Image.new('RGBA', (S, S), (0, 0, 0, 0)); tile.paste(g, (0, 0), m)
    # thin light rim
    rim = Image.new('L', (S, S), 0)
    ImageDraw.Draw(rim).rounded_rectangle((inset, inset, S - 1 - inset, S - 1 - inset), radius=r, outline=70, width=6)
    tile = Image.alpha_composite(tile, Image.merge('RGBA', [Image.new('L', (S, S), 255)] * 3 + [ImageChops.multiply(rim, m)]))
    # Exsitec mark (dot cluster) from the project's own logo file, recoloured white
    src = Image.open(logo).convert('RGBA')
    mark = src.crop((0, 6, 248, 240)).split()[3]
    w = markbredde; h = int(mark.height * w / mark.width)
    mark = mark.resize((w, h), Image.LANCZOS)
    ox, oy = (S - w) // 2 + 10, (S - h) // 2
    # subtle drop shadow
    sh = Image.new('L', (S, S), 0); sh.paste(mark, (ox + 8, oy + 18))
    sh = sh.filter(ImageFilter.GaussianBlur(22)).point(lambda v: v * 0.45)
    tile = Image.alpha_composite(tile, Image.merge('RGBA', [Image.new('L', (S, S), 10)] * 3 + [ImageChops.multiply(sh, m)]))
    wm = Image.new('L', (S, S), 0); wm.paste(mark, (ox, oy))
    tile = Image.alpha_composite(tile, Image.merge('RGBA', [Image.new('L', (S, S), 255)] * 3 + [wm]))

    return tile
stor = lag(600, 24, 230)
liten = lag(800, 0, 200)
stor.save(ut + '/ikon_1024.png')
sizes = [256, 128, 64, 48, 40, 32, 24, 20, 16]
bilder = [(stor if s > 32 else liten).resize((s, s), Image.LANCZOS) for s in sizes]
bilder[0].save(ut + '/konverteringsfabrikken.ico', sizes=[(s, s) for s in sizes], append_images=bilder[1:])
prev = Image.new('RGBA', (sum(sizes) + 20 * len(sizes) + 20, 300), (240, 240, 240, 255))
x = 20
for s, b in zip(sizes, bilder):
    prev.alpha_composite(b, (x, 150 - s // 2)); x += s + 20
prev.save(ut + '/forhandsvisning.png')
