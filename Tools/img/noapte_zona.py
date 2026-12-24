"""Noaptea unui loc văzut de aproape (1920×1080), făcută de model peste ziua noastră, devine noapte de-a Baumului și stă
exact peste zi. Pentru piesele de pe hartă e noapte_din_model.py; aici mai sunt cerul (care rămâne cum e), stelele și
lucrurile pe care modelul le-a adăugat de la el.

    python Tools/img/noapte_zona.py model.png noapte.png --zi zona.png --reteta zona_noapte.txt [--verifica v.jpg]

Ce face, în ordine: aduce noaptea la mărimea zilei și o așază exact peste ea; reface din zi locurile cerute; scoate
umbrele soarelui; mută culorile și lumina pământului (nu ale cerului) spre noaptea perechii din Actul 1; face
îndreptările locale; pune sclipirile; scrie cifrele. Cu --verifica scrie noaptea luminată de două ori, cu locurile din
rețetă trase cu verde: umbrele rămase se văd doar așa.

Rețeta: câte o opțiune pe rând, „cheie=valoare”; # = notă; o cheie se poate repeta. Punctele sunt în pixeli la
1920×1080; „+” leagă poligoane, „;” scoate din ele.
- pereche=<zi>|<noapte>      perechea din Actul 1 de la care se iau culorile, împărțirea luminii și cifrele;
- margine=N                  modelul lasă uneori o dungă la marginea imaginii: ultimii N pixeli se iau, întorși, dinăuntru;
- cer=<poligon>[|pană]       pe unde e cerul (poate trece peste acoperișuri și copaci): din poligon, cer e ce e albastru;
                             pană = pe câți pixeli se stinge poligonul în jos, peste dealuri (24);
- prag-cer=-0.62             cât de albastru trebuie să fie, ca logaritm din roșu/albastru (mai aproape de 0 = prinde și
                             ceața de la orizont);
- orizont=0.42               de unde în jos (ca parte din înălțime) se citesc culorile pământului, la noi și la pereche;
- cer-nou=<poligon>|dx,dy[|pană]     cer curat unde modelul a pus ce nu era: fondul se întinde din jur, stelele vin de
                             la distanța dx,dy;
- din-zi=<poligon>[|pană]    locul vine din ziua noastră, cu culorile pe care modelul le-a dat noaptea acelorași culori
                             de zi în restul imaginii: pentru ce a adăugat modelul de la el (un horn străin). Tonul se
                             potrivește cu ce e în jur, separat la lucrurile calde (paie, lemn) și la cele reci
                             (dealuri, piatră);
- animal=<poligon ziua>|<poligon noaptea>[|pană[|a:b c:d …]]    animalul din ziua noastră, pe locul lui de zi, cu lumina
                             și culorile pe care modelul le-a dat noaptea aceluiași animal, oriunde stă în imaginea lui:
                             pentru o noapte în care nu s-a mișcat încă (locul de sub el se ia cu din-zi=). Cu treptele a:b
                             lumina nu mai vine din model: ce are ziua lumina a (0–255) are noaptea lumina b, deci petele
                             blănii și luminile de pe spinare rămân cele de zi;
- trepte=<poligon>|a:b c:d …[|pană]    lumina unui loc, schimbată pe trepte (0–255, din lumina a în lumina b), cu desenul
                             și nuanța lui: un animal pe care modelul l-a făcut prea alb și prea neted;
- din-imagine=<fișier>|<poligon>|r,g,b|r,g,b|y1,y2[|pană[|prag]]    locul vine dintr-o altă generare a aceleiași imagini
                             (aceeași așezare), cu canalele înmulțite cu primele trei numere sus (la y1) și cu celelalte
                             jos (la y2); numai ce e mai albastru decât prag (-0.15) acolo: depărtările din spatele unor
                             copaci, fără copaci;
- clona=<poligon>|dx,dy[|pană], muta=<poligon>|x,y|K[|pană]      ca la noapte_din_model.py;
- umbra=, ca-lumina=, acopera=      umbrele soarelui, scoase; se scriu ca la umbra_zilei.py și se fac în ordinea lor;
- umbre-zi=<poligon>[|cat[|pană[|mărime[|culoare]]]]    toate umbrele din poligon deodată, fără să fie desenate: unde e umbră și unde
                             e soare se citește din imaginea de zi (la fel la milimetru), iar partea umbrită a nopții se
                             ridică atât cât îi lipsește față de cea luminată de lângă ea; cat = cât din drum (1), mărime =
                             cât de mare e cea mai mică umbră, în pixeli (3); culoare = cât se poate schimba și nuanța
                             (0.06); pentru dungile gardului pe pământ;
- neteda=<poligon>[@pană[,rest]]    lumină la fel peste tot; ton-ca=<A> ~ <B> nuanța lui B pusă pe A;
- lumina=, rb=               luminozitatea și roșu/albastru ale pământului de sub orizont (nescrise: ale perechii); cerul
                             rămâne neatins, deci cifrele imaginii întregi depind de cât cer are;
- tonuri=0.6, contrast=1     cât se apropie împărțirea luminii și contrastul mărunt de ale perechii (0–1);
- curba=u1:u2 u1:u2 …        unde ajunge fiecare treaptă de cald–rece (logaritmul lui roșu/albastru; 0 = gri, 0.5 = brun,
                             -0.7 = albastru-gri), în locul celei citite din pereche;
- curba-loc=<poligon>|u1:u2 u1:u2 …[|pană]    altă curbă într-un loc: blana unui animal, care își ține brunul noaptea, ca
                             vacile din Baum; iarba din poligon rămâne la curba ei;
- verde=1                    cât se apropie verdele de al perechii (0–1);
- genunchi=fin               luminile prea tari coboară cu desenul lor cu tot (firele unei coame, fibra unui stâlp); fără
                             el, ce trece mult peste luminile Baumului ajunge la o singură treaptă, ca o pată;
- nuanta=<poligon>|cald,verde[|pană], piatra=<poligon>|K[|pană], ridica=<poligon>|K[|pană], potoleste=<poligon>|V,
  sterge-culoare=<poligon>|K[|pană]   (K = cât din culoare rămâne), sclipiri=V, fara-sclipiri=<poligon>;
- fara-umbra=<poligon>[|cat[|mărime[|pană[|soare]]]]    la sfârșit, pe iarbă sau pe pământ: ce a mai rămas dintr-o umbră
                             de zi urcă la lumina și nuanța restului din poligon; ce e luminat, și o piatră albă din umbră,
                             nu se schimbă. cat = cât din drum (0.85), mărime = cât de mic e desenul care rămâne neatins (5),
                             pană = marginea, numai spre înăuntru (5): poligonul poate merge chiar pe conturul unui animal;
                             soare = cât coboară și o dungă de soare rămasă (0 = deloc);
- vopseste=<poligon>|cald,verde[|cat[|pană]]    toată culoarea din poligon adusă la una singură (lumina rămâne cum e): aurul
                             de pe un steag, pe care modelul l-a făcut pe jumătate verde;
- desen=, desen-fara=, desen-din=, desen-cat=     desenul mărunt al zilei, dat unei nopți pe care modelul a făcut-o moale;
                             se scriu ca la desen_din_zi.py, unde e și proba de claritate;
- toamna=<rețeta zilei>[|cat]    copacii din zare pe care toamna.py i-a făcut ruginii ziua (rândurile arbori și coroana din
                             rețeta aceea) pierd și noaptea din verde și din albastru, pe jumătate (0.5);
- estompeaza=<poligon>|raza[|lumină], urma=…     ca la termina_zona.py: prim-planul scos din focalizare ca ziua, urmele
                             de cizme din noroi;
- stele-doar=<poligon>       stelele rămân numai în poligon (nu pe dealuri, nu sub copaci);
- restul=<noapte.png>|<poligon>[|pană]    afară din poligon, imaginea e altă noapte gata făcută a aceluiași loc: două nopți
                             care se schimbă între ele la o oră diferă doar unde s-a mișcat ceva.
"""
import argparse
import os
import sys

