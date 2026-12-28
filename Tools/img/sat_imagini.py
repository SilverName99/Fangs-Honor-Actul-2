"""Pregătește imaginile unei vederi din sat (harta, o zonă, o cameră) pentru Unity, din specificația ei (de ex.
Surse/Baum/harta.txt), ca în Actul 1:

- fundalul de zi și de noapte, pe tot ecranul (1920×1080);
- fiecare piesă (clădire) la mărimea ei pe ecran (cel mult de 2 ori mai mare, ca să rămână clară pe ecrane mari);
- estomparea de jos (benzile „estompare=”), făcută direct în fundal și în piese, după rândurile de ecran pe care le
  acoperă: ca filtrul „backdrop-filter: blur” din Actul 1, care se aplică peste tot ce e dedesubt;
- strălucirea fiecărei piese la mouse (ca drop-shadow-ul din Actul 1: 2 px alb, apoi 14 px auriu), pusă în spatele ei;
  noaptea, cea făcută din imaginea de noapte;
- strălucirea fiecărei zone de clic fără piesă („contur=”): doar o linie de 7 px, estompată (fără linia însăși); cu
  „contur_lumina=<pixeli>|<tărie>”, și lumina care intră de pe margine, după forma lui (harta sectorului);
- imaginile de noapte (și variantele) ale unei piese, puse exact peste cea de zi: în Actul 1 unele erau mutate cu
  câțiva pixeli (casa cu 7), ceea ce se vedea la trecerea de la zi la noapte;
- geamurile luminate („fereastra=”): forma geamului (pixelii lui întunecați, din imaginea de noapte a hărții
  întregi), ca lumină care se adaugă peste el, cu un halou moale în jur;
- o bucată decupată din fundal după contururi („decupaj=”, de ex. rufele de pe sârmă, care se mișcă în vânt), cu
  fundalul de sub ea refăcut (cv2.inpaint), ca să nu se vadă dublă când se mișcă;
- stratul din față („paralaxa=”, de ex. gardul și drumul): tot ce e sub o linie, ca imagine aparte, cu fundalul de
  sub marginea lui refăcut, ca să se poată mișca puțin față de restul;
- personajele („personaj=”), puse ca piesele, fără noapte; cu cine se poate vorbi („vorbeste=”) are și strălucirea lui
  (contur_oameni.py);
- noaptea făcută din zi („noapte_din_zi=1”), pentru locurile fără imagine de noapte: ca tenta de noapte a Actului 1
  (rgba(40,60,135,0.65), înmulțită);
- alte imagini de fundal între ore („varianta_fundal=<imagine>|<de la>|<până la>|<zi sau noapte>”): peste imaginea de zi
  (sala tavernei la prânz, plină seara) sau în locul celei de noapte (taverna luminată cât e deschisă);
- fundalul după un semn al poveștii („fundal_dupa=<semn>|<petic zi>|<petic noapte>|<x>,<y>”): cel de la „fundal=”, cu câte
  un petic pus peste el la mărimea lui mare, cu colțul din stânga sus la (x, y): fundal_<semn>.png și
  fundal_<semn>_noapte.png (harta sectorului, cu podul liber); peticele, ca imagini întregi, nu se văd prin margini;
- noaptea hărților mari („noapte_albastra=”, „arde=”, „stinge=”, „lizibil=”, „geamuri=”) și un defect pictat, acoperit
  („curata=”): Tools/img/noapte_harti.py;
- prim-planul („primplan=<x,y x,y ...>”, câte un poligon pe rând, 0..1; în Actul 1 „primPlan”): bucățile acelea din
  fiecare fundal, ca să fie desenate din nou peste personaje (femeia de la masa din față, stâlpul cerdacului);
- cât un decupaj lipsește („decupaj_ascuns=<id>|<de la>|<până la>”), varianta de fundal a acelorași ore rămâne
  întreagă (dimineața, secerătorii din lan);
- cerul („cer=<până la y>”), din imaginea de zi: pixelii albaștri și norii albi de sus, legați de marginea de sus, ca
  mască: păsările zboară doar pe cer, deci prin spatele casei și al copacilor.

Scrie în dosarul de ieșire imaginile și asezare.txt, câte o linie: <nume>|<stânga>|<sus>|<scara>, cu colțul din
stânga sus al imaginii în pixeli de ecran la 1080 și câți pixeli de imagine are un pixel de ecran. SatBuilder.cs
le pune în scenă după ele.

    python sat_imagini.py Surse/Baum/harta.txt Assets/Art/Baum/Harta
"""
import math
import os
import sys

