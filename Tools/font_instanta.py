"""One weight of a variable font, as a font file of its own: Unity reads a variable TrueType only at its default weight, and
TextMeshPro's own "bold" only swells the thin one.

    python Tools/font_instanta.py <variable.ttf> <weight> <out.ttf>
    python Tools/font_instanta.py Assets/Fonts/Cinzel/Cinzel.ttf 700 Assets/Resources/Fonturi/CinzelBold.ttf

The outlines and the advances are moved as the font itself says (fvar, avar, gvar); everything else is copied. For fonts with
one axis, wght, and glyf outlines, as those of Assets/Fonts are (OFL: a changed copy may be made and kept with the licence).
"""
import struct
import sys

import numpy as np

U16 = lambda b, o: struct.unpack_from('>H', b, o)[0]
I16 = lambda b, o: struct.unpack_from('>h', b, o)[0]
U32 = lambda b, o: struct.unpack_from('>I', b, o)[0]
F2 = lambda b, o: struct.unpack_from('>h', b, o)[0] / 16384


def tabele(b):
    return {b[12 + 16 * i:16 + 16 * i].decode(): b[U32(b, 20 + 16 * i):U32(b, 20 + 16 * i) + U32(b, 24 + 16 * i)] for i in range(U16(b, 4))}


def pozitia(t, greutate):
    """the weight on the font's own scale, 0 (its default) .. 1"""
    f = t['fvar']
    o = U16(f, 4)
    assert U16(f, 8) == 1 and f[o:o + 4] == b'wght', 'one axis, wght'
    mic, implicit, mare = (struct.unpack_from('>i', f, o + 4 + 4 * i)[0] / 65536 for i in range(3))
    x = (greutate - implicit) / ((mare if greutate > implicit else implicit) - (implicit if greutate > implicit else mic))
    if 'avar' in t:
        a = t['avar']
        p = [(F2(a, 10 + 4 * i), F2(a, 12 + 4 * i)) for i in range(U16(a, 8))]
        x = float(np.interp(round(x * 16384) / 16384, [q[0] for q in p], [q[1] for q in p]))
    return x


class Glif:
    """a glyph as points: the outline's own (or one for each part of a composed one), then the four that carry its advance"""

    def __init__(g, b, avans, lsb):
        g.gol = len(b) == 0
        g.parti, g.capete, g.flag, xy, g.instr = [], [], [], [], b''
        n = I16(b, 0) if b else 0
        xmin = I16(b, 2) if b else 0
        if n >= 0 and b:
            o = 10
            g.capete = [U16(b, o + 2 * i) for i in range(n)]
            o += 2 * n
            li = U16(b, o)
            g.instr = b[o + 2:o + 2 + li]
            o += 2 + li
            cate = g.capete[-1] + 1 if n else 0
            while len(g.flag) < cate:
                f = b[o]
                o += 1
                rep = 1
                if f & 8:
                    rep += b[o]
                    o += 1
                g.flag += [f] * rep
            axe = []
            for scurt, la_fel in ((2, 16), (4, 32)):
                v, l = 0, []
                for f in g.flag:
                    if f & scurt:
                        v += b[o] if f & la_fel else -b[o]
                        o += 1
                    elif not f & la_fel:
                        v += I16(b, o)
                        o += 2
                    l.append(v)
                axe.append(l)
            xy = list(zip(*axe))
        elif b:
            o, mai = 10, True
            while mai:
                f, idx = U16(b, o), U16(b, o + 2)
                o += 4
                assert f & 2, 'parts placed by points'
                a = struct.unpack_from('>hh' if f & 1 else '>bb', b, o)
                o += 4 if f & 1 else 2
                s = 8 if f & 0x80 else 4 if f & 0x40 else 2 if f & 8 else 0
                g.parti.append([f, idx, b[o:o + s]])
                xy.append(a)
                o += s
                mai = f & 0x20
            if g.parti[-1][0] & 0x100:
                g.instr = b[o + 2:o + 2 + U16(b, o)]
        st = xmin - lsb
        g.p = np.array(list(xy) + [(st, 0), (st + avans, 0), (0, 0), (0, 0)], float)

    def muta(g, delte):
        g.p = np.round(g.p + delte)

    @property
    def avans(g):
        return int(g.p[-3][0] - g.p[-4][0])


def puncte(b, o):
    n = b[o]
    o += 1
    if n & 0x80:
        n = (n & 0x7f) << 8 | b[o]
        o += 1
    if n == 0:
        return None, o   # all of them
    l, v = [], 0
    while len(l) < n:
        c = b[o]
        o += 1
        for _ in range((c & 0x7f) + 1):
            v += U16(b, o) if c & 0x80 else b[o]
            o += 2 if c & 0x80 else 1
            l.append(v)
    return l, o


def delte(b, o, n):
    l = []
    while len(l) < n:
        c = b[o]
        o += 1
        for _ in range((c & 0x3f) + 1):
            if c & 0x80:
                l.append(0)
            elif c & 0x40:
                l.append(I16(b, o))
                o += 2
            else:
                l.append(struct.unpack_from('b', b, o)[0])
                o += 1
    return l, o