import cv2
import numpy as np
from PIL import Image

sys.dont_write_bytecode = True                      # no __pycache__ beside the tools
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import desen_din_zi as dz  # noqa: E402
import masoara_baum as mb  # noqa: E402
import noapte_ca_baum as nb  # noqa: E402
import noapte_culori as nc  # noqa: E402
import noapte_din_model as nm  # noqa: E402
import termina_zona as tz  # noqa: E402
import toamna  # noqa: E402
import umbra_zilei as uz  # noqa: E402

GRI = np.float32([0.299, 0.587, 0.114])
W, H = 1920, 1080
MULTE = ('cer-nou', 'din-zi', 'animal', 'din-imagine', 'clona', 'muta', 'umbre-zi', 'neteda', 'ton-ca', 'curba-loc', 'nuanta', 'piatra', 'ridica', 'potoleste', 'trepte', 'sterge-culoare', 'vopseste',
         'fara-umbra', 'fara-sclipiri', 'estompeaza', 'urma', 'desen-fara', 'desen-din', 'desen-cat')


def reteta(cale):
    r = {k: [] for k in MULTE + ('umbre',)}
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if not linie or linie.startswith('#'):
                continue
            cheie, _, val = (t.strip() for t in linie.partition('='))
            if cheie in uz.CHEI:
                r['umbre'].append((cheie, val))
            elif cheie in MULTE:
                r[cheie].append(val)
            else:
                r[cheie] = val
    return r


def moale(text, pana):
    return cv2.GaussianBlur(nb.masca_poligoane(text, W, H).astype(np.float32), (0, 0), max(pana, 0.3))


def peste_zi(no, zi):
    """The model's night on the day: an affine fit on the edges of both; left alone when it already sits there."""
    def muchii(c):
        g = cv2.GaussianBlur(np.log(c @ GRI + 0.03).astype(np.float32), (0, 0), 1.0)
        return np.minimum(np.hypot(cv2.Sobel(g, cv2.CV_32F, 1, 0), cv2.Sobel(g, cv2.CV_32F, 0, 1)), 1.2)

    cc, M = cv2.findTransformECC(muchii(zi), muchii(no), np.float32([[1, 0, 0], [0, 1, 0]]), cv2.MOTION_AFFINE,
                                 (cv2.TERM_CRITERIA_EPS | cv2.TERM_CRITERIA_COUNT, 300, 1e-7), None, 5)
    colt = np.float32([[0, 0, 1], [W, 0, 1], [0, H, 1], [W, H, 1]])
    mutare = np.abs(colt @ M.T - colt[:, :2]).max()
    if mutare > 0.35:
        no = cv2.warpAffine(no, M, (W, H), flags=cv2.INTER_CUBIC | cv2.WARP_INVERSE_MAP, borderMode=cv2.BORDER_REPLICATE)
    print(f'potrivire peste zi: {cc:.3f}; cel mult {mutare:.2f} px' + (', îndreptată' if mutare > 0.35 else ''))
    return np.clip(no, 0, 1)