import cv2
import numpy as np
from PIL import Image, ImageDraw

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import noapte_harti   # noqa: E402

W, H = 1920, 1080
MAX_SCARA = 2.0
AURIU = (255 / 255, 214 / 255, 120 / 255)
CONTUR = (255 / 255, 225 / 255, 150 / 255)


def cu_aranjare(spec, spec_cale):
    """Ce a așezat autorul în editorul satului (Tools/img/sat_editor.py), din <vedere>.aranjare.txt de lângă
    specificație: locul și mărimea personajelor, contururile locurilor pe care le-a tras din nou."""
    cale = os.path.splitext(spec_cale)[0] + '.aranjare.txt'
    if not os.path.exists(cale):
        return spec
    a = citeste(cale)
    locuri = {f.split('|')[0]: f.split('|')[1:4] for f in a.get('personaj_loc', [])}
    noi = []
    for linie in spec.get('personaj', []):
        f = linie.split('|')
        if f[0] in locuri:
            f[2:5] = locuri[f[0]]
        noi.append('|'.join(f))
    if noi:
        spec['personaj'] = noi
    # the outlines he drew again, in place of the spec's (a new one only if its place is in the spec)
    ale_lui = {l.split('|')[0]: l for l in a.get('contur', [])}
    if ale_lui:
        locuri_spec = {l.split('|')[0] for l in spec.get('loc', [])}
        vechi = spec.get('contur', [])
        ids = [l.split('|')[0] for l in vechi]
        spec['contur'] = [ale_lui.get(i, l) for i, l in zip(ids, vechi)] + \
                         [l for i, l in ale_lui.items() if i not in ids and i in locuri_spec]
        for i in ale_lui:
            if i not in ids and i not in locuri_spec:
                print(f'aranjare: conturul „{i}” nu are loc= în specificație, rămâne deoparte')
    return spec


def citeste(cale):
    d = {}
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if not linie or linie.startswith('#') or '=' not in linie:
                continue
            k, v = linie.split('=', 1)
            d.setdefault(k.strip(), []).append(v.strip())
    return d


def incarca(cale):
    return np.asarray(Image.open(cale).convert('RGBA'), dtype=np.float32) / 255.0


def salveaza(arr, cale):
    Image.fromarray(np.clip(arr * 255.0 + 0.5, 0, 255).astype(np.uint8), 'RGBA').save(cale, optimize=True)


def cutii(sigma, n=3):
    """Lățimile a n neclarități în cutie care fac împreună o gaussiană cu deviația sigma."""
    w = math.sqrt(12 * sigma * sigma / n + 1)
    wl = int(math.floor(w))
    if wl % 2 == 0:
        wl -= 1
    wu = wl + 2
    m = round((12 * sigma * sigma - n * wl * wl - 4 * n * wl - 3 * n) / (-4 * wl - 4))
    return [wl if i < m else wu for i in range(n)]


def cutie(a, r, axa, margine):
    """Media pe 2r+1 pixeli de-a lungul unei axe; în afara imaginii: transparent (0) sau marginea repetată."""
    if r <= 0:
        return a
    pad = [(0, 0)] * a.ndim
    pad[axa] = (r + 1, r)
    p = np.pad(a, pad, mode='edge' if margine else 'constant')
    c = np.cumsum(p, axis=axa, dtype=np.float64)
    n = a.shape[axa]
    sus = np.take(c, np.arange(2 * r + 1, 2 * r + 1 + n), axis=axa)
    jos = np.take(c, np.arange(0, n), axis=axa)
    return ((sus - jos) / (2 * r + 1)).astype(np.float32)