def intre(p, d, avem, capete):
    """the points a tuple doesn't name move with their neighbours on the same outline (IUP)"""
    de = 0
    for c in capete:
        idx = [i for i in range(de, c + 1) if avem[i]]
        for k, i in enumerate(idx):
            j = idx[(k + 1) % len(idx)]
            q = i
            while True:
                q = q + 1 if q < c else de
                if q == j:
                    break
                for a in (0, 1):
                    x, x1, x2, d1, d2 = p[q][a], p[i][a], p[j][a], d[i][a], d[j][a]
                    if x1 > x2:
                        x1, x2, d1, d2 = x2, x1, d2, d1
                    d[q][a] = (d1 if d1 == d2 else 0) if x1 == x2 else d1 if x <= x1 else d2 if x >= x2 else d1 + (d2 - d1) * (x - x1) / (x2 - x1)
        de = c + 1


def variatii(t, glife, unde):
    v = t['gvar']
    comune = [F2(v, U32(v, 8) + 2 * i) for i in range(U16(v, 6))]
    lung = U16(v, 14) & 1
    baza = U32(v, 16)
    of = [U32(v, 20 + 4 * i) if lung else 2 * U16(v, 20 + 2 * i) for i in range(len(glife) + 1)]
    for g, a, z in zip(glife, of, of[1:]):
        if a == z:
            continue
        b = v[baza + a:baza + z]
        n = len(g.p)
        cate, o = U16(b, 0), U16(b, 2)
        toate = None
        if cate & 0x8000:
            toate, o = puncte(b, o)
        h, tot = 4, np.zeros((n, 2))
        for _ in range(cate & 0xfff):
            marime, ti = U16(b, h), U16(b, h + 2)
            h += 4
            if ti & 0x8000:
                varf = F2(b, h)
                h += 2
            else:
                varf = comune[ti & 0xfff]
            de, pana = min(varf, 0), max(varf, 0)
            if ti & 0x4000:
                de, pana = F2(b, h), F2(b, h + 2)
                h += 4
            s = 1 if varf == 0 or unde == varf else 0 if unde <= de or unde >= pana else (unde - de) / (varf - de) if unde < varf else (pana - unde) / (pana - varf)
            if s:
                q, care = o, toate
                if ti & 0x2000:
                    care, q = puncte(b, q)
                idx = range(n) if care is None else care
                dx, q = delte(b, q, len(idx))
                dy, q = delte(b, q, len(idx))
                d, avem = np.zeros((n, 2)), [False] * n
                for i, x, y in zip(idx, dx, dy):
                    d[i] = x, y
                    avem[i] = True
                if g.capete and not all(avem):
                    intre(g.p, d, avem, g.capete)
                tot += d * s
            o += marime
        g.muta(tot)


def scrie_glif(g, cutii):
    if g.gol:
        return b'', None
    if g.parti:
        out, cutie = b'', None
        for i, (f, idx, scara) in enumerate(g.parti):
            x, y = int(g.p[i][0]), int(g.p[i][1])
            out += struct.pack('>HHhh', f | 1, idx, x, y) + scara
            c = cutii(idx)
            if c and not scara:
                c = (c[0] + x, c[1] + y, c[2] + x, c[3] + y)
                cutie = c if cutie is None else (min(cutie[0], c[0]), min(cutie[1], c[1]), max(cutie[2], c[2]), max(cutie[3], c[3]))
        if g.parti[-1][0] & 0x100:
            out += struct.pack('>H', len(g.instr)) + g.instr
        cutie = cutie or (0, 0, 0, 0)
        return struct.pack('>hhhhh', -1, *cutie) + out, cutie
    p = g.p[:-4].astype(int)
    cutie = (*p.min(0), *p.max(0))
    d = np.diff(np.vstack([[0, 0], p]), axis=0)
    flag, xs, ys = [], b'', b''
    for f, (dx, dy) in zip(g.flag, d):
        n = f & 0x41   # on the curve or not; overlapping outlines
        if dx == 0:
            n |= 16
        elif -256 < dx < 256:
            n |= 2 | (16 if dx > 0 else 0)
            xs += bytes([abs(dx)])
        else:
            xs += struct.pack('>h', dx)
        if dy == 0:
            n |= 32
        elif -256 < dy < 256:
            n |= 4 | (32 if dy > 0 else 0)
            ys += bytes([abs(dy)])
        else:
            ys += struct.pack('>h', dy)
        flag.append(n)
    fl, i = b'', 0
    while i < len(flag):
        j = i
        while j + 1 < len(flag) and flag[j + 1] == flag[i] and j - i < 255:
            j += 1
        fl += bytes([flag[i] | 8, j - i]) if j > i else bytes([flag[i]])
        i = j + 1
    return (struct.pack('>hhhhh', len(g.capete), *(int(c) for c in cutie)) + b''.join(struct.pack('>H', c) for c in g.capete)
            + struct.pack('>H', len(g.instr)) + g.instr + fl + xs + ys), cutie