def tabelul(zi, no, v):
    """Day colour -> night colour, read from our own picture (noapte_culori.py reads it from a pair of files)."""
    n = nc.N
    t = nc.trasaturi(zi, 0.8)[v]
    i = (t + 0.5).astype(int)
    plat = (i[:, 0] * n + i[:, 1]) * n + i[:, 2]
    suma = np.stack([np.bincount(plat, weights=no[..., c][v], minlength=n ** 3).reshape(n, n, n) for c in range(3)], -1)
    cate = np.bincount(plat, minlength=n ** 3).reshape(n, n, n).astype(float)
    tabel, plin = np.zeros((n, n, n, 3)), np.zeros((n, n, n))
    for sigma in (0.7, 1.4, 2.8, 5.6, 11.0):
        s = np.stack([nc.netezit(suma[..., c], sigma) for c in range(3)], -1)
        k = nc.netezit(cate, sigma)
        w = (1 - plin) * np.clip(k / 6.0, 0, 1)
        tabel += w[..., None] * s / np.maximum(k, 1e-9)[..., None]
        plin += w
    return (tabel / np.maximum(plin, 1e-9)[..., None]).astype(np.float32)


def cerul(rgb, poligon, prag):
    """How much each point is sky (0..1): inside the polygon and as blue as the night sky; a star is sky too."""
    if poligon is None:
        return np.zeros((H, W), np.float32)
    text, _, pana = poligon.partition('|')
    m = cv2.GaussianBlur(nb.masca_poligoane(text, W, H).astype(np.float32), (0, 0), float(pana or 24),
                         borderType=cv2.BORDER_REPLICATE)
    m = np.clip(m * 2, 0, 1)                                    # full inside, fading outwards
    mic = np.dstack([cv2.medianBlur((rgb[..., i] * 255 + 0.5).astype(np.uint8), 5) for i in range(3)]).astype(np.float32) / 255
    u = nm.axe(cv2.GaussianBlur(mic, (0, 0), 0.8))[0]
    return cv2.GaussianBlur((np.clip((prag - u) / 0.12, 0, 1) * m).astype(np.float32), (0, 0), 0.7)


def intins(val, bun, scari):
    """Values known only where `bun`, spread over the whole picture: near first, farther only where nothing is near."""
    plin, greu = np.zeros_like(val), np.zeros((H, W), np.float32)
    for sx, sy in scari:
        w = cv2.GaussianBlur(bun, (0, 0), sigmaX=sx, sigmaY=sy)
        v = cv2.GaussianBlur(val * bun[..., None], (0, 0), sigmaX=sx, sigmaY=sy) / np.maximum(w, 1e-4)[..., None]
        cat = np.clip(w / 0.08, 0, 1) * (1 - greu)
        plin += v * cat[..., None]
        greu += cat
    return plin / np.maximum(greu, 1e-4)[..., None]


def cer_nou(rgb, text):
    """Clean sky where the model painted something else: the wide tone is spread in from the sky around the place, row by
    row (it changes with the height), the stars are those found dx,dy away. Round the place only the tone is moved."""
    b = [t.strip() for t in text.split('|')]
    m = nb.masca_poligoane(b[0], W, H)
    dx, dy = (int(v) for v in b[1].split(','))
    pana = float(b[2]) if len(b) > 2 else 2.0
    fond = np.dstack([cv2.medianBlur((np.clip(rgb[..., i], 0, 1) * 255 + 0.5).astype(np.uint8), 15) for i in range(3)])
    fond = cv2.GaussianBlur(fond.astype(np.float32) / 255, (0, 0), 2)
    larg = cv2.dilate(m.astype(np.uint8), nb.disc(6))
    albastru = cv2.erode((nm.axe(fond)[0] < -0.75).astype(np.uint8), nb.disc(9))
    bun = ((larg == 0) & (albastru > 0)).astype(np.float32)
    departe_ = ((cv2.dilate(m.astype(np.uint8), nb.disc(26)) == 0) & (albastru > 0)).astype(np.float32)
    plin = intins(fond, departe_, ((25, 3), (60, 4), (140, 6), (300, 12)))
    plin = cv2.GaussianBlur(plin, (0, 0), sigmaX=14, sigmaY=3)
    d = np.float32([[1, 0, -dx], [0, 1, -dy]])
    curat = cv2.warpAffine(bun, d, (W, H), flags=cv2.INTER_NEAREST)       # the place the stars come from is sky too
    adus = cv2.warpAffine(rgb - fond, d, (W, H), borderMode=cv2.BORDER_REFLECT) * \
        cv2.GaussianBlur(cv2.erode(curat, nb.disc(4)), (0, 0), 1.5)[..., None]
    dist = cv2.distanceTransform((~m).astype(np.uint8), cv2.DIST_L2, 5)
    t = np.clip(1 - dist / 60, 0, 1)
    t = (t * t * (3 - 2 * t) * cv2.GaussianBlur(albastru.astype(np.float32), (0, 0), 3))[..., None]
    rgb = rgb + (plin - fond) * t                                   # the tone round it, where a halo was
    p = cv2.GaussianBlur(m.astype(np.float32), (0, 0), pana)[..., None]
    return np.clip(rgb * (1 - p) + (plin + adus) * p, 0, 1).astype(np.float32), m


