"""The guide for painting Baum anew on Sector 7's map, from the author's arrangement (baum_aranjare.py's page, saved as
baum.aranjare.txt): the part of the sector's map round Baum, twice as big, with the old village blurred away inside
the new walls, the forest from above the village filling the north-west corner where there is no wall (the author:
there it is all forest), then the palisade along the author's lines (a fallen stretch where he marked it), the watch
towers, and the buildings of Baum's close-up maps where he put them, the nearer in front. The walls that end at the
gate go on from the ends of its palisade wings. Single trees and dense bushes go where he put them, as rough signs.

    python Tools/img/baum_colaj.py Surse/Sector7/baum_nou/baum.aranjare.txt Surse/Sector7/baum_nou/colaj.png

With --peste, the guide is Baum already painted (the variant the author chose), with only the trees and bushes, the
gate's joins and the blurred places of --sterge on it:

    python Tools/img/baum_colaj.py <aranjarea cu copaci> Surse/Sector7/baum_nou/colaj2.png \
        --peste Surse/Sector7/baum_nou/zi_a.png --sterge 1440,800,1520,830
"""
import argparse
import json
import math
import random
import sys

from PIL import Image, ImageChops, ImageDraw, ImageFilter

sys.path.insert(0, 'Tools/img')
from baum_aranjare import COPACI, imagine   # noqa: E402

ZONA = (980, 545, 1830, 1023)   # the part of the map, in its 1920×1080 pixels (the one Baum was painted in before)
K = 4                           # collage pixels per map pixel (the map is 3840 wide: twice as big again)
# the forest that comes down from Kaia's camp into the village's north-west corner, where there is no wall
PADURE = [(1140, 694), (1181, 704), (1230, 684), (1300, 660), (1372, 646), (1392, 612), (1330, 592), (1250, 600),
          (1205, 625), (1150, 640)]
PADURE_SURSA = (1095, 645, 1185, 695)   # a patch of that forest, with no camp, house or wall in it
VECHI = [(1385, 575, 1490, 655)]        # the old church on the north edge, now outside the wall


def la(p):
    return ((p[0] - ZONA[0]) * K, (p[1] - ZONA[1]) * K)


def masca(poligoane, latire, moale, w, h):
    m = Image.new('L', (w, h), 0)
    d = ImageDraw.Draw(m)
    for pol in poligoane:
        q = [la(p) for p in pol]
        d.polygon(q, fill=255)
        if latire:   # wider all round: a thick line along the edge
            d.line(q + [q[0]], fill=255, width=int(latire * K * 2), joint='curve')
            for x, y in q:
                d.ellipse([x - latire * K, y - latire * K, x + latire * K, y + latire * K], fill=255)
    return m.filter(ImageFilter.GaussianBlur(moale * K))


def inlantuie(linii):
    """The walls one after another round the village: each next one is the one whose end is nearest."""
    linii = [list(l) for l in linii]
    linii.sort(key=lambda l: -len(l))
    drum = linii.pop(0)
    while linii:
        cap = drum[-1]
        best = min([(math.dist(cap, l[0]), i, False) for i, l in enumerate(linii)] +
                   [(math.dist(cap, l[-1]), i, True) for i, l in enumerate(linii)])
        l = linii.pop(best[1])
        drum += l[::-1] if best[2] else l
    return drum