def gauss(a, sigma, margine=False):
    if sigma < 0.3:
        return a
    for w in cutii(sigma):
        r = (w - 1) // 2
        a = cutie(a, r, 0, margine)
        a = cutie(a, r, 1, margine)
    return a


def estompeaza(img, sigma, margine=False):
    """Neclaritate cu alfa premultiplicat (fără margini întunecate în jurul pieselor)."""
    a = img[..., 3:4]
    pm = np.concatenate([img[..., :3] * a, a], -1)
    b = gauss(pm, sigma, margine)
    a2 = b[..., 3:4]
    rgb = np.where(a2 > 1e-4, b[..., :3] / np.maximum(a2, 1e-4), 0.0)
    return np.concatenate([np.clip(rgb, 0, 1), np.clip(a2, 0, 1)], -1)


def benzi_pe(img, sus_ecran, scara, benzi, tranzitie, margine=False):
    """Estomparea de jos peste o imagine pusă cu marginea de sus la sus_ecran (pixeli la 1080), scara pixeli de
    imagine pe pixel de ecran: fiecare bandă estompează ce a ieșit din cea de dinainte, de la rândul ei în jos."""
    h = img.shape[0]
    y = (sus_ecran + (np.arange(h, dtype=np.float32) + 0.5) / scara) / H
    for de, blur in benzi:
        m = np.clip((y - de) / tranzitie, 0, 1)
        if m.max() <= 0:
            continue
        b = estompeaza(img, blur * scara, margine)
        img = img + (b - img) * m[:, None, None]
    return img


def cu_margine(img, px):
    return np.pad(img, ((px, px), (px, px), (0, 0)), mode='constant')


def peste(sus, jos):
    """sus peste jos (alfa obișnuit)."""
    a1, a2 = sus[..., 3:4], jos[..., 3:4]
    a = a1 + a2 * (1 - a1)
    rgb = np.where(a > 1e-4, (sus[..., :3] * a1 + jos[..., :3] * a2 * (1 - a1)) / np.maximum(a, 1e-4), 0.0)
    return np.concatenate([rgb, a], -1)


def stralucire(alfa, scara):
    """Ca drop-shadow(0 0 2px #fff) drop-shadow(0 0 14px rgba(255,214,120,0.95)) din Actul 1, fără piesa însăși. Sub
    piesă rămâne doar o margine de 3 pixeli: cât se topește ziua în noapte, piesa e pe jumătate transparentă, iar albul
    de sub ea s-ar vedea prin ea, ca o pată."""
    a = alfa[..., None]
    alb = gauss(a, 2 * scara)
    unit = a + alb * (1 - a)
    aur = gauss(unit, 14 * scara) * 0.95
    jos = np.concatenate([np.broadcast_to(np.array(AURIU, np.float32), aur.shape[:2] + (3,)), aur], -1)
    sus = np.concatenate([np.ones(alb.shape[:2] + (3,), np.float32), alb], -1)
    img = peste(sus, jos)
    r = max(1, round(3 * scara))
    sub = cv2.erode((alfa > 0.98).astype(np.uint8), cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * r + 1, 2 * r + 1)))
    img[..., 3:4] *= 1 - gauss(sub.astype(np.float32)[..., None], scara)
    return img


def la_marimea_ecranului(alfa, scara):
    """Forma unei piese, câți pixeli are pe ecran (cel mult; niciodată mărită), cu laturile împărțite la patru: strălucirea
    ei e o pată moale, deci mai mult nu se vede, iar așa Unity o poate comprima (altfel ține de vreo zece ori mai mult pe
    placa video). Colțul din stânga sus rămâne pe loc. Întoarce forma și scara ei."""
    s = max(scara, 1.0)
    h, w = (int(math.ceil(v / s / 4) * 4) for v in alfa.shape)
    if s > 1:
        alfa = cv2.GaussianBlur(alfa, (0, 0), 0.35 * s)
        M = np.float32([[s, 0, (s - 1) / 2], [0, s, (s - 1) / 2]])
        return cv2.warpAffine(alfa, M, (w, h), flags=cv2.INTER_LINEAR | cv2.WARP_INVERSE_MAP), 1.0
    return np.pad(alfa, ((0, h - alfa.shape[0]), (0, w - alfa.shape[1]))), scara