def din_zi(rgb, zi, nou, m, afara, pana):
    """A place taken from the day in the night's colours, and brought to the tone of what lies round it: the warm things
    (straw, wood) to the warm ones beside, the cold ones (hills, stone, sky) to the cold ones."""
    u = nm.axe(cv2.GaussianBlur(zi, (0, 0), 1.0))[0]
    cald = np.clip((u - 0.25) / 0.2, 0, 1)
    dif = np.log(np.maximum(rgb, 2 / 255.0)) - np.log(np.maximum(nou, 2 / 255.0))
    muta = np.zeros_like(rgb)
    for g in (cald, 1 - cald):
        ales = (afara & (g > 0.9)).astype(np.float32)
        muta += intins(dif, ales, ((18, 6), (45, 12), (110, 30), (300, 90))) * g[..., None]
    loc = np.clip(nou * np.exp(np.clip(cv2.GaussianBlur(muta, (0, 0), 2.0), -0.9, 0.9)), 0, 1)
    culori = []                                                     # a colour read from too few points: single stray dots
    for ax in nm.axe(loc.astype(np.float32)):
        med = cv2.medianBlur(ax.astype(np.float32), 5)
        culori.append(np.where(np.abs(ax - med) > 0.25, med, ax))
    loc = nm.din_axe(*culori, loc @ GRI)
    p = cv2.GaussianBlur(m.astype(np.float32), (0, 0), pana)[..., None]
    return (rgb * (1 - p) + loc * p).astype(np.float32)


def dupa_lumina(val, lum, m):
    """The middle value at each level of light, over the points of the mask."""
    v, l = val[m], lum[m]
    trepte = np.quantile(l, np.linspace(0, 1, 13))
    la = 0.5 * (trepte[1:] + trepte[:-1]) + np.arange(12) * 1e-5
    y = np.float32([np.median(v[(l >= x) & (l <= z)]) for x, z in zip(trepte[:-1], trepte[1:])])
    return la, np.convolve(np.pad(y, 1, 'edge'), [0.25, 0.5, 0.25], 'valid')


def pe_trepte(lum, text):
    """The light `lum` (0..1) taken through the steps "a:b c:d ..." (0-255), as logarithms; outside them, by the last
    step's own share."""
    a, b = np.log(np.float32([[float(v) for v in t.split(':')] for t in text.split()]).T / 255)
    l = np.log(np.maximum(lum, 2 / 255.0))
    return np.where(l < a[0], b[0] + (l - a[0]), np.where(l > a[-1], b[-1] + 0.5 * (l - a[-1]), np.interp(l, a, b)))


def animal(rgb, zi, model, text):
    """An animal of our day kept where it stands by day, with the light the model gave the same animal at night: the same
    share of dark and light (quantiles, on a bounded slope), at each level of light the night's tint (a pale mane is
    greyer than the coat), and less than half of what sets a spot apart by day from the others of its light."""
    b = [t.strip() for t in text.split('|')]
    mz, mn = nb.masca_poligoane(b[0], W, H), nb.masca_poligoane(b[1], W, H)
    lz, ln = np.log(np.maximum(zi @ GRI, 4 / 255.0)), np.log(np.maximum(model @ GRI, 4 / 255.0))
    q = np.linspace(0.03, 0.97, 24)
    a, c = np.quantile(lz[mz], q), np.quantile(ln[mn], q)
    a = np.maximum.accumulate(a + np.arange(24) * 1e-4)
    s = np.clip(np.diff(c) / np.maximum(np.diff(a), 1e-3), 0.35, 1.3) * np.diff(a)
    c2 = np.r_[0, np.cumsum(s)]
    c2 += np.median(c) - np.median(c2)
    llum = np.where(lz < a[0], c2[0] + 0.7 * (lz - a[0]), np.where(lz > a[-1], c2[-1] + 0.4 * (lz - a[-1]), np.interp(lz, a, c2)))
    if len(b) > 3:
        llum = pe_trepte(zi @ GRI, b[3])
    ax_z, ax_n = nm.axe(cv2.GaussianBlur(zi, (0, 0), 1.0)), nm.axe(cv2.GaussianBlur(model, (0, 0), 1.0))
    culori = []
    for vz, vn in zip(ax_z, ax_n):
        rest = vz - np.interp(lz, *dupa_lumina(vz, lz, mz))
        culori.append(np.clip(np.interp(llum, *dupa_lumina(vn, ln, mn)) + 0.4 * rest, *np.quantile(vn[mn], (0.04, 0.96))))
    # the day's picture has a light edge around things: at night the ground beside the animal is as light as a little farther
    mare = cv2.dilate(mz.astype(np.uint8), np.ones((7, 7), np.uint8)) > 0
    afara = (~mare).astype(np.float32)
    lum = rgb @ GRI
    jur = cv2.GaussianBlur(lum * afara, (0, 0), 5) / np.maximum(cv2.GaussianBlur(afara, (0, 0), 5), 1e-3)
    inel = cv2.GaussianBlur((mare & (jur > 0)).astype(np.float32), (0, 0), 1.0)
    k = np.where(lum > 1.15 * jur, 1.15 * jur / np.maximum(lum, 1e-4), 1.0)
    rgb = rgb * (1 + (k - 1) * inel)[..., None]
    p = moale(b[0], float(b[2]) if len(b) > 2 else 0.8)[..., None]
    return np.clip(rgb * (1 - p) + nm.din_axe(*culori, np.exp(llum)) * p, 0, 1).astype(np.float32), mz


def din_imagine(rgb, text):
    """A place taken from another picture of the same place: only what is blue there (the far land behind the trees), its
    channels multiplied by one set of numbers at the top and by another at the bottom, evenly from one to the other."""
    b = [t.strip() for t in text.split('|')]
    im = Image.open(b[0]).convert('RGB')
    alta = np.float32(im.resize((W, H), Image.LANCZOS) if im.size != (W, H) else im) / 255
    sus, jos = (np.float32([float(v) for v in t.split(',')]) for t in b[2:4])
    y1, y2 = (float(v) for v in b[4].split(','))
    t = np.clip((np.arange(H, dtype=np.float32) - y1) / (y2 - y1), 0, 1)
    t = (t * t * (3 - 2 * t))[:, None, None]
    prag = float(b[6]) if len(b) > 6 else -0.15
    u = nm.axe(cv2.GaussianBlur(alta, (0, 0), 0.7))[0]
    m = nb.masca_poligoane(b[1], W, H)
    p = cv2.GaussianBlur(m.astype(np.float32), (0, 0), float(b[5]) if len(b) > 5 else 2.0)
    p = (p * np.clip((prag - u) / 0.25, 0, 1))[..., None]
    return (rgb * (1 - p) + np.clip(alta * np.exp(np.log(sus) * (1 - t) + np.log(jos) * t), 0, 1) * p).astype(np.float32), m


