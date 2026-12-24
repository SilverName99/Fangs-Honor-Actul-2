# Machetele luptei, compuse cum o fac FundalBuilder, MomentulZilei și camera luptei, fără Unity. Din rădăcina proiectului:
#   python Surse/Fundaluri/Pod/planse/macheta.py
# Scrie planșele din folderul ăsta. Lumina e liniară, ca în proiect, iar scena de luptă nu are efecte de ecran. Culorile
# luminilor intră neschimbate (tărie × culoare); culorile straturilor, trecute în liniar. Așa iese la fel ca în joc.
# Potrivit pe capturi din joc: _teste/revizie/cap_dupa/01_pod_t_08_lupta.png (ziua) și 03_sfarsit_09_noapte.png (noaptea, cu torțe).
import importlib.util, math, os, sys
import numpy as np, cv2
from PIL import Image, ImageDraw, ImageFont

AICI = os.path.dirname(os.path.abspath(__file__))
P = os.path.normpath(os.path.join(AICI, '..', '..', '..', '..')) + os.sep
W, H = 1920, 1080
PANOU = 803                                                                                 # de aici în jos e interfața luptei

def lin(c):
    c = np.asarray(c, np.float32); return np.where(c <= 0.04045, c / 12.92, ((c + 0.055) / 1.055) ** 2.4).astype(np.float32)
def srgb(c):
    c = np.clip(np.asarray(c, np.float32), 0, None); return np.where(c <= 0.0031308, c * 12.92, 1.055 * np.power(c, 1 / 2.4) - 0.055).astype(np.float32)
def hexa(s): return np.array([int(s[i:i + 2], 16) / 255 for i in (1, 3, 5)], np.float32)
def gri(c): return np.full(3, float(c[0] * 0.3 + c[1] * 0.59 + c[2] * 0.11), np.float32)
def intre(a, b, t): return a + (b - a) * t
def trepte(x, a, b):
    t = np.clip((x - a) / (b - a), 0, 1); return t * t * (3 - 2 * t)
def cale(c): return c if os.path.isabs(c) else P + c
def peste(jos, sus): return jos * (1 - sus[..., 3:4]) + sus[..., :3]                       # culori deja înmulțite cu opacitatea

def citeste(f):
    d = {}
    for r in open(cale(f), encoding='utf-8-sig'):
        l = r.strip(); h = 0 if l.startswith('#') else l.find(' # ')
        if h >= 0: l = l[:h].strip()
        e = l.find('=')
        if e > 0: d.setdefault(l[:e].strip(), []).append(l[e + 1:].strip())
    return d

_img = {}
def imagine(f):
    if f not in _img:
        a = np.asarray(Image.open(cale(f)).convert('RGBA'), np.float32) / 255; al = a[..., 3:4]
        _img[f] = np.concatenate([lin(a[..., :3]) * al, al], -1)
    return _img[f]

