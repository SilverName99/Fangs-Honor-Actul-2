"""Editorul satului: o pagină (un singur fișier .html, cu imaginile înăuntru) în care autorul așază personajele unei
vederi (Miriam la oală, Agnes la tejghea...), desenează unde umblă găinile și porumbeii și pe unde se plimbă oamenii.
Ce face se salvează ca „<vedere>.aranjare.txt”, lângă specificația vederii (Surse/Baum/): sat_imagini.py și
SatBuilder.cs îl citesc peste ea. Pe o hartă, piesele caselor sunt puse peste harta goală, ca în joc.

    python Tools/img/sat_editor.py Surse/Baum/harta.txt _teste/editor/harta.html

În pagină (ca editorul de contururi al personajelor din oase, Tools/rig/rig_editor.html):
- rotița mărește imaginea, clic dreapta ținut (sau Spațiu + trage) o mută, Ctrl+Z anulează;
- la contururile găinilor și porumbeilor și la drumuri: punctele se trag, un clic pe o linie adaugă un punct, clic
  dreapta pe un punct îl șterge; „+ găini”, „+ porumbei” și „+ drum nou” (clic după clic, dublu-clic sau Enter termină);
- fiecare contur are câte găini sau porumbei sunt și cât de mari; fiecare drum, câți oameni merg pe el deodată;
- doi săteni de probă („aproape” și „departe”) arată cât de mari sunt oamenii jos și sus; „plimbă-i” îi trimite pe drumuri;
- un personaj se trage cu mouse-ul; Shift + rotița (sau + și -) îl mărește; săgețile îl mută câte un pixel;
- „Salvează” scrie fișierul (Chrome și Edge întreabă unde: în Surse/Baum; celelalte îl pun în Downloads).

Pagina conține imaginile, deci ține-o doar pe PC (în _teste/).
"""
import base64
import io
import json
import os
import sys

from PIL import Image

W, H = 1920, 1080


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


def date_url(img, fel='PNG', calitate=88):
    b = io.BytesIO()
    img.save(b, fel, quality=calitate) if fel == 'JPEG' else img.save(b, fel, optimize=True)
    return f'data:image/{fel.lower()};base64,' + base64.b64encode(b.getvalue()).decode('ascii')


def main():
    spec_cale, iesire = sys.argv[1], sys.argv[2]
    radacina = os.getcwd()
    spec = citeste(spec_cale)
    vedere = os.path.splitext(os.path.basename(spec_cale))[0]
    aranjare_cale = os.path.splitext(spec_cale)[0] + '.aranjare.txt'
    aranjare = citeste(aranjare_cale) if os.path.exists(aranjare_cale) else {}
    locuri = {f.split('|')[0]: f.split('|')[1:] for f in aranjare.get('personaj_loc', [])}

    fundal = Image.open(os.path.join(radacina, spec['fundal'][0].split('|')[0])).convert('RGBA').resize((W, H), Image.LANCZOS)
    # on a map, the houses' pieces over the empty map (x, y: the middle of their bottom; the scale: their height), the
    # lower ones in front
    piese = [l.split('|') for l in spec.get('piesa', [])]
    for f in sorted(piese, key=lambda f: (len(f) > 7 and f[7] == 'deasupra', float(f[3]))):
        pi = Image.open(os.path.join(radacina, f[5])).convert('RGBA')
        h = round(float(f[4]) * H)
        w = round(pi.width * h / pi.height)
        fundal.alpha_composite(pi.resize((w, h), Image.LANCZOS), (round(float(f[2]) * W - w / 2), round(float(f[3]) * H - h)))
    fundal = fundal.convert('RGB')
    personaje = []
    for linie in spec.get('personaj', []):
        f = linie.split('|')
        x, y, sc = (float(v) for v in locuri.get(f[0], f[2:5]))
        img = Image.open(os.path.join(radacina, f[1])).convert('RGBA')
        if img.height > 480:
            img = img.resize((round(img.width * 480 / img.height), 480), Image.LANCZOS)
        personaje.append({'id': f[0], 'img': date_url(img), 'x': x, 'y': y, 'scara': sc, 'ore': f'{f[5]}–{f[6]}'})

    # the yards: the author's (curte=), or the one written in the view (gaini=, with the outline he drew before)
    pct = lambda t: [[float(c) for c in q.split(',')] for q in t.split()]
    curti = []
    for l in aranjare.get('curte', []):
        f = l.split('|')
        curti.append({'fel': f[0], 'cate': int(f[1]), 'inaltime': float(f[2]), 'pts': pct(f[3])})
    if not curti and 'gaini' in spec:
        g = spec['gaini'][0].split('|')
        x, y, w, h = (float(v) for v in g[:4])
        zona = pct(aranjare['gaini_zona'][0]) if 'gaini_zona' in aranjare else \
            [[x - w / 2, y - h / 2], [x + w / 2, y - h / 2], [x + w / 2, y + h / 2], [x - w / 2, y + h / 2]]
        fel = g[5] if len(g) > 5 else 'gaina'
        curti.append({'fel': fel, 'cate': int(g[4]), 'inaltime': float(g[6]) if len(g) > 6 else 46.0, 'pts': zona})

    # the walkers' paths and sizes (on a map small; in a zone as tall as its people)
    drumuri = []
    for l in aranjare.get('drum', []):
        f = l.split('|')
        drumuri.append({'nume': f[0], 'cati': int(f[1]), 'pts': pct(f[2])})
    harta = bool(piese)
    def marime(cheie, implicit):
        if cheie in aranjare:
            x, y, h = (float(v) for v in aranjare[cheie][0].split('|'))
            return {'x': x, 'y': y, 'h': h}
        return implicit
    aproape = marime('trecatori_aproape', {'x': 760, 'y': 1000, 'h': 44 if harta else 330})
    departe = marime('trecatori_departe', {'x': 1160, 'y': 380 if harta else 640, 'h': 22 if harta else 170})
    efecte = os.path.join(radacina, 'Assets', 'Art', 'Baum', 'Efecte')
    oameni = []
    for k in range(1, 17):
        cale = os.path.join(efecte, f'trecator_{k}.png')
        if os.path.exists(cale):
            om = Image.open(cale).convert('RGBA')
            oameni.append(date_url(om.resize((round(om.width * 160 / om.height), 160), Image.LANCZOS)))

    contururi = []
    for linie in spec.get('contur', []):
        lid, pts = linie.split('|')
        contururi.append({'nume': lid, 'pts': [[float(c) * (W if i == 0 else H) for i, c in enumerate(q.split(','))] for q in pts.split()]})

    date = {'vedere': vedere, 'fundal': date_url(fundal, 'JPEG'), 'personaje': personaje, 'curti': curti,
            'drumuri': drumuri, 'aproape': aproape, 'departe': departe, 'oameni': oameni, 'harta': harta,
            'contururi': contururi}
    sablon = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'sat_editor.html'), encoding='utf-8').read()
    os.makedirs(os.path.dirname(os.path.abspath(iesire)), exist_ok=True)
    with open(iesire, 'w', encoding='utf-8') as f:
        f.write(sablon.replace('/*DATE*/null', json.dumps(date, ensure_ascii=False)))
    print(f'{iesire}: {len(personaje)} personaje, {len(curti)} curți, {len(drumuri)} drumuri ({os.path.getsize(iesire) // 1024} KB)')


if __name__ == '__main__':
    main()