def umbre_zi(rgb, zi, text):
    """All the day's cast shadows of a place lifted from its night. The day tells sun from shade (by light and by warmth
    together, on a slightly blurred picture); the night's shaded side rises by what it lacks against the lit side near
    it, colour by colour."""
    b = [t.strip() for t in text.split('|')]
    m = nb.masca_poligoane(b[0], W, H)
    cat = float(b[1]) if len(b) > 1 else 1.0
    pana = float(b[2]) if len(b) > 2 else 2.0
    marime = float(b[3]) if len(b) > 3 else 3.0
    culoare = float(b[4]) if len(b) > 4 else 0.06
    p = m.astype(np.float32)
    lz = np.log(np.maximum(zi, 3 / 255.0)).astype(np.float32)
    lz = cv2.GaussianBlur(lz * p[..., None], (0, 0), marime) / np.maximum(cv2.GaussianBlur(p, (0, 0), marime), 1e-3)[..., None]
    x = lz[m]
    t = x @ GRI > np.median(x @ GRI)
    for _ in range(25):                                             # two heaps, sun and shade, told apart by all the colours
        ma, mu = x[t].mean(0), x[~t].mean(0)
        cov = (np.cov(x[t].T) + np.cov(x[~t].T)) / 2 + np.eye(3) * 2e-3
        pond = np.linalg.solve(cov, ma - mu)
        nou = (x - (ma + mu) / 2) @ pond > 0
        if (nou == t).all():
            break
        t = nou
    d = float((ma - mu) @ pond)
    umbra = np.clip(0.5 - ((lz - (ma + mu) / 2) @ pond) / d / 0.9, 0, 1).astype(np.float32)
    umbra = umbra * umbra * (3 - 2 * umbra)
    ln = np.log(np.maximum(rgb, 1 / 255.0)).astype(np.float32)

    def larg(w):
        out = np.zeros_like(ln), np.zeros((H, W), np.float32)
        plin, greu = out
        for sigma in (24, 60, 150):
            k = cv2.GaussianBlur(w, (0, 0), sigma)
            v = cv2.GaussianBlur(ln * w[..., None], (0, 0), sigma) / np.maximum(k, 1e-5)[..., None]
            c = np.clip(k / 0.06, 0, 1) * (1 - greu)
            plin += v * c[..., None]
            greu += c
        return plin / np.maximum(greu, 1e-4)[..., None]

    castig = larg(p * np.clip(1 - 2.5 * umbra, 0, 1)) - larg(p * np.clip(2.5 * umbra - 1.5, 0, 1))
    alb = np.clip(castig @ GRI, 0, 1.6)[..., None]
    castig = alb + np.clip(castig - alb, -culoare, culoare) * np.clip(alb / 0.3, 0, 1)       # mostly light, little colour
    q = cv2.GaussianBlur(p, (0, 0), max(pana, 0.3))
    out = np.exp(ln + castig * (umbra * q * cat)[..., None])
    print(f'umbrele zilei: ziua ×{np.exp(float((ma - mu) @ GRI)):.2f}, noaptea ×{np.exp(float((castig[m & (umbra > 0.7)] @ GRI).mean())):.2f}'
          f' înainte; umbră pe {100 * float((umbra[m] > 0.5).mean()):.0f}% din loc')
    return np.clip(out, 0, 1).astype(np.float32), m


def fara_umbra(rgb, text):
    """What a day shadow left on the grass of a finished night: the broad light (and tint) of the darker patches rises to
    that of the rest of the polygon. The blades keep their drawing, the lit part stays, nothing spills past the outline."""
    b = [t.strip() for t in text.split('|')]
    m = nb.masca_poligoane(b[0], W, H)
    cat = float(b[1]) if len(b) > 1 else 0.85
    marime = float(b[2]) if len(b) > 2 else 5.0
    pana = float(b[3]) if len(b) > 3 else 5.0
    p = m.astype(np.float32)
    ln = np.log(np.maximum(rgb, 2 / 255.0)).astype(np.float32)
    jos = cv2.GaussianBlur(ln * p[..., None], (0, 0), marime) / np.maximum(cv2.GaussianBlur(p, (0, 0), marime), 1e-3)[..., None]
    lum = jos @ GRI
    luminat = m & (lum >= np.quantile(lum[m], 0.5))
    tinta = np.median(jos[luminat], 0)
    treapta = float(np.quantile(lum[m], 0.6))
    lipsa = np.clip(treapta - lum, 0, 0.9)
    nuanta = np.clip((tinta - float(tinta @ GRI)) - (jos - lum[..., None]), -0.15, 0.15) * np.clip(lipsa / 0.2, 0, 1)[..., None]
    q = np.clip(cv2.distanceTransform(m.astype(np.uint8), cv2.DIST_L2, 5) / max(pana, 0.5), 0, 1)
    varfuri = cv2.GaussianBlur((ln @ GRI).astype(np.float32), (0, 0), 0.8) - treapta        # a pale stone, a flower: already light enough
    q = q * np.clip(1 - (varfuri - 0.15) / 0.45, 0, 1)
    soare = float(b[4]) if len(b) > 4 else 0.0
    if soare:                                                       # a strip of the day's sun left between two shades goes down
        peste = np.clip(lum - treapta - 0.05, 0, 0.9) * soare
        inapoi = np.clip((tinta - float(tinta @ GRI)) - (jos - lum[..., None]), -0.25, 0.25) * np.clip(peste / 0.15, 0, 1)[..., None]
        r = np.clip(cv2.distanceTransform(m.astype(np.uint8), cv2.DIST_L2, 5) / max(pana, 0.5), 0, 1)[..., None]
        rgb = rgb * np.exp((inapoi - peste[..., None]) * r)
    print(f'ce a rămas din umbră: cel mult ×{np.exp(float(np.quantile(lipsa[m], 0.98))):.2f}'
          f' sub restul locului, pe {100 * float((lipsa[m] > 0.2).mean()):.0f}% din el')
    return np.clip(rgb * np.exp((lipsa[..., None] + nuanta) * (cat * q)[..., None]), 0, 1).astype(np.float32), m