class Scena:
    """scena din spec; inlocuiri: {numele stratului: altă imagine}, pentru ce nu e încă în Assets"""
    def __init__(self, spec, inlocuiri=None, latime=W):
        s = self.spec = citeste(spec); self.W = latime
        self.size = float(s['camera_size'][0]); self.cy = float(s['camera_y'][0]); self.cx = float(s.get('camera_x', ['0'])[0])
        self.k = H / (2 * self.size); self.straturi = []
        for l in s['layer']:
            f = [x.strip() for x in l.split('|')]
            self.straturi.append(dict(nume=f[0], img=(inlocuiri or {}).get(f[0], f[1]), ppu=float(f[2]), y=float(f[3]), f=float(f[4]), ord=int(f[5]), departe=len(f) > 6))
        self.mom = {}
        for l in citeste(s['moments'][0])['moment']:
            f = [x.strip() for x in l.split('|')]
            self.mom[f[0]] = dict(lumina=hexa(f[1]), tarie=float(f[2]), straturi=[hexa(x) for x in f[3].split()], torte=float(f[4]), stele=float(f[5]))
        v = citeste(s['weather'][0]); self.vremi = {}
        for l in v['vreme']:
            f = [x.strip() for x in l.split('|')]
            self.vremi[f[0]] = dict(lumina=float(f[1]), gri=float(f[2]), ceata=float(f[3]), ploaie=float(f[4]), torte=float(f[5]))
        self.panze = [float(x) for x in v['ceata_straturi'][0].split()]
        self.torte = [tuple(float(x) for x in l.split(',')) for l in s.get('ground_torch', [])]
        self._pus = {}
    def X(self, x): return self.W / 2 + (x - self.cx) * self.k
    def Y(self, y): return H / 2 - (y - self.cy) * self.k
    def ora(self, a, b, t):
        a, b = self.mom[a], self.mom[b]
        return {k: ([intre(x, y, t) for x, y in zip(a[k], b[k])] if k == 'straturi' else intre(a[k], b[k], t)) for k in a}
    def strat(self, i, dep=0.0):
        """stratul i pe ecran, repetat ca în joc; dep: cât s-a mutat camera (unități)"""
        if (i, dep) in self._pus: return self._pus[i, dep]
        L = self.straturi[i]; im = imagine(L['img']); h, w = im.shape[:2]; s = self.k / L['ppu']; tw = w * s
        n = math.ceil((max(self.W, W) + tw) / tw) + 1; x0 = self.W / 2 + dep * L['f'] * self.k - n * tw / 2; y0 = self.Y(L['y']) - h * s
        mic = cv2.resize(im, (max(1, round(w * s)), max(1, round(h * s))), interpolation=cv2.INTER_AREA) if s < 1 else im
        sx, sy = mic.shape[1] / w, mic.shape[0] / h; out = np.zeros((H, self.W, 4), np.float32)
        for j in range(n):
            xx = x0 + j * tw
            if xx > self.W or xx + tw < 0: continue
            t = cv2.warpAffine(mic, np.float32([[s / sx, 0, xx + (s / sx - 1) / 2], [0, s / sy, y0 + (s / sy - 1) / 2]]), (self.W, H), flags=cv2.INTER_LINEAR)
            a, b = max(0, int(round(xx))), min(self.W, int(round(xx + tw))); out[:, a:b] = t[:, a:b]
        self._pus[i, dep] = out; return out

# ---------------------------------------------------------------- luptătorii: desenele lor de luptă, la mărimea și pe locul lor
DES = {'Finn': ('Surse/Finn/finn_lupta.png', 229), 'Elian': ('Surse/Elian/elian_idle.png', 221), 'Vale': ('Surse/Vale/vale_sabie_scut_idle_mare.png', 327.7 / 1.366),
       'Orc': ('Surse/Orc/orc_idle.png', 188), 'Zdrobitor': ('Surse/Zdrobitor/zdrobitor_idle.png', 178), 'Aruncator': ('Surse/Aruncator/aruncator_idle.png', 188)}
