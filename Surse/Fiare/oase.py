"""The bones of the four beasts: one drawing, one piece, nothing cut.

The beasts only stand and breathe (a foe has no walk), so their whole drawing is ONE soft mesh: no seam in the fur, the bark or
the fog, no hidden part to complete, and the figure can be faded (the wolf in the fog) without showing one layer through another.
What bends where is painted in X.rig.json, key "paint": a base bone, then areas laid over it in order, each a polygon that hands
its points to a bone, with a soft edge. The files that come out are the usual ones: RigBuilder and AnimBuilder read them as they are.

    python oase.py <lup_ceata|scorburar|salamazdra|pietros|toate> [--schite <folder>]      from the project's root

Writes unity/<Nume>.psb and unity/<Nume>.rig.txt. With --schite, also the proofs: the bones and the areas over the drawing, eight
frames of the movement (the real weights and curves, Tools/rig/rig_anim.py), the furthest poses enlarged, a stretch map.

"paint": {"base": "spate", "areas": [{"bone": "piept", "polygon": [[x, y], ...], "feather": 140, "max": 1}, ...]}
    feather = half the width of the soft edge, in pixels of the drawing; max = the most this area takes (default 1).
"""
import json
import math
import os
import subprocess
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw, ImageFont

AICI = os.path.dirname(os.path.abspath(__file__))
RIG = os.path.join(AICI, '..', '..', 'Tools', 'rig')
NUME = {'lup_ceata': 'LupCeata', 'scorburar': 'Scorburar', 'salamazdra': 'Salamazdra', 'pietros': 'Pietros'}


def neted(x):
    x = np.clip(x, 0, 1)
    return x * x * (3 - 2 * x)


def ruleaza(*a):
    r = subprocess.run([sys.executable, '-X', 'utf8', *a], capture_output=True, text=True, encoding='utf-8')
    if r.returncode:
        raise SystemExit(r.stdout + r.stderr)
    return r.stdout.strip()


def greutati(spec, x, y):
    """Weights (points x bones) at the drawing's points, from the painted areas."""
    oase = list(spec['bones'])
    w = np.zeros((len(x), len(oase)))
    w[:, oase.index(spec['paint']['base'])] = 1
    for z in spec['paint']['areas']:
        p = np.array(z['polygon'], np.float32).reshape(-1, 1, 2)
        d = np.array([cv2.pointPolygonTest(p, (float(a), float(b)), True) for a, b in zip(x, y)])
        m = neted((d + z['feather']) / (2 * z['feather'])) * z.get('max', 1)
        w *= (1 - m)[:, None]
        w[:, oase.index(z['bone'])] += m
    return oase, w