def fara_stele(rgb, unde):
    """The stars painted where they cannot be (over a hill, among branches) go: small bright points on a dark place."""
    lum = rgb @ GRI
    jos = cv2.morphologyEx(lum, cv2.MORPH_OPEN, nb.disc(3))
    t = np.clip((lum - jos - 0.03) / 0.04, 0, 1) * unde
    t = cv2.GaussianBlur(cv2.dilate(t.astype(np.float32), nb.disc(2)), (0, 0), 0.8)[..., None]
    curat = np.dstack([cv2.medianBlur((rgb[..., i] * 255 + 0.5).astype(np.uint8), 11) for i in range(3)]) / 255.0
    return (rgb * (1 - t) + curat.astype(np.float32) * t).astype(np.float32)


def curba(x, puncte):
    a = np.float32([[float(v) for v in p.split(':')] for p in puncte.split()])
    y = np.interp(x, a[:, 0], a[:, 1])
    return np.where(x < a[0, 0], x + a[0, 1] - a[0, 0], np.where(x > a[-1, 0], a[-1, 1] + 0.6 * (x - a[-1, 0]), y))


def genunchi_fin(rgb, unde, de_la, varf):
    """nb.genunchi with the drawing kept: the bend is read on the softened picture (its edges held), so a mane or the light
    side of a post comes down whole, with its hairs and its grain, and does not end in one flat step."""
    mx = rgb.max(-1)
    x = np.log(mx + 0.01).astype(np.float32)
    larg = cv2.bilateralFilter(x, -1, 0.5, 6)
    baza = np.maximum(np.exp(larg) - 0.01, 1e-4)
    f = np.where(baza > de_la, (de_la + (varf - de_la) * np.tanh((baza - de_la) / (varf - de_la))) / baza, 1.0)
    t = np.clip((baza - de_la) / (varf - de_la), 0, 1)
    f = np.where(unde, f * np.exp(-0.35 * t * (x - larg)), 1.0)     # the drawing itself a little calmer up there
    return nb.genunchi(rgb * f[..., None], unde, varf, varf + 0.12)


def ca_perechea(x, lum, m, xp, lp, mp, cat):
    """One axis of colour moved so that its quantiles are the pair's; the slope is held, so the grain does not grow."""
    q = (0.05, 0.25, 0.5, 0.75, 0.95)
    a, b = nm.cuantile(x[m], lum[m], q), nm.cuantile(xp[mp], lp[mp], q)
    s = np.clip(np.diff(b) / np.maximum(np.diff(a), 1e-3), 0.3, 1.25)
    y = b[2] + np.r_[-(s[1] * (a[2] - a[1]) + s[0] * (a[1] - a[0])), -s[1] * (a[2] - a[1]), 0, s[2] * (a[3] - a[2]),
                     s[2] * (a[3] - a[2]) + s[3] * (a[4] - a[3])]
    nou = np.where(x < a[0], y[0] + 0.8 * (x - a[0]), np.where(x > a[4], y[4] + 0.6 * (x - a[4]), np.interp(x, a, y)))
    return (x + (nou - x) * cat).astype(np.float32)


def spre_cifre(rgb, pamant, m, lumina, rb):
    """The land below the horizon (m) reaches the light and the red/blue asked for; all the land moves with it, the
    sky stays, and the green keeps its place between the two."""
    p = pamant[..., None]
    for _ in range(12):
        v = float(rgb.max(-1)[m].mean())
        q = float(rgb[..., 0][m].mean() / max(rgb[..., 2][m].mean(), 1e-6))
        cl, cr = np.clip(lumina / max(v, 1e-6), 0.8, 1.25), np.clip((rb / max(q, 1e-6)) ** 0.5, 0.85, 1.18)
        rgb = np.clip(rgb * (1 - p) + rgb * np.float32([cr, 1.0, 1 / cr]) * cl * p, 0, 1)
        if abs(cl - 1) < 2e-3 and abs(cr - 1) < 2e-3:
            break
    return rgb.astype(np.float32)