K = H / 22
_des = {}
def desen(n):
    if n not in _des:
        a = np.asarray(Image.open(P + DES[n][0]).convert('RGBA'), np.float32) / 255; ys, xs = np.where(a[..., 3] > .08); a = a[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
        s = K / DES[n][1]; a = np.concatenate([lin(a[..., :3]) * a[..., 3:4], a[..., 3:4]], -1)
        _des[n] = cv2.resize(a, (round(a.shape[1] * s), round(a.shape[0] * s)), interpolation=cv2.INTER_AREA)
    return _des[n]
def locuri(nume, aliat, hw=19.5556, cx=2.9):                                                # AsezareLupta: cât de departe unul de altul
    j = sorted(desen(n).shape[1] / K / 2 for n in nume); j0 = j[len(j) // 2]; f = 1.25 + j0; sp = max(f, hw - 1.2 - j0); s = -1 if aliat else 1
    return [cx + s * (f + (sp - f) * (i // 2) / 2) for i in range(6)]
ALIATI = [('Vale', 0), ('Elian', 1), ('Finn', 2)]
PATRU = [('Orc', 0), ('Orc', 1), ('Zdrobitor', 2), ('Aruncator', 3)]
VAL1, VAL2 = [('Orc', 0), ('Orc', 1), ('Aruncator', 2)], [('Zdrobitor', 0), ('Orc', 1)]

def luptatori(S, img, aliati, inamici, lumina):
    toti = []
    for lista, al in ((aliati, True), (inamici, False)):
        if not lista: continue
        lx = locuri([n for n, _ in lista], al)
        toti += [((10 if loc % 2 == 0 else 0) + (2 - loc // 2), n, lx[loc], -1.7 if loc % 2 == 0 else 1.1) for n, loc in lista]
    for _, n, x, y in sorted(toti, key=lambda t: t[0]):
        d = desen(n); h, w = d.shape[:2]; x0, y0 = int(round(S.X(x) - w / 2)), int(round(S.Y(y) - h))
        a0, b0, a1, b1 = max(0, y0), max(0, x0), min(H, y0 + h), min(S.W, x0 + w)
        t = d[a0 - y0:a1 - y0, b0 - x0:b1 - x0].copy(); t[..., :3] *= lumina[a0:a1, b0:b1] if lumina.ndim == 3 else lumina
        img[a0:a1, b0:b1] = peste(img[a0:a1, b0:b1], t)
    return img

# ---------------------------------------------------------------- torțele înfipte în pământ (Torta.cs), ploaia și stelele
CULOARE_TORTA = np.float32([1, .62, .3])
def lumina_torte(S, m, v, clipa=.5):
    """cât adaugă torțele la lumină (doar pe drum, luptători și prim-plan)"""
    t = m['torte'] * v['torte']
    if t <= 0 or not S.torte: return 0
    X, Y = np.meshgrid(np.arange(S.W, dtype=np.float32), np.arange(H, dtype=np.float32)); L = np.zeros((H, S.W), np.float32)
    raza = 4.5 * intre(.6, 1, v['torte']); tare = 3.5 * t * (1 - .25 + .25 * 1.6 * clipa)
    for x, y in S.torte:
        d = np.hypot(X - S.X(x), Y - S.Y(y + 3.5)) / S.k; L += tare * lin(np.clip((1 - d / raza) / (1 - .5 / raza), 0, 1))
    return L[..., None] * CULOARE_TORTA

def pune_torte(S, img, m, v, lumina):
    if m['torte'] <= 0.001: return img
    b = imagine('Assets/Art/Efecte/Torta_Pamant.png'); h = round(3.4 * S.k); b = cv2.resize(b, (round(b.shape[1] * h / b.shape[0]), h), interpolation=cv2.INTER_AREA)
    f = os.path.join(AICI, 'flacara_din_joc.png'); f = lin(np.asarray(Image.open(f).convert('RGB'), np.float32) / 255) if os.path.exists(f) else None
    for i, (x, y) in enumerate(S.torte):
        x0, y0 = int(round(S.X(x) - b.shape[1] / 2)), int(round(S.Y(y) - h)); a0, a1 = max(0, x0), min(S.W, x0 + b.shape[1])
        if a1 <= a0: continue
        t = b[:, a0 - x0:a1 - x0].copy(); t[..., :3] *= lumina[y0:y0 + h, a0:a1] if np.ndim(lumina) == 3 else lumina
        t *= min(1, m['torte'] * 3); img[y0:y0 + h, a0:a1] = peste(img[y0:y0 + h, a0:a1], t)
        if f is not None:                                                                   # flacăra, scoasă din captura de noapte
            g = f[:, ::-1] if i % 2 else f; q = g.shape[0] // 2; cx, cy = int(round(S.X(x))), int(round(S.Y(y + 3.2)))
            u0, u1, w0, w1 = max(0, cy - q), min(H, cy + q), max(0, cx - q), min(S.W, cx + q)
            img[u0:u1, w0:w1] += g[u0 - cy + q:u1 - cy + q, w0 - cx + q:w1 - cx + q] * m['torte']
    return img

def stele(S, img, cat, rnd):
    if cat <= 0: return img
    for _ in range(350):
        x, y = rnd.uniform(0, S.W), rnd.uniform(0, H * .45); r = rnd.uniform(.08, .2) * S.k / 2; a = cat * rnd.uniform(.1, 1) ** 1.6 * .4; s = max(.5, r * .2)
        x0, y0 = int(x), int(y); g = np.arange(-4, 5); X, Y = np.meshgrid(g, g); p = np.exp(-((X - (x - x0)) ** 2 + (Y - (y - y0)) ** 2) / (2 * s * s)) * a
        u0, u1, w0, w1 = max(0, y0 - 4), min(H, y0 + 5), max(0, x0 - 4), min(S.W, x0 + 5)
        img[u0:u1, w0:w1] += p[u0 - y0 + 4:u1 - y0 + 4, w0 - x0 + 4:w1 - x0 + 4, None] * lin([.88, .92, .95])
    return img

def ploaie(S, img, culoare, p, rnd):
    if p <= 0: return img
    v = intre(13, 24, p); vx = -intre(1.5, 4.5, p); cate = int(2400 * p * p * (2 * S.size + 4) / v / 1.7 * 22 / 26 * S.W / W)
    a = np.zeros((H, S.W), np.float32); lung = .06 * math.hypot(v, vx) * S.k; dx, dy = vx / math.hypot(v, vx), v / math.hypot(v, vx)
    for _ in range(cate):
        x, y = rnd.uniform(-20, S.W + 20), rnd.uniform(-40, H); g = rnd.uniform(.08, .13) * S.k; l = (lung + g) * .36; o = rnd.uniform(.45, .85)
        cv2.line(a, (int(x * 16), int(y * 16)), (int((x + dx * l) * 16), int((y + dy * l) * 16)), float(o * g / 7), 1, cv2.LINE_AA, 4)
    a = np.clip(cv2.GaussianBlur(a, (0, 0), .6) * intre(.6, 1, p) * 1.15, 0, .9)[..., None]
    return img * (1 - a) + culoare * a

def compune(S, m, v, aliati=ALIATI, inamici=PATRU, dep=0.0, torte=True, fel='toate'):
    """fel: 'toate'; 'fundal' = doar cer, departe, mijloc; 'gol' = fără luptători"""
    if isinstance(m, str): m = S.mom[m]
    if isinstance(v, str): v = S.vremi[v]
    rnd = np.random.default_rng(7)
    lum = intre(m['lumina'], gri(m['lumina']), v['gri']); tarie = m['tarie'] * v['lumina']; G = tarie * lum
    aproape = G + (lumina_torte(S, m, v) if torte else 0); out = np.zeros((H, S.W, 3), np.float32)
    ceata = lin(intre(gri(lum), lum, .3) * np.clip(.75 * tarie, .08, .85)); apa = lin(intre(gri(lum), lum, .2) * np.clip(.9 * tarie, .18, .95))
    pusi = fel != 'toate'
    for i, st in enumerate(S.straturi):
        if fel == 'fundal' and not st['departe']: break
        if st['ord'] > 0 and not pusi: out = luptatori(S, out, aliati, inamici, aproape); pusi = True
        s = S.strat(i, dep).copy(); s[..., :3] *= lin(intre(m['straturi'][i], gri(m['straturi'][i]), v['gri'] * .8)) * (G if st['departe'] else aproape)
        out = peste(out, s)
        if i == 0: out = stele(S, out, m['stele'] * (1 - max(v['ceata'], v['ploaie'])), rnd)
        a = v['ceata'] * S.panze[i]
        if a > 0: a = a * s[..., 3:4] if st['f'] < 0 else a; out = out * (1 - a) + ceata * a
        if st['nume'] == 'Drum' and torte: out = pune_torte(S, out, m, v, aproape)
    return ploaie(S, out, apa, v['ploaie'], rnd) if fel != 'fundal' else out

def poza(a): return Image.fromarray((np.clip(srgb(a), 0, 1) * 255 + .5).astype(np.uint8))
def litere(m): return ImageFont.truetype(P + 'Assets/Fonts/Alegreya/Alegreya.ttf', m)

# ---------------------------------------------------------------- planșele
SPEC, CAMPIE = 'Surse/Fundaluri/Pod/pod_lupta.txt', 'Surse/Fundaluri/Campie/campie_lupta.txt'
RAND_ALIAT = -30 * math.sin(math.radians(2.5))                                              # la rândul aliaților, camera se rotește 2,5 grade (OrbitaCamerei)
def scena_pod(rupta=False, latime=W):
    return Scena(SPEC, {'Mijloc': os.path.join(AICI, '..', 'pod_3_mijloc%s.png' % ('_bariera_rupta' if rupta else ''))}, latime)

def cu_panou(img, text):
    """banda acoperită de panoul luptei, însemnată"""
    d = ImageDraw.Draw(img); d.rectangle([(0, PANOU), (W, H)], fill=(24, 22, 24)); d.line([(0, PANOU), (W, PANOU)], fill=(196, 160, 92), width=2)
    d.text((40, PANOU + 26), text, font=litere(34), fill=(232, 218, 186)); d.text((40, PANOU + 74), 'De aici în jos vine panoul luptei.', font=litere(24), fill=(168, 156, 132))
    return img

def foaie(bucati, latime, spatiu=14, titlu=44):
    """bucati: rânduri de (text, imagine); toate imaginile dintr-un rând, la aceeași lățime"""
    randuri = []
    for r in bucati:
        l = (latime - spatiu * (len(r) - 1)) // len(r); im = [(t, i.resize((l, round(i.height * l / i.width)), Image.LANCZOS) if i.width != l else i) for t, i in r]
        h = titlu + max(i.height for _, i in im); f = Image.new('RGB', (latime, h), (24, 22, 24)); d = ImageDraw.Draw(f); x = 0
        for t, i in im: d.text((x + 10, 6), t, font=litere(26), fill=(232, 218, 186)); f.paste(i, (x, titlu)); x += l + spatiu
        randuri.append(f)
    tot = Image.new('RGB', (latime, sum(f.height for f in randuri) + spatiu * (len(randuri) - 1)), (24, 22, 24)); y = 0
    for f in randuri: tot.paste(f, (0, y)); y += f.height + spatiu
    return tot

def captura_pe_pod(captura, S0, S1, m, dep):
    """o captură din joc cu fundalul schimbat: unde captura e câmpia, vine fundalul nou; luptătorii și interfața rămân, cu umbrele lor moi"""
    c = np.asarray(Image.open(P + captura).convert('RGB'), np.float32) / 255; el = lambda n: cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (n, n))
    a, b = (srgb(compune(S, m, 'Senin', fel='gol', dep=dep)) for S in (S0, S1)); d = np.abs(cv2.GaussianBlur(c - a, (0, 0), .7)).max(-1)
    q = cv2.morphologyEx((d > 9 / 255).astype(np.uint8), cv2.MORPH_OPEN, np.ones((2, 2), np.uint8))
    slab = (np.abs(cv2.GaussianBlur(c - a, (0, 0), 1.1)).max(-1) > 4.2 / 255).astype(np.uint8)                                  # ce seamănă cu fundalul, dar e lipit de un luptător
    for _ in range(9): q = q | (cv2.dilate(q, np.ones((3, 3), np.uint8)) & slab)
    q = cv2.morphologyEx(q, cv2.MORPH_CLOSE, el(5)); q[PANOU - 16:] = 1
    k, et, st, _ = cv2.connectedComponentsWithStats(q); q = np.isin(et, [i for i in range(1, k) if st[i, 4] > 300]).astype(np.uint8)
    gol, et, st, _ = cv2.connectedComponentsWithStats(1 - q, connectivity=4)
    q[np.isin(et, [i for i in range(1, gol) if st[i, 4] < 260 and (st[i, 4] < 30 or np.median(d[et == i]) > 2.6 / 255)])] = 1       # petele din luptători; golurile adevărate rămân goluri
    # marginea: cât din pixel e luptător și cât câmpie, față de cel mai diferit pixel din jur
    f = c - a; tare = (f * f).sum(-1); vf = tare.copy(); F = f.copy()
    for dy in range(-2, 3):
        for dx in range(-2, 3):
            t = np.roll(tare, (dy, dx), (0, 1)); mai = t > vf; vf = np.where(mai, t, vf); F = np.where(mai[..., None], np.roll(f, (dy, dx), (0, 1)), F)
    al = np.clip((f * F).sum(-1) / np.maximum(vf, 1e-5), 0, 1) * trepte(np.sqrt(vf), 10 / 255, 26 / 255); miez = cv2.erode(q, el(5)); al = np.where(miez > 0, 1, np.where(cv2.dilate(q, el(3)) > 0, al, 0))[..., None]
    r = c / np.maximum(a, .04); umbra = ((r.max(-1) < 1) & (r.min(-1) > .55) & (r.max(-1) - r.min(-1) < .06) & (miez == 0))[..., None]       # umbra unei bare: întunecă fundalul nou la fel
    liber = (1 - cv2.dilate(q, el(5))).astype(np.float32); umbre = cv2.GaussianBlur(f * liber[..., None], (0, 0), 3) / np.maximum(cv2.GaussianBlur(liber, (0, 0), 3), .05)[..., None]
    departe = cv2.GaussianBlur(liber, (0, 0), 1.0)[..., None]                                                                  # departe de luptători: fundalul nou, curat
    return Image.fromarray((np.clip(np.where(umbra, b * r.mean(-1, keepdims=True), c + (1 - al) * (b - a)) * (1 - departe) + (b + umbre) * departe, 0, 1) * 255 + .5).astype(np.uint8))

def zona_fetei(S, m, v, x, y, latura, dep):
    """pătratul din spatele fețelor, cum îl desenează ZonaPortret: noaptea e luminat până la 0,13"""
    cy = S.cy; S.cy = y; S._pus.clear(); g = compune(S, m, v, fel='gol', dep=dep); S.cy = cy; S._pus.clear()
    u, h = S.X(x), latura * S.k / 2; g = g[round(H / 2 - h):round(H / 2 + h), round(u - h):round(u + h)]
    vazut = max(1e-4, float(g.mean((0, 1)) @ np.float32([.2126, .7152, .0722]))); return poza(g * np.clip(float(lin(np.float32(.13))) / vazut, 1, 8))

def fete(S, nume, latura=236, spatiu=12):
    x, y, l = (float(t) for t in S.spec['portrait_zone'][0].split('|')); titluri = []; randuri = []
    for text, m, v in (('Ziua: întâi locul gol, apoi fețele; la rândul orcilor intră în cadru și steagul lor', 'Amiaza', 'Senin'), ('Seara', 'Seara', 'Senin'), ('Noaptea', 'Noapte', 'Senin'), ('Ploaie ușoară', 'Amiaza', 'Ploaie usoara')):
        r = Image.new('RGB', ((latura + spatiu) * (len(nume) + 1) - spatiu, latura), (24, 22, 24))
        z = {al: zona_fetei(S, m, v, x, y, l, RAND_ALIAT if al else -RAND_ALIAT).resize((latura, latura), Image.LANCZOS) for al in (True, False)}; r.paste(z[True], (0, 0))
        for j, (n, al) in enumerate(nume):
            f = P + 'Assets/Art/Interfata/Fete/%s_Portret.png' % n; f = f if os.path.exists(f) else P + 'Assets/Art/Interfata/Fete/%s.png' % n
            q = Image.open(f).convert('RGBA'); q.thumbnail((latura, latura), Image.LANCZOS); b = z[al].convert('RGBA'); b.alpha_composite(q, ((latura - q.width) // 2, latura - q.height)); r.paste(b.convert('RGB'), ((j + 1) * (latura + spatiu), 0))
        randuri.append([(text, r)])
    return foaie(randuri, r.width)

def orc_la_zid(S, talpi=(1118, 336), inalt=114):
    """un orc pus la zid, la mărimea lui de acolo: orizontul e la Y=186, iar luptătorii calcă la Y=740 (rândul din față) și 602 (cel din spate)"""
    a = compune(S, 'Amiaza', 'Senin', fel='gol'); d = desen('Orc'); s = inalt / 393; d = cv2.resize(d, (round(d.shape[1] * s), round(d.shape[0] * s)), interpolation=cv2.INTER_AREA)
    d = d.copy(); d[..., :3] = d[..., :3] * .62 + lin(np.float32([.62, .5, .34])) * d[..., 3:4] * .38                        # ceața de la distanța aceea
    x0, y0 = talpi[0] - d.shape[1] // 2, talpi[1] - d.shape[0]; t = d.copy(); t[..., :3] *= S.mom['Amiaza']['tarie'] * S.mom['Amiaza']['lumina']
    a[y0:y0 + t.shape[0], x0:x0 + t.shape[1]] = peste(a[y0:y0 + t.shape[0], x0:x0 + t.shape[1]], t); return poza(a).crop((900, 60, 1700, 460)).resize((1600, 800), Image.LANCZOS)

def steagul_de_aproape():
    """steagul de lângă pod, pe un ecran de 2560×1440 (acolo stratul nu mai e micșorat): cu dunga deschisă din prima tăiere și fără ea"""
    global H, K; sys.dont_write_bytecode = True                                              # fără __pycache__ lângă pod.py
    sp = importlib.util.spec_from_file_location('pod', os.path.join(AICI, '..', 'pod.py')); p = importlib.util.module_from_spec(sp); sp.loader.exec_module(p)
    a = p.strat(p.inchis(p.fasie('pod_1_inchis.png'), p.fasie('pod_2_rupt.png')), np.asarray(Image.open(p.CAMPIE).convert('RGBA'), np.float32) / 255, curat=False)
    a = np.round(np.clip(a, 0, 1) * 255).astype(np.float32) / 255; _img['inainte'] = np.concatenate([lin(a[..., :3]) * a[..., 3:4], a[..., 3:4]], -1)
    H, K = 1440, 1440 / 22; _des.clear(); randuri = []
    try:
        S = (Scena(SPEC, {'Mijloc': 'inainte'}, 2560), scena_pod(latime=2560))
        for t, m in (('Ziua', 'Amiaza'), ('Seara', 'Seara')):
            e = [poza(compune(s, m, 'Senin', dep=RAND_ALIAT)) for s in S]
            randuri.append([(t + ' · ' + c, i.crop((1560, 70, 2510, 470))) for c, i in zip(('înainte', 'acum'), e)])
            randuri.append([('De cinci ori mai mare', i.crop((2030, 108, 2220, 218)).resize((950, 550), Image.NEAREST)) for i in e])
    finally: H, K = 1080, 1080 / 22; _des.clear(); del _img['inainte']
    return foaie(randuri, 1914)

if __name__ == '__main__':
    def scrie(img, nume): img.save(os.path.join(AICI, nume), optimize=True); print(nume, img.size)
    A, B, C = scena_pod(), scena_pod(True), Scena(CAMPIE); D = RAND_ALIAT; sus = lambda a: poza(a).crop((0, 0, W, PANOU))
    cap = '_teste/revizie/cap_dupa/01_pod_t_08_lupta.png'
    dupa = captura_pe_pod(cap, C, A, C.ora('Dimineata', 'Amiaza', .45), D)
    scrie(foaie([[('Acum, în joc: lupta de la pod, pe câmpia obișnuită', Image.open(P + cap).convert('RGB'))], [('Aceeași captură, cu fundalul nou', dupa)]], W), '1_inainte_dupa.png')
    for nume, text, m, v in (('2_zi', 'Ziua, la amiază', 'Amiaza', 'Senin'), ('3_seara', 'Seara', 'Seara', 'Senin'), ('4_noapte_torte', 'Noaptea, cu torțele aprinse', 'Noapte', 'Senin'), ('5_ploaie_usoara', 'Ploaie ușoară, ziua', 'Amiaza', 'Ploaie usoara')):
        scrie(cu_panou(poza(compune(A, m, v, dep=D)), text), nume + '.png')
    scrie(foaie([[('Primul val: bariera întreagă', sus(compune(A, 'Amiaza', 'Senin', inamici=VAL1, dep=D)))], [('Al doilea val: bariera ruptă și drumul deschis; restul e același', sus(compune(B, 'Amiaza', 'Senin', inamici=VAL2, dep=D)))]], W), '6_cele_doua_valuri.png')
    scrie(foaie([[(t + ' · câmpia de acum', sus(compune(C, m, v, dep=D))), (t + ' · podul', sus(compune(A, m, v, dep=D)))] for t, m, v in (('Ziua', 'Amiaza', 'Senin'), ('Seara', 'Seara', 'Senin'), ('Noaptea', 'Noapte', 'Senin'), ('Ploaie ușoară', 'Amiaza', 'Ploaie usoara'))], W), '7_langa_campie.png')
    F = scena_pod(latime=2520)                                                                # pătratul fețelor trece puțin de marginea ecranului
    scrie(fete(F, [('Vale', True), ('Elian', True), ('Finn', True), ('Bram', True), ('Kaia', True), ('Orc', False), ('Zdrobitor', False)]), '8_in_spatele_fetelor.png')
    scrie(foaie([[('Un orc pus la zid, la mărimea lui de acolo: zidul are cam un orc și jumătate, stâlpii porții aproape doi', orc_la_zid(A))]], 1600), '9_marimea_palisadei.png')
    scrie(steagul_de_aproape(), '10_steagul_de_aproape.png')