def redimensioneaza(img, w, h):
    """Micșorare cu alfa premultiplicat (Lanczos)."""
    a = img[..., 3:4]
    pm = np.concatenate([img[..., :3] * a, a], -1)
    canale = [np.asarray(Image.fromarray(np.ascontiguousarray(pm[..., c]), "F").resize((w, h), Image.LANCZOS)) for c in range(4)]
    b = np.clip(np.stack(canale, -1), 0, 1)
    a2 = b[..., 3:4]
    rgb = np.where(a2 > 1e-4, b[..., :3] / np.maximum(a2, 1e-4), 0.0)
    return np.concatenate([np.clip(rgb, 0, 1), a2], -1).astype(np.float32)


def potrivire(zi, poz_zi, alta, poz_alta):
    """Cum se pune `alta` exact peste `zi` (pe ecran): o mărire s și o mutare t, din colțurile asemănătoare (ORB,
    RANSAC). poz = (stânga, sus, scara). Întoarce poziția nouă a celeilalte, sau pe cea veche dacă nu se potrivesc."""
    def gri(img):
        g = cv2.cvtColor((img[..., :3] * img[..., 3:4] * 255).astype(np.uint8), cv2.COLOR_RGB2GRAY)
        return cv2.equalizeHist(g)
    orb = cv2.ORB_create(4000)
    k1, d1 = orb.detectAndCompute(gri(zi), None)
    k2, d2 = orb.detectAndCompute(gri(alta), None)
    if d1 is None or d2 is None:
        return poz_alta
    m = sorted(cv2.BFMatcher(cv2.NORM_HAMMING, crossCheck=True).match(d2, d1), key=lambda x: x.distance)[:800]
    src = np.float32([k2[x.queryIdx].pt for x in m]) / poz_alta[2] + np.float32(poz_alta[:2])
    dst = np.float32([k1[x.trainIdx].pt for x in m]) / poz_zi[2] + np.float32(poz_zi[:2])
    M, inl = cv2.estimateAffinePartial2D(src, dst, method=cv2.RANSAC, ransacReprojThreshold=2.0)
    if M is None or inl is None or inl.sum() < 40:
        return poz_alta
    s = float(np.hypot(M[0, 0], M[1, 0]))
    if abs(s - 1) > 0.08:
        return poz_alta
    st, su = s * np.float32(poz_alta[:2]) + M[:, 2]
    return float(st), float(su), poz_alta[2] / s


def compune_noaptea(iesire, piese, scara=2.0):
    """Harta întreagă, noaptea, cum o arată jocul (pentru geamuri), la scara dată."""
    fundal = Image.open(os.path.join(iesire, 'fundal_noapte.png')).convert('RGBA').resize((int(W * scara), int(H * scara)), Image.LANCZOS)
    az = {}
    with open(os.path.join(iesire, 'asezare.txt'), encoding='utf-8') as f:
        for linie in f:
            if linie.startswith('#') or not linie.strip():
                continue
            n, x, y, s = linie.strip().split('|')
            az[n] = (float(x), float(y), float(s))
    for nume in piese:
        x, y, s = az[nume]
        im = Image.open(os.path.join(iesire, nume + '.png')).convert('RGBA')
        im = im.resize((max(1, round(im.width * scara / s)), max(1, round(im.height * scara / s))), Image.LANCZOS)
        strat = Image.new('RGBA', fundal.size, (0, 0, 0, 0))
        strat.paste(im, (round(x * scara), round(y * scara)))
        fundal.alpha_composite(strat)
    return np.asarray(fundal, np.float32) / 255.0