def main():
    ap = argparse.ArgumentParser(description='Noaptea unui loc văzut de aproape, din model, adusă la nopțile Baumului.')
    ap.add_argument('model')
    ap.add_argument('iesire')
    ap.add_argument('--zi', required=True)
    ap.add_argument('--reteta', required=True)
    ap.add_argument('--verifica')
    a = ap.parse_args()
    r = reteta(a.reteta)
    zi = nb.incarca(a.zi)[..., :3]
    im = Image.open(a.model).convert('RGB')
    rgb = np.float32(im.resize((W, H), Image.LANCZOS) if im.size != (W, H) else im) / 255
    if zi.shape[:2] != (H, W):
        raise SystemExit('ziua trebuie să fie 1920×1080')
    tot = np.ones((H, W), bool)
    pz, pn = nb.perechea(*[t.strip() for t in r['pereche'].split('|')])
    pn = pn[..., :3]
    pl = pn @ GRI
    oriz = float(r.get('orizont', 0.42))
    vp = np.zeros(pl.shape, bool)
    vp[int(oriz * pl.shape[0]):] = True                             # the pair's land
    lumina = float(r.get('lumina', pn.max(-1)[vp].mean()))
    rb = float(r.get('rb', pn[..., 0][vp].mean() / max(float(pn[..., 2][vp].mean()), 1e-6)))

    rgb = peste_zi(rgb, zi)
    n = int(r.get('margine', 0))
    if n:
        rgb = cv2.copyMakeBorder(rgb[n:H - n, n:W - n], n, n, n, n, cv2.BORDER_REFLECT_101)
    regiuni = []
    for t in r['cer-nou']:
        rgb, m = cer_nou(rgb, t)
        regiuni.append(m)
    for t in r['clona']:
        rgb = nm.clona(rgb, t, W, H)
        regiuni.append(nb.masca_poligoane(t.split('|')[0], W, H))
    for t in r['din-imagine']:
        rgb, m = din_imagine(rgb, t)
        regiuni.append(m)
    model = rgb.copy()
    if r['din-zi']:
        m = [nb.masca_poligoane(t.split('|')[0], W, H) for t in r['din-zi']]
        bun = tot.copy()
        for q in m:
            bun &= ~cv2.dilate(q.astype(np.uint8), nb.disc(6)).astype(bool)
        tab = tabelul(zi, rgb, bun)
        nou = nc.aplica(tab, nc.trasaturi(zi, 0.0))
        for t, q in zip(r['din-zi'], m):
            rgb = din_zi(rgb, zi, nou, q, bun, float(t.split('|')[1]) if '|' in t else 1.0)
            regiuni.append(q)
    for t in r['muta']:
        rgb = nm.muta(rgb, model, t, W, H)
    rgb = uz.aplica(rgb, r['umbre'], W, H, tot, 1.0, print, zi)
    regiuni += [nb.masca_poligoane(val.split('|')[0].split('~')[0], W, H) for _, val in r['umbre']]
    for t in r['umbre-zi']:
        rgb, m = umbre_zi(rgb, zi, t)
        regiuni.append(m)
    for t in r['neteda']:
        rgb, m = nm.netezita(rgb, t, W, H, 1.0, tot)
        regiuni.append(m)
    for t in r['ton-ca']:
        ta, tb = t.split('~')
        ma, mb_ = nb.masca_poligoane(ta, W, H), nb.masca_poligoane(tb, W, H)
        lum = np.maximum(rgb @ GRI, 1e-4)
        u, g = nm.axe(cv2.GaussianBlur(rgb, (0, 0), 2.0))
        uu, gg = nm.axe(rgb)
        p = cv2.GaussianBlur(ma.astype(np.float32), (0, 0), 1.5)
        rgb = nm.din_axe(uu + (np.median(u[mb_]) - cv2.GaussianBlur(u, (0, 0), 8)) * p,
                         gg + (np.median(g[mb_]) - cv2.GaussianBlur(g, (0, 0), 8)) * p, lum)

    for t in r['animal']:                                           # after the shadows: they lie on the ground, not on it
        rgb, m = animal(rgb, zi, model, t)
        regiuni.append(m)

    # ---- the land towards the pair's night; the sky is already right
    cer = cerul(rgb, r.get('cer'), float(r.get('prag-cer', -0.62)))
    if 'stele-doar' in r:
        rgb = fara_stele(rgb, ~nb.masca_poligoane(r['stele-doar'], W, H) & nb.masca_poligoane(r['cer'].partition('|')[0], W, H))
    pamant = 1 - cer
    cerul_lui = rgb.copy()
    v = np.zeros((H, W), bool)
    v[int(oriz * H):] = True
    v &= cer < 0.2
    lum, plum = np.maximum(rgb @ GRI, 1e-4), np.maximum(pl, 1e-4)
    (u, g), (us, gs) = nm.axe(rgb), nm.axe(cv2.GaussianBlur(rgb, (0, 0), 0.8))
    up, gp = nm.axe(cv2.GaussianBlur(pn, (0, 0), 0.8))
    m, mp = v & (lum > 10 / 255.0), vp & (pl > 10 / 255.0)
    # the map is read on the softened picture and moves the sharp one by as much: the grain is not coloured
    un = curba(us, r['curba']) if 'curba' in r else ca_perechea(us, lum, m, up, plum, mp, 1.0)
    # what is orange or brown loses its green along with its red (else a fallen leaf turns yellow-green); grass keeps it
    portocaliu = np.clip((0.62 - gs / np.maximum(us, 0.05)) / 0.28, 0, 1) * np.clip((us - 0.15) / 0.25, 0, 1)
    gs2 = gs * (1 + (np.clip(un / np.maximum(us, 0.05), 0.12, 1) - 1) * portocaliu)
    gn = ca_perechea(gs2, lum, m, gp, plum, mp, float(r.get('verde', 1.0)))
    for t in r['curba-loc']:
        b = t.split('|')
        p = moale(b[0], float(b[2]) if len(b) > 2 else 1.5) * np.clip((0.08 - gs) / 0.1, 0, 1)      # not the grass round it
        un = un * (1 - p) + curba(us, b[1]) * p
        gn = gn * (1 - p) + (0.25 * gs + 0.04) * p
    rgb = nm.din_axe(un + 0.6 * (u - us), gn + 0.6 * (g - gs), lum)
    rgb = nb.ca_tonurile(rgb, pamant > 0.5, v, pl[vp], float(r.get('tonuri', 0.6)))
    rgb, marire = nb.cu_contrastul(rgb, pamant > 0.5, v, pl, vp, float(r.get('contrast', 1.0)), 1.0)
    de_la = min(float(np.quantile(pl[vp], 0.995)), 0.46)
    rgb = (genunchi_fin if r.get('genunchi') == 'fin' else nb.genunchi)(rgb, pamant > 0.5, de_la, 0.60)
    rgb = cerul_lui * cer[..., None] + rgb * pamant[..., None]
    for t in r['nuanta']:
        rgb = nc.nuanta_mutata(rgb, t, W, H, 1.0)
    rgb = spre_cifre(rgb, pamant, v, lumina, rb)
    rgb = nb.fara_rosu_in_negru(rgb, tot)
    for t in r['piatra']:
        b = t.split('|')
        rgb = nm.piatra(rgb, moale(b[0], float(b[2]) if len(b) > 2 else 1.5), float(b[1]))
    for t in r['sterge-culoare']:
        b = t.split('|')
        m = moale(b[0], float(b[2]) if len(b) > 2 else 2.0)[..., None] * (1 - float(b[1]))
        u, g = nm.axe(rgb)
        gri = nm.din_axe(np.full_like(u, -0.45), np.zeros_like(g), np.maximum(rgb @ GRI, 1e-4))     # the night's own grey
        rgb = rgb * (1 - m) + gri * m
    for t in r['vopseste']:
        b = t.split('|')
        m = moale(b[0], float(b[3]) if len(b) > 3 else 0.8)[..., None] * (float(b[2]) if len(b) > 2 else 1.0)
        uc, vc = (float(v) for v in b[1].split(','))
        lum = np.maximum(rgb @ GRI, 1e-4)
        rgb = rgb * (1 - m) + nm.din_axe(np.full_like(lum, uc), np.full_like(lum, vc), lum) * m
    for t in r['ridica']:
        rgb = nc.ridica(rgb, t, W, H, 1.0)
    for t in r['potoleste']:
        rgb = nc.potoleste(rgb, t, W, H)
    for t in r['trepte']:
        b = t.split('|')
        m = moale(b[0], float(b[2]) if len(b) > 2 else 0.8)
        lum = np.maximum(rgb @ GRI, 2 / 255.0)
        rgb = rgb * np.exp((pe_trepte(lum, b[1]) - np.log(lum)) * m)[..., None]
    for t in r['fara-umbra']:
        rgb, m = fara_umbra(rgb, t)
        regiuni.append(m)
    if 'toamna' in r:
        b = [t.strip() for t in r['toamna'].split('|')]
        rgb = toamna.noaptea(rgb.astype(np.float32), zi, toamna.lista(b[0]), float(b[1]) if len(b) > 1 else 0.5)
    if 'desen' in r:
        rgb = dz.din_reteta(rgb.astype(np.float32), zi, r, cer)
    sters = np.zeros((H, W), bool)
    for t in r['urma']:
        rgb, m = tz.urma(rgb, [v.strip() for v in t.split('|')], (1.0, 1.0), W, H)
        regiuni.append(m > 0.5)
        sters |= cv2.dilate((m > 0.3).astype(np.uint8), nb.disc(8)).astype(bool)        # no glints drawn round the prints
    for t in r['estompeaza']:
        b = t.split('|')
        m = nb.masca_poligoane(b[0], W, H)
        rgb, _ = tz.estompeaza(rgb, m.astype(np.float32), float(b[1]), float(b[2]) if len(b) > 2 else 1.0)
        rgb = rgb.astype(np.float32)
        sters |= m
    if 'sclipiri' in r:
        fara = nb.masca_poligoane(' + '.join(r['fara-sclipiri']), W, H) if r['fara-sclipiri'] else np.zeros((H, W), bool)
        fara |= sters
        rgb = nc.sclipiri(rgb, tot, float(r['sclipiri']), 1.0, fara | (cer > 0.3))
    rgb = np.clip(rgb, 0, 1)
    if 'restul' in r:
        b = [t.strip() for t in r['restul'].split('|')]
        p = moale(b[1], float(b[2]) if len(b) > 2 else 4.0)[..., None]
        p[p < 0.004] = 0
        rgb = nb.incarca(b[0])[..., :3] * (1 - p) + rgb * p
    Image.fromarray((rgb * 255 + 0.5).astype(np.uint8)).save(a.iesire, optimize=True)
    if a.verifica:
        z = (np.clip(rgb * 2.0, 0, 1) * 255).astype(np.uint8)
        for m in regiuni:
            z[cv2.morphologyEx(m.astype(np.uint8), cv2.MORPH_GRADIENT, np.ones((3, 3), np.uint8)) > 0] = (0, 255, 0)
        Image.fromarray(z).save(a.verifica, quality=92)
    print(f'contrastul mărunt ×{marire:.2f}; verde sau brun {nc.natura(rgb, tot):.1f}% (perechea: '
          f'{nc.natura(pn, np.ones(pl.shape, bool)):.1f}%); cele mai luminoase 0,1%: '
          f'{float(np.quantile(rgb @ GRI, 0.999)) * 255:.0f}/255 (perechea: {float(np.quantile(pl, 0.999)) * 255:.0f})')
    mb.arata(a.iesire, mb.masoara(a.iesire, 'noapte'), 'noapte')


if __name__ == '__main__':
    main()