def plasa(spec, bucati, iesire):
    meta = json.load(open(os.path.join(bucati, 'pieces.json'), encoding='utf-8'))
    W, H = meta['canvas']
    (p,) = meta['pieces']
    img = np.array(Image.open(os.path.join(bucati, p['name'] + '.png')).convert('RGBA'))
    h, w = img.shape[:2]
    c = spec.get('mesh_cell', 24)
    xs, ys = list(range(0, w, c)) + [w], list(range(0, h, c)) + [h]
    plin = [(i, j) for j in range(len(ys) - 1) for i in range(len(xs) - 1) if img[ys[j]:ys[j + 1], xs[i]:xs[i + 1], 3].any()]
    nr = {}
    for i, j in plin:
        for g in ((i, j), (i + 1, j), (i + 1, j + 1), (i, j + 1)):
            nr.setdefault(g, len(nr))
    gx = np.array([xs[i] for i, _ in nr], float)
    gy = np.array([ys[j] for _, j in nr], float)
    oase, g = greutati(spec, p['left'] + gx, p['top'] + gy)
    r = [f'C,{W},{H}']
    r += [f"B,{n},{b['parent'] or ''},{b['head'][0]},{b['head'][1]},{b['tail'][0]},{b['tail'][1]}" for n, b in spec['bones'].items()]
    r.append(f"L,{p['name']},{spec['paint']['base']},{p['left']},{p['top']},{p['right']},{p['bottom']}")
    r.append(f"P,{p['name']},{'|'.join(oase)}")
    for k in range(len(gx)):
        o = np.argsort(-g[k], kind='stable')[:4]
        v = g[k][o] / g[k][o].sum()
        v = [round(float(a), 4) for a in v]
        v[0] = round(1 - sum(v[1:]), 4)
        r.append(f"V,{int(gx[k])},{int(h - gy[k])}," + ','.join(f'{int(b) if a else 0},{a:.4f}' for b, a in zip(o, v)))
    margini = {}
    for i, j in plin:
        a, b, d, e = nr[(i, j)], nr[(i + 1, j)], nr[(i + 1, j + 1)], nr[(i, j + 1)]
        r += [f'T,{a},{b},{d}', f'T,{a},{d},{e}']
        for m in ((a, b), (b, d), (d, e), (e, a)):
            m = (min(m), max(m))
            margini[m] = margini.get(m, 0) + 1
    r += [f'E,{a},{b}' for (a, b), n in margini.items() if n == 1]
    open(iesire, 'w', newline='\n', encoding='utf-8').write('\n'.join(r) + '\n')
    return f"{len(nr)} puncte, {2 * len(plin)} triunghiuri, {len(oase)} oase"


def litera(n):
    try:
        return ImageFont.truetype('arial.ttf', n)
    except OSError:
        return ImageFont.load_default()