def geam(harta, x, y, w, h, scara=2.0):
    """Lumina unui geam: pixelii lui întunecați (cei mai închiși din jurul punctului), plini, cu un halou moale."""
    x0, y0 = int((x - w / 2) * scara), int((y - h / 2) * scara)
    cut = harta[y0:y0 + int(h * scara), x0:x0 + int(w * scara)]
    lum = cut[..., 0] * 0.3 + cut[..., 1] * 0.59 + cut[..., 2] * 0.11
    masca = (lum <= np.percentile(lum, 35) + 0.01).astype(np.uint8)
    n, eti, stat, centre = cv2.connectedComponentsWithStats(masca)
    if n > 1:
        c = np.float32([cut.shape[1] / 2, cut.shape[0] / 2])
        ales = min(range(1, n), key=lambda i: np.hypot(*(centre[i] - c)) - 0.02 * stat[i, cv2.CC_STAT_AREA])
        masca = (eti == ales).astype(np.uint8)
    masca = cv2.morphologyEx(masca, cv2.MORPH_CLOSE, np.ones((3, 3), np.uint8))
    m = int(14 * scara)
    pl = np.pad(masca.astype(np.float32), m)
    geamul = cv2.GaussianBlur(pl, (0, 0), 0.7 * scara)
    halou = cv2.GaussianBlur(pl, (0, 0), 5 * scara) * 0.6
    a = np.clip(geamul + halou, 0, 1)
    img = np.dstack([np.ones(a.shape + (3,), np.float32), a])
    return img, x0 / scara - m / scara, y0 / scara - m / scara