def padure(w, h, harta2):
    """The forest patch, repeated over the whole picture with small shifts, so no repeat shows where it is cut."""
    x0, y0, x1, y1 = PADURE_SURSA
    bucata = harta2.crop((x0 * 2, y0 * 2, x1 * 2, y1 * 2)).resize(((x1 - x0) * K, (y1 - y0) * K), Image.LANCZOS)
    bw, bh = bucata.size
    tot = Image.new('RGB', (w, h))
    rnd = random.Random(7)
    for y in range(-bh // 2, h, bh * 2 // 3):
        for x in range(-bw // 2, w, bw * 2 // 3):
            b = bucata.transpose(Image.FLIP_LEFT_RIGHT) if rnd.random() < 0.5 else bucata
            m = Image.new('L', b.size, 0)
            ImageDraw.Draw(m).ellipse([bw * 0.05, bh * 0.05, bw * 0.95, bh * 0.95], fill=255)
            tot.paste(b, (x + rnd.randint(-20, 20), y + rnd.randint(-20, 20)), m.filter(ImageFilter.GaussianBlur(bw * 0.08)))
    return tot


def tarus(d, x, y, rnd, cazut=False):
    """One pointed stake of the palisade, its foot at (x, y) in map pixels."""
    lat, inalt = 2.6 * K, (9.5 + rnd.uniform(-1.2, 1.2)) * K
    X, Y = la((x, y))
    ton = rnd.randint(-14, 14)
    if cazut:
        ton -= 10
        unghi = rnd.uniform(0.9, 1.45) * rnd.choice([-1, 1])     # lying or leaning
        if rnd.random() < 0.3:
            return                                                # a gap
    else:
        unghi = rnd.uniform(-0.05, 0.05)
    c, s = math.cos(unghi), math.sin(unghi)

    def r(px, py):
        return (X + px * c - py * s, Y + px * s + py * c)
    corp = [r(-lat / 2, 0), r(lat / 2, 0), r(lat / 2, -inalt), r(0, -inalt - lat * 1.1), r(-lat / 2, -inalt)]
    d.polygon(corp, fill=(92 + ton, 62 + ton, 36 + ton), outline=(38, 24, 12))
    d.line([r(lat / 6, -1), r(lat / 6, -inalt)], fill=(128 + ton, 92 + ton, 56 + ton), width=max(1, int(K * 0.6)))


def turn(d, x, y):
    """A wooden watch tower on the palisade, its foot at (x, y)."""
    X, Y = la((x, y))
    w, h = 10 * K, 30 * K
    d.rectangle([X - w / 2, Y - h, X + w / 2, Y], fill=(84, 56, 32), outline=(36, 22, 10), width=K)
    for i in range(1, 4):
        d.line([X - w / 2, Y - h * i / 4, X + w / 2, Y - h * i / 4], fill=(48, 30, 14), width=K)
    d.rectangle([X - w * 0.7, Y - h - 6 * K, X + w * 0.7, Y - h], fill=(100, 68, 38), outline=(36, 22, 10), width=K)
    d.polygon([(X - w * 0.85, Y - h - 6 * K), (X, Y - h - 16 * K), (X + w * 0.85, Y - h - 6 * K)],
              fill=(110, 74, 40), outline=(36, 22, 10))


def lipeste_de_poarta(ziduri, piese):
    """The walls that end at the gate go on from the ends of its two palisade wings (the author: the gate must join
    the wooden walls well); the points that fall inside the gate's picture are dropped."""
    poarta = next((p for p in piese if p['tip'] == 'poarta'), None)
    if not poarta:
        return ziduri
    x, y, w = poarta['x'], poarta['y'], poarta['latime']
    stanga, dreapta = (x - w * 0.48, y - w * 0.25), (x + w * 0.5, y - w * 0.083)
    if poarta['intoarsa']:
        stanga, dreapta = (x - w * 0.5, y - w * 0.083), (x + w * 0.48, y - w * 0.25)
    inauntru = lambda q: x - w / 2 <= q[0] <= x + w / 2 and y - w * 0.6 <= q[1] <= y   # noqa: E731
    noi = []
    for z in ziduri:
        if any(math.dist(z['puncte'][c], a) < 10 for c in (0, -1) for a in (stanga, dreapta)):
            noi.append(z)          # drawn from the gate's wing already (the author did it so): left as it is
            continue
        p = [q for q in z['puncte'] if not inauntru(q)]
        if z['fel'] == 'zid' and len(p) != len(z['puncte']) and p:
            for capat in (0, -1):
                if inauntru(z['puncte'][capat]):
                    aripa = min((stanga, dreapta), key=lambda a: math.dist(a, p[capat]))
                    p = [list(aripa)] + p if capat == 0 else p + [list(aripa)]
        noi.append({'fel': z['fel'], 'puncte': p})
    return noi


def departe(q, ziduri):
    """How far a point is from the nearest wall line."""
    best = 1e9
    for z in ziduri:
        p = z['puncte']
        for (ax, ay), (bx, by) in zip(p, p[1:]):
            dx, dy = bx - ax, by - ay
            l = dx * dx + dy * dy
            t = max(0, min(1, ((q[0] - ax) * dx + (q[1] - ay) * dy) / l)) if l else 0
            best = min(best, math.hypot(q[0] - ax - t * dx, q[1] - ay - t * dy))
    return best


def puncte_pe(ziduri, pas=2.3):
    """Points along the walls, one every `pas` map pixels: (x, y, fallen?)."""
    for z in ziduri:
        p = z['puncte']
        for (ax, ay), (bx, by) in zip(p, p[1:]):
            n = max(1, int(math.hypot(bx - ax, by - ay) / pas))
            for i in range(n + 1):
                t = i / n
                yield ax + (bx - ax) * t, ay + (by - ay) * t, z['fel'] == 'cazut'


def imagine_pusa(a):
    """A piece's picture as big as it stands in the guide, and where its top left corner is."""
    im = imagine(a['tip'])
    if a['intoarsa']:
        im = im.transpose(Image.FLIP_LEFT_RIGHT)
    pw = max(4, int(a['latime'] * K))
    ph = int(pw * im.height / im.width)
    im = im.resize((pw, ph), Image.LANCZOS)
    X, Y = la((a['x'], a['y']))
    return im, int(X - pw / 2), int(Y - ph)


def ascuns(cutie, y, cladiri):
    """Over a box of the guide, what the buildings standing in front of a foot at y (lower on the map) cover."""
    x0, y0, x1, y1 = cutie
    m = Image.new('L', (x1 - x0, y1 - y0), 0)
    for im, l, t, fy in cladiri:
        if fy > y and l < x1 and t < y1 and l + im.width > x0 and t + im.height > y0:
            m.paste(255, (l - x0, t - y0), im.getchannel('A'))
    return m


def pune(out, a, K_umbra=110, cladiri=None):
    """One piece (a building, a tree, a bush) on the picture, its foot at its place, with a soft shadow under it.
    With `cladiri` (the buildings already painted on the picture), what stands in front of it covers it."""
    im, l, t = imagine_pusa(a)
    pw, ph = im.size
    X, Y = l + pw / 2, t + ph
    copac = a['tip'] in {c[0] for c in COPACI}
    # the shadow: a little picture round the foot, laid over that part only
    sw, sh = int(pw * 1.4) + 8, int(ph * 0.5) + 8
    umbra = Image.new('L', (sw, sh), 0)
    rx, ry = (pw * 0.3, ph * 0.06) if copac else (pw * 0.48, ph * 0.13)
    ImageDraw.Draw(umbra).ellipse([sw / 2 - rx, sh / 2 - ry, sw / 2 + rx, sh / 2 + ry], fill=K_umbra)
    umbra = umbra.filter(ImageFilter.GaussianBlur(max(1, pw * 0.05)))
    cut = (int(X - sw / 2 + (pw * 0.15 if copac else 0)), int(Y - sh / 2 - (0 if copac else ph * 0.09)))
    alfa = im.getchannel('A')
    if cladiri:
        umbra = ImageChops.multiply(umbra, ImageChops.invert(ascuns((cut[0], cut[1], cut[0] + sw, cut[1] + sh), a['y'], cladiri)))
        alfa = ImageChops.multiply(alfa, ImageChops.invert(ascuns((l, t, l + pw, t + ph), a['y'], cladiri)))
    out.paste(Image.new('RGB', (sw, sh), (40, 34, 20)), cut, umbra)
    out.paste(im, (l, t), alfa)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('aranjare')
    ap.add_argument('out')
    ap.add_argument('--peste', help='Baum painted already: only the trees and bushes go on it, and the gate\'s joins')
    ap.add_argument('--sterge', nargs='*', default=[], help='x0,y0,x1,y1 (map pixels) to blur away on --peste')
    ap.add_argument('--vechi', help='the arrangement --peste was painted from: walls moved since are blurred away '
                                    'where they were and drawn where they are now')
    args = ap.parse_args()
    aranjare = json.load(open(args.aranjare, encoding='utf-8'))
    harta2 = Image.open('Surse/Sector7/sector_zi.png').convert('RGB')        # 3840×2160
    x0, y0, x1, y1 = ZONA
    w, h = (x1 - x0) * K, (y1 - y0) * K
    copaci = {c[0] for c in COPACI}
    ziduri = lipeste_de_poarta(aranjare['ziduri'], aranjare['piese'])
    rnd = random.Random(3)

    if args.peste:
        out = Image.open(args.peste).convert('RGB').resize((w, h), Image.LANCZOS)
        for r in args.sterge:
            a, b, c, e = map(float, r.split(','))
            m = masca([[(a, b), (c, b), (c, e), (a, e)]], 0, 3, w, h)
            out = Image.composite(out.filter(ImageFilter.GaussianBlur(10 * K)), out, m)
        # the walls that moved since: blurred where they were (but not over the gate), drawn where they are
        if args.vechi:
            vechi = json.load(open(args.vechi, encoding='utf-8'))['ziduri']
            poarta = next((p for p in aranjare['piese'] if p['tip'] == 'poarta'), None)
            if poarta:   # the gate itself is never blurred: only where its picture is drawn
                gim, gl, gt = imagine_pusa(poarta)
                galfa = gim.getchannel('A')

            def pe_poarta(x, y):
                if not poarta:
                    return False
                X, Y = la((x, y))
                X, Y = int(X - gl), int(Y - gt)
                return 0 <= X < galfa.width and 0 <= Y < galfa.height and galfa.getpixel((X, Y)) > 100
            m = Image.new('L', (w, h), 0)
            dm = ImageDraw.Draw(m)
            for x, y, _ in puncte_pe(vechi):
                if departe((x, y), ziduri) > 6 and not pe_poarta(x, y):
                    X, Y = la((x, y))
                    dm.rounded_rectangle([X - 5 * K, Y - 14 * K, X + 5 * K, Y + 4 * K], radius=4 * K, fill=255)
            m = m.filter(ImageFilter.GaussianBlur(3 * K))
            out = Image.composite(out.filter(ImageFilter.GaussianBlur(8 * K)), out, m)
            d = ImageDraw.Draw(out)
            noi = sorted((q for q in puncte_pe(ziduri) if departe(q[:2], vechi) > 4), key=lambda q: q[1])
            for x, y, cazut in noi:
                tarus(d, x, y, rnd, cazut)
            print(len(noi), 'stakes drawn where the walls moved')
        cladiri = [(*imagine_pusa(p), p['y']) for p in aranjare['piese'] if p['tip'] not in copaci]
        for a in sorted((p for p in aranjare['piese'] if p['tip'] in copaci), key=lambda p: p['y']):
            pune(out, a, 90, cladiri)
        out.save(args.out)
        print(args.out, out.size, sum(p['tip'] in copaci for p in aranjare['piese']), 'trees and bushes')
        return

    baza = harta2.crop((x0 * 2, y0 * 2, x1 * 2, y1 * 2)).resize((w, h), Image.LANCZOS)
    # the walls chained round the village, a little wider, are the old village to blur away
    pol = [tuple(p) for p in inlantuie(z['puncte'] for z in ziduri)]
    m = masca([pol] + [[(a, b), (cc, b), (cc, dd), (a, dd)] for a, b, cc, dd in VECHI], 14, 6, w, h)
    tulbure = baza.filter(ImageFilter.GaussianBlur(14 * K))
    out = Image.composite(tulbure, baza, m)

    # the forest in the north-west corner
    mp = masca([PADURE], 0, 3, w, h)
    out = Image.composite(padure(w, h, harta2), out, mp)

    # what stands: stakes, towers, buildings, trees and bushes, the nearer (lower) in front
    lucruri = []
    for z in ziduri:
        p = z['puncte']
        for (ax, ay), (bx, by) in zip(p, p[1:]):
            n = max(1, int(math.hypot(bx - ax, by - ay) / 2.3))
            for i in range(n):
                t = i / n
                lucruri.append((ay + (by - ay) * t, 'tarus', (ax + (bx - ax) * t, ay + (by - ay) * t, z['fel'] == 'cazut')))
    for t in aranjare['turnuri']:
        lucruri.append((t[1], 'turn', tuple(t)))
    for p in aranjare['piese']:
        lucruri.append((p['y'], 'piesa', p))
    lucruri.sort(key=lambda l: l[0])

    d = ImageDraw.Draw(out)
    for _, fel, a in lucruri:
        if fel == 'tarus':
            tarus(d, a[0], a[1], rnd, a[2])
        elif fel == 'turn':
            turn(d, *a)
        else:
            pune(out, a)
            d = ImageDraw.Draw(out)
    out.save(args.out)
    print(args.out, out.size)


if __name__ == '__main__':
    main()