def nume_noi(t, greutate):
    """the names a system shows: the family's, with the weight"""
    b = t['name']
    stil = {600: 'SemiBold', 700: 'Bold', 800: 'ExtraBold', 900: 'Black'}.get(greutate, str(greutate))
    familie = next(b[U16(b, 4) + U16(b, 16 + 12 * i):][:U16(b, 14 + 12 * i)].decode('utf-16-be') for i in range(U16(b, 2)) if U16(b, 6 + 12 * i) == 3 and U16(b, 12 + 12 * i) == 1)
    noi = {1: familie if greutate == 700 else f'{familie} {stil}', 2: 'Bold' if greutate == 700 else 'Regular', 4: f'{familie} {stil}', 6: f'{familie}-{stil}'.replace(' ', '')}
    rand, date = [], b''
    for i in range(U16(b, 2)):
        pl, enc, limba, nid, lung, of = struct.unpack_from('>HHHHHH', b, 6 + 12 * i)
        s = b[U16(b, 4) + of:][:lung]
        if nid in noi:
            s = noi[nid].encode('utf-16-be' if pl != 1 else 'mac-roman')
        rand.append(struct.pack('>HHHHHH', pl, enc, limba, nid, len(s), len(date)))
        date += s
    return struct.pack('>HHH', 0, len(rand), 6 + 12 * len(rand)) + b''.join(rand) + date


def main():
    sursa, greutate, iesire = sys.argv[1], int(sys.argv[2]), sys.argv[3]
    b = open(sursa, 'rb').read()
    t = tabele(b)
    n = U16(t['maxp'], 4)
    nh = U16(t['hhea'], 34)
    met = [struct.unpack_from('>Hh', t['hmtx'], 4 * min(i, nh - 1)) if i < nh else (U16(t['hmtx'], 4 * (nh - 1)), I16(t['hmtx'], 4 * nh + 2 * (i - nh))) for i in range(n)]
    lung = I16(t['head'], 50)
    loca = [U32(t['loca'], 4 * i) if lung else 2 * U16(t['loca'], 2 * i) for i in range(n + 1)]
    glife = [Glif(t['glyf'][loca[i]:loca[i + 1]], *met[i]) for i in range(n)]
    variatii(t, glife, pozitia(t, greutate))

    gata = {}

    def al(i):
        if i not in gata:
            gata[i] = scrie_glif(glife[i], lambda k: al(k)[1])
        return gata[i]

    glyf, of, hmtx, cutii = b'', [0], b'', []
    for i, g in enumerate(glife):
        s, c = al(i)
        s += b'\0' * (-len(s) % 4)
        glyf += s
        of.append(len(glyf))
        hmtx += struct.pack('>Hh', max(0, g.avans), int(c[0] - g.p[-4][0]) if c else 0)
        if c:
            cutii.append(c)
    x0, y0, x1, y1 = (int(f(c[i] for c in cutii)) for i, f in ((0, min), (1, min), (2, max), (3, max)))
    head, hhea, os2 = bytearray(t['head']), bytearray(t['hhea']), bytearray(t['OS/2'])
    struct.pack_into('>hhhh', head, 36, x0, y0, x1, y1)
    struct.pack_into('>H', head, 44, 1 if greutate >= 600 else 0)
    struct.pack_into('>h', head, 50, 1)
    struct.pack_into('>I', head, 8, 0)
    struct.pack_into('>H', hhea, 10, max(g.avans for g in glife))
    struct.pack_into('>H', hhea, 34, n)
    struct.pack_into('>H', os2, 4, greutate)
    struct.pack_into('>H', os2, 62, U16(os2, 62) & ~0x61 | (0x20 if greutate == 700 else 0))
    t.update({'glyf': glyf, 'loca': b''.join(struct.pack('>I', o) for o in of), 'hmtx': hmtx, 'head': bytes(head), 'hhea': bytes(hhea), 'OS/2': bytes(os2), 'name': nume_noi(t, greutate)})
    for x in ('DSIG', 'HVAR', 'MVAR', 'STAT', 'avar', 'fvar', 'gvar', 'cvar'):
        t.pop(x, None)

    suma = lambda s: sum(struct.unpack(f'>{(len(s) + 3) // 4}I', s + b'\0' * (-len(s) % 4))) & 0xffffffff
    k = len(t)
    e = k.bit_length() - 1
    cap = struct.pack('>IHHHH', 0x00010000, k, 16 << e, e, k * 16 - (16 << e))
    o, dir_, date = 12 + 16 * k, b'', b''
    for nume in sorted(t):
        s = t[nume]
        dir_ += struct.pack('>4sIII', nume.encode(), suma(s), o + len(date), len(s))
        date += s + b'\0' * (-len(s) % 4)
    f = bytearray(cap + dir_ + date)
    h = U32(f, 12 + 16 * sorted(t).index('head') + 8)
    struct.pack_into('>I', f, h + 8, (0xB1B0AFBA - suma(bytes(f))) & 0xffffffff)
    open(iesire, 'wb').write(f)
    print(f'{iesire}: weight {greutate}, {n} glyphs, {len(f) // 1024} KB')


if __name__ == '__main__':
    main()