def main():
    spec_cale, iesire = sys.argv[1], sys.argv[2]
    radacina = os.getcwd()
    spec = cu_aranjare(citeste(spec_cale), spec_cale)
    os.makedirs(iesire, exist_ok=True)
    benzi = [(float(a), float(b)) for a, b in (x.split('|') for x in spec.get('estompare', []))]
    tranzitie = float(spec.get('tranzitie', ['0.08'])[0])
    asezare = []

    def scrie(nume, img, stanga, sus, scara):
        salveaza(img, os.path.join(iesire, nume + '.png'))
        asezare.append(f'{nume}|{stanga:.2f}|{sus:.2f}|{scara:.4f}')
        print(f'{nume}: {img.shape[1]}x{img.shape[0]} la ({stanga:.0f}, {sus:.0f}), scara {scara:.3f}')

    fundaluri = []
    for cale in spec['fundal'][0].split('|'):
        img = noapte_harti.curata(incarca(os.path.join(radacina, cale)), spec)
        if img.shape[:2] != (H, W):
            img = redimensioneaza(img, W, H)
        img[..., 3] = 1.0
        fundaluri.append(img)
    if spec.get('noapte_din_zi', ['0'])[0] == '1' and len(fundaluri) == 1:
        nt = fundaluri[0].copy()
        nt[..., :3] *= np.float32([1 - 0.65 + 0.65 * 40 / 255, 1 - 0.65 + 0.65 * 60 / 255, 1 - 0.65 + 0.65 * 135 / 255])
        fundaluri.append(nt)
    if len(fundaluri) > 1:
        fundaluri[1] = noapte_harti.noaptea(fundaluri[1], spec)
    sufixe = ['', '_noapte']
    nume_fundal = ['fundal', 'fundal_noapte'][:len(fundaluri)]
    ore_fundal = [None] * len(fundaluri)
    nz = nn = 0
    for linie in spec.get('varianta_fundal', []):
        f = linie.split('|')
        img = incarca(os.path.join(radacina, f[0]))
        if img.shape[:2] != (H, W):
            img = redimensioneaza(img, W, H)
        img[..., 3] = 1.0
        fundaluri.append(img)
        ore_fundal.append((float(f[1]), float(f[2])))
        if f[3] == 'noapte':
            nn += 1
            nume_fundal.append(f'fundal_vn{nn}')
        else:
            nz += 1
            nume_fundal.append(f'fundal_vz{nz}')
    # fundalul după un semn al poveștii: petice puse peste cel de la fundal=, la mărimea lui
    for linie in spec.get('fundal_dupa', []):
        f = linie.split('|')
        x, y = (int(v) for v in f[3].split(','))
        for sufix, petic, sursa in zip(sufixe, f[1:3], spec['fundal'][0].split('|')):
            img, p = noapte_harti.curata(incarca(os.path.join(radacina, sursa)), spec), incarca(os.path.join(radacina, petic))
            loc = img[y:y + p.shape[0], x:x + p.shape[1]]
            loc[..., :3] += (p[..., :3] - loc[..., :3]) * p[..., 3:4]
            if img.shape[:2] != (H, W):
                img = redimensioneaza(img, W, H)
            img[..., 3] = 1.0
            fundaluri.append(noapte_harti.noaptea(img, spec) if sufix else img)
            nume_fundal.append(f'fundal_{f[0]}{sufix}')
            ore_fundal.append(None)

    def poligon(text):
        return [tuple(float(c) for c in q.split(',')) for q in text.split()]

    for linie in spec.get('decupaj', []):
        did, poli = linie.split('|', 1)
        masca = Image.new('L', (W, H), 0)
        d = ImageDraw.Draw(masca)
        for pl in poli.split(';'):
            d.polygon(poligon(pl), fill=255)
        m = np.asarray(masca) > 0
        ys, xs = np.nonzero(m)
        x0, y0, x1, y1 = max(0, xs.min() - 10), max(0, ys.min() - 10), min(W, xs.max() + 11), min(H, ys.max() + 11)
        moale = cv2.GaussianBlur(m.astype(np.float32), (0, 0), 0.8)
        umplut = cv2.dilate(m.astype(np.uint8), np.ones((7, 7), np.uint8))
        ascuns = [tuple(float(v) for v in f[1:3]) for f in (l.split('|') for l in spec.get('decupaj_ascuns', [])) if f[0] == did]
        for i, img in enumerate(fundaluri):
            if ore_fundal[i] is not None and ore_fundal[i] in ascuns:
                continue                                       # bucata nu e pusă peste ea: rămâne întreagă
            if i < 2:
                bucata = img.copy()
                bucata[..., 3] = moale
                scrie(did + sufixe[i], bucata[y0:y1, x0:x1], x0, y0, 1.0)
            rgb = (np.clip(img[..., :3], 0, 1) * 255).astype(np.uint8)
            img[..., :3] = cv2.inpaint(rgb, umplut, 6, cv2.INPAINT_TELEA).astype(np.float32) / 255

    for linie in spec.get('paralaxa', [])[:1]:
        pts = poligon(linie.split('|')[0])
        sub = np.zeros((H, W), np.float32)
        xs = np.arange(W, dtype=np.float32)
        ylin = np.interp(xs, [p[0] for p in pts], [p[1] for p in pts])
        rows = np.arange(H, dtype=np.float32)[:, None]
        sub = np.clip((rows - ylin[None, :]) / 1.5 + 0.5, 0, 1)           # 1 sub linie, cu o margine moale
        banda = ((rows >= ylin[None, :] - 2) & (rows <= ylin[None, :] + 26)).astype(np.uint8)
        for i, img in enumerate(fundaluri):
            if i < 2:
                fata = img.copy()
                fata[..., 3] = sub
                scrie('fata' + sufixe[i], fata, 0, 0, 1.0)
            rgb = (np.clip(img[..., :3], 0, 1) * 255).astype(np.uint8)
            img[..., :3] = cv2.inpaint(rgb, banda, 8, cv2.INPAINT_TELEA).astype(np.float32) / 255

    for linie in spec.get('cer', [])[:1]:
        jos = int(float(linie))
        im = fundaluri[0]
        r, g, b = im[..., 0], im[..., 1], im[..., 2]
        mx, mn = im[..., :3].max(-1), im[..., :3].min(-1)
        sat = (mx - mn) / np.maximum(mx, 1e-3)
        m = (((b > r * 1.02) & (b > g * 0.98) & (mx > 0.3)) | ((mx > 0.62) & (sat < 0.22))).astype(np.uint8)
        m[jos:] = 0
        m = cv2.morphologyEx(m, cv2.MORPH_OPEN, np.ones((3, 3), np.uint8))
        n, eti, stat, _ = cv2.connectedComponentsWithStats(m)
        cer = np.zeros_like(m)
        for i in range(1, n):
            if stat[i, cv2.CC_STAT_TOP] == 0 or stat[i, cv2.CC_STAT_AREA] > 4000:
                cer[eti == i] = 1
        cer = cv2.morphologyEx(cer, cv2.MORPH_CLOSE, np.ones((5, 5), np.uint8))
        a = cv2.GaussianBlur(cer.astype(np.float32), (0, 0), 1.0)
        scrie('cer', np.dstack([np.ones(a.shape + (3,), np.float32), a]), 0, 0, 1.0)

    for i, img in enumerate(fundaluri):
        img = benzi_pe(img, 0, 1.0, benzi, tranzitie, margine=True)
        scrie(nume_fundal[i], img, 0, 0, 1.0)
        fundaluri[i] = img

    poligoane = [poligon(l) for l in spec.get('primplan', [])]
    if poligoane:
        k = 4                                                  # marginile netede, ca clip-path-ul din Actul 1
        masca = Image.new('L', (W * k, H * k), 0)
        d = ImageDraw.Draw(masca)
        for p in poligoane:
            d.polygon([(x * W * k, y * H * k) for x, y in p], fill=255)
        masca = np.asarray(masca.resize((W, H), Image.BOX), np.float32) / 255.0
        ys, xs = np.nonzero(masca)
        x0, y0, x1, y1 = max(0, xs.min() - 2), max(0, ys.min() - 2), min(W, xs.max() + 3), min(H, ys.max() + 3)
        for i, img in enumerate(fundaluri):
            bucata = img[y0:y1, x0:x1].copy()
            bucata[..., 3] = masca[y0:y1, x0:x1]
            scrie(nume_fundal[i].replace('fundal', 'primplan'), bucata, x0, y0, 1.0)

    variante = {}
    for v in spec.get('varianta', []):
        f = v.split('|')
        variante.setdefault(f[0], []).append(f[1])

    for linie in spec.get('piesa', []):
        f = linie.split('|')
        pid, x, y, sc = f[0], float(f[2]), float(f[3]), float(f[4])
        imagini = [('', f[5]), ('_noapte', f[6])] + [(f'_v{j + 1}', c) for j, c in enumerate(variante.get(pid, []))]
        zi = None
        for sufix, cale in imagini:
            src = incarca(os.path.join(radacina, cale))
            th = sc * H                                        # înălțimea pe ecran
            tw = th * src.shape[1] / src.shape[0]
            scara = min(MAX_SCARA, src.shape[0] / th)
            w, h = max(1, round(tw * scara)), max(1, round(th * scara))
            img = redimensioneaza(src, w, h) if (w, h) != (src.shape[1], src.shape[0]) else src
            stanga, sus = x * W - tw / 2, y * H - th            # colțul din stânga sus, pe ecran
            if zi is None:
                zi = (img, (stanga, sus, scara))
            else:                                              # noaptea exact peste ziua
                stanga, sus, scara = potrivire(zi[0], zi[1], img, (stanga, sus, scara))
            # loc pentru estompare și strălucire în jur
            m = int(math.ceil(3 * 16 * scara))
            img = cu_margine(img, m)
            stanga -= m / scara
            sus -= m / scara
            img = benzi_pe(img, sus, scara, benzi, tranzitie)
            scrie(pid + sufix, img, stanga, sus, scara)
            if sufix in ('', '_noapte'):                       # noaptea piesa e altă imagine, puțin mai mică: strălucirea ei
                forma, sc_forma = la_marimea_ecranului(img[..., 3], scara)
                scrie(pid + sufix + '_contur', stralucire(forma, sc_forma), stanga, sus, sc_forma)

    # cu cine se poate vorbi are contur pe forma lui (contur_oameni.py)
    from contur_oameni import contur_om, vorbitori
    vorbesc = vorbitori(spec)
    for linie in spec.get('personaj', []):
        f = linie.split('|')
        pid, x, y, sc = f[0], float(f[2]), float(f[3]), float(f[4])
        src = incarca(os.path.join(radacina, f[1]))
        th = sc * H
        tw = th * src.shape[1] / src.shape[0]
        scara = min(MAX_SCARA, src.shape[0] / th)
        w, h = max(1, round(tw * scara)), max(1, round(th * scara))
        img = redimensioneaza(src, w, h) if (w, h) != (src.shape[1], src.shape[0]) else src
        scrie(pid, img, x * W - tw / 2, y * H - th, scara)
        if pid in vorbesc:
            scrie(pid + '_contur', *contur_om(img, x * W - tw / 2, y * H - th, scara))

    for linie in spec.get('contur', []):
        lid, puncte = linie.split('|')
        p = [tuple(float(c) for c in q.split(',')) for q in puncte.split()]
        k = 2                                                   # tras de două ori mai mare, scris la mărimea de pe
        xs, ys = [q[0] * W for q in p], [q[1] * H for q in p]
        m = 40
        st, su = min(xs) - m, min(ys) - m
        w, h = (int(math.ceil(v / 4) * 4) for v in (max(xs) + m - st, max(ys) + m - su))   # ecran (la_marimea_ecranului)
        masca = Image.new('F', (w * k, h * k), 0.0)
        d = ImageDraw.Draw(masca)
        pts = [((a - st) * k, (b - su) * k) for a, b in zip(xs, ys)]
        d.line(pts + pts[:2], fill=0.95, width=7 * k, joint='curve')   # (și colțul de la început, rotunjit)
        a = gauss(np.asarray(masca, np.float32)[..., None], 5 * k)
        a = cv2.resize(a, (w, h), interpolation=cv2.INTER_AREA)[..., None]
        a = a + a * (1 - a)                                     # feMerge: estomparea de două ori, una peste alta
        if 'contur_lumina' in spec:                             # lumina care intră de pe margine, tot mai slabă, după forma lui
            pana, tarie = (float(v) for v in spec['contur_lumina'][0].split('|'))
            plin = Image.new('L', (w, h), 0)
            ImageDraw.Draw(plin).polygon([(q / k, r / k) for q, r in pts], fill=1)
            adanc = cv2.distanceTransform(np.asarray(plin, np.uint8), cv2.DIST_L2, 5)
            inauntru = tarie * np.exp(-(adanc / pana) ** 1.3) * (adanc > 0)
            a = np.maximum(a, cv2.GaussianBlur(inauntru.astype(np.float32), (0, 0), 2.5)[..., None])
        img = np.concatenate([np.broadcast_to(np.array(CONTUR, np.float32), a.shape[:2] + (3,)), a], -1)
        scrie('contur_' + lid, img, st, su, 1.0)

    def scrie_asezare():
        with open(os.path.join(iesire, 'asezare.txt'), 'w', encoding='utf-8', newline='\n') as f:
            f.write('# Scris de Tools/img/sat_imagini.py: <imagine>|<stânga>|<sus>|<scara> (pixeli de ecran la 1080)\n')
            f.write('\n'.join(asezare) + '\n')

    scrie_asezare()
    ferestre = spec.get('fereastra', [])
    if ferestre:
        piese = sorted(spec.get('piesa', []), key=lambda l: float(l.split('|')[3]) + (10 if l.split('|')[7:8] == ['deasupra'] else 0))
        harta = compune_noaptea(iesire, [l.split('|')[0] + '_noapte' for l in piese])
        for i, linie in enumerate(ferestre, 1):
            f = [float(v) for v in linie.split('|')[:4]]
            img, st, su = geam(harta, *f)
            scrie(f'fereastra_{i}', img, st, su, 2.0)
        scrie_asezare()


if __name__ == '__main__':
    main()