def schite(nume, spec, dosar, bucati, rig, animatie):
    os.makedirs(dosar, exist_ok=True)
    N = NUME[nume]
    img = Image.open(os.path.join(AICI, nume, spec['image'])).convert('RGBA')
    W, H = img.size
    # 1. the areas and the bones over the drawing
    yy, xx = np.mgrid[0:H:8, 0:W:8]
    oase, g = greutati(spec, xx.ravel(), yy.ravel())
    cul = np.array([[int(255 * c) for c in __import__('colorsys').hsv_to_rgb((i * 0.381966) % 1, .75, 1)] for i in range(len(oase))], float)
    harta = cv2.resize((g @ cul).reshape(yy.shape + (3,)).astype(np.float32), (W, H))
    a = np.array(img).astype(np.float32)
    al = a[..., 3:4] / 255
    f = np.clip((a[..., :3] * .55 + harta * .45), 0, 255) * al + 70 * (1 - al)
    im = Image.fromarray(f.astype(np.uint8))
    d = ImageDraw.Draw(im)
    for n, b in spec['bones'].items():
        d.line([tuple(b['head']), tuple(b['tail'])], fill='white', width=4)
        d.ellipse([b['head'][0] - 8, b['head'][1] - 8, b['head'][0] + 8, b['head'][1] + 8], fill=(255, 220, 60), outline='black')
        d.text(((b['head'][0] + b['tail'][0]) / 2 + 8, (b['head'][1] + b['tail'][1]) / 2), n, fill='white', font=litera(24), stroke_width=3, stroke_fill='black')
    im.resize((W * 2 // 3, H * 2 // 3), Image.LANCZOS).save(os.path.join(dosar, N + '_oase.jpg'), quality=88)
    # 2. eight frames, 3. the furthest poses
    A = os.path.join(RIG, 'rig_anim.py')
    print(ruleaza(A, 'cifre', animatie, '--rig', rig))
    ruleaza(A, 'foaie', animatie, bucati, os.path.join(dosar, N + '_cadre.jpg'), '--rig', rig, '--cadre', '8', '--pe-rand', '4', '--scara', '0.25')
    ruleaza(A, 'gif', animatie, bucati, os.path.join(dosar, N + '.gif'), '--rig', rig, '--cadre', '40', '--scara', '0.3')
    ruleaza(A, 'incheieturi', animatie, bucati, os.path.join(dosar, N + '_incheieturi.jpg'), '--rig', rig, '--raza', '210', '--peste', '0.6', '--scara', '0.9', '--pe-rand', '6')
    # 4. how far each point goes and how much the drawing is stretched between neighbours, over the whole loop
    sys.path.insert(0, RIG)
    import rig_anim as ra
    _, R, clip = ra.make(animatie, rig)
    (l,) = R.layers
    m = R.meshes[l[0]]
    v = np.column_stack([m['v'][:, 0] + l[1], m['v'][:, 1] + R.H - l[4], np.ones(len(m['v']))])
    toate = []
    for k in range(48):
        ma = clip.pose(R, clip.T * k / 48).matrices()
        s = np.stack([(ma[b] @ R.bind[b])[:2] for b in m['bones']])
        toate.append(np.einsum('nk,nkij,nj->ni', m['w'], s[m['i']], v))
    toate = np.array(toate)
    mers = np.linalg.norm(toate - v[None, :, :2], axis=2).max(0)
    t = m['t']
    def lat(q):
        return np.stack([np.linalg.norm(q[..., t[:, a], :] - q[..., t[:, b], :], axis=-1) for a, b in ((0, 1), (1, 2), (2, 0))], -1)
    intins = (lat(toate) / lat(v[None, :, :2]) - 1)
    c = v[t][:, :, :2].mean(1)
    plin = cv2.blur(np.array(img)[..., 3], (17, 17))[np.clip((R.H - c[:, 1]).astype(int), 0, H - 1), np.clip(c[:, 0].astype(int), 0, W - 1)] > 60
    peste = np.abs(intins).max((0, 2)) * plin   # only where there is something painted
    print(f"  cel mai mult se mișcă un punct: {mers.max():.1f} px; cel mai întins triunghi: {peste.max() * 100:.1f}%; întoarse pe dos: "
          + str(int(((lambda q: (q[:, t[:, 1], 0] - q[:, t[:, 0], 0]) * (q[:, t[:, 2], 1] - q[:, t[:, 0], 1]) - (q[:, t[:, 1], 1] - q[:, t[:, 0], 1]) * (q[:, t[:, 2], 0] - q[:, t[:, 0], 0]))(toate) >= 0).any(0).sum())))
    labe = [n for n in spec['bones'] if n.startswith('laba')]
    for n in labe:
        b = np.array(spec['bones'][n]['tail'], float)
        jos = np.argsort(np.hypot(v[:, 0] - b[0], v[:, 1] - (R.H - b[1])))[:4]
        print(f"  {n}: talpa se mișcă {np.abs(toate[:, jos] - v[None, jos, :2]).max():.2f} px")
    for i in np.argsort(-peste)[:3]:
        print(f"  întins la ({c[i, 0]:.0f}, {R.H - c[i, 1]:.0f}): {peste[i] * 100:.1f}%")


def main():
    arg = sys.argv[1:]
    dosar = arg[arg.index('--schite') + 1] if '--schite' in arg else None
    care = list(NUME) if arg and arg[0] == 'toate' else arg[:1]
    if not care or care[0] not in NUME:
        print(__doc__)
        return 2
    import tempfile
    for nume in care:
        sp = os.path.join(AICI, nume, nume + '.rig.json')
        spec = json.load(open(sp, encoding='utf-8'))
        N = NUME[nume]
        with tempfile.TemporaryDirectory() as tmp:
            b = os.path.join(tmp, 'bucati')
            print(N + ':', ruleaza(os.path.join(RIG, 'rig_cut.py'), sp, b).splitlines()[-2])
            rig = os.path.join(AICI, 'unity', N + '.rig.txt')
            print('  ' + plasa(spec, b, rig))
            print('  ' + ruleaza(os.path.join(RIG, 'rig_psb.py'), b, os.path.join(AICI, 'unity', N + '.psb')))
            if dosar:
                schite(nume, spec, dosar, b, rig, os.path.join(AICI, nume, nume + '_idle.txt'))
    return 0


if __name__ == '__main__':
    sys.exit(main())
