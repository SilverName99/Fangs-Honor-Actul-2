"""Editorul satului: o pagină (un singur fișier .html, cu imaginile înăuntru) în care autorul așază personajele unei
vederi (Miriam la oală, Agnes la tejghea...) și desenează conturul în care umblă găinile sau porumbeii. Ce face se
salvează ca „<vedere>.aranjare.txt”, lângă specificația vederii (Surse/Baum/): sat_imagini.py și SatBuilder.cs îl
citesc peste ea.

    python Tools/img/sat_editor.py Surse/Baum/casa.txt _teste/editor/casa.html

În pagină:
- un personaj se trage cu mouse-ul (de oriunde de pe el); rotița îl mărește sau îl micșorează; săgețile îl mută câte un
  pixel (cu Shift, câte 10), iar + și - îl măresc sau îl micșorează puțin;
- colțurile conturului se trag; dublu-clic pe o margine adaugă un colț; clic dreapta pe un colț îl șterge;
- bifele de sus ascund personajele care stau unul peste altul (doar în pagină);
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

    fundal = Image.open(os.path.join(radacina, spec['fundal'][0].split('|')[0])).convert('RGB').resize((W, H), Image.LANCZOS)
    personaje = []
    for linie in spec.get('personaj', []):
        f = linie.split('|')
        x, y, sc = (float(v) for v in locuri.get(f[0], f[2:5]))
        img = Image.open(os.path.join(radacina, f[1])).convert('RGBA')
        if img.height > 480:
            img = img.resize((round(img.width * 480 / img.height), 480), Image.LANCZOS)
        personaje.append({'id': f[0], 'img': date_url(img), 'x': x, 'y': y, 'scara': sc, 'ore': f'{f[5]}–{f[6]}'})

    zona = None
    if 'gaini_zona' in aranjare:
        zona = [[float(c) for c in q.split(',')] for q in aranjare['gaini_zona'][0].split()]
    elif 'gaini' in spec:
        g = [float(v) for v in spec['gaini'][0].split('|')[:4]]
        zona = [[g[0] - g[2] / 2, g[1] - g[3] / 2], [g[0] + g[2] / 2, g[1] - g[3] / 2],
                [g[0] + g[2] / 2, g[1] + g[3] / 2], [g[0] - g[2] / 2, g[1] + g[3] / 2]]
    fel_gaini = spec['gaini'][0].split('|')[5] if 'gaini' in spec and len(spec['gaini'][0].split('|')) > 5 else 'gaina'

    contururi = []
    for linie in spec.get('contur', []):
        lid, pts = linie.split('|')
        contururi.append({'nume': lid, 'pts': [[float(c) * (W if i == 0 else H) for i, c in enumerate(q.split(','))] for q in pts.split()]})

    date = {'vedere': vedere, 'fundal': date_url(fundal, 'JPEG'), 'personaje': personaje, 'zona': zona,
            'felZona': 'porumbeii' if fel_gaini == 'porumbel' else 'găinile', 'contururi': contururi}
    sablon = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'sat_editor.html'), encoding='utf-8').read()
    os.makedirs(os.path.dirname(os.path.abspath(iesire)), exist_ok=True)
    with open(iesire, 'w', encoding='utf-8') as f:
        f.write(sablon.replace('/*DATE*/null', json.dumps(date, ensure_ascii=False)))
    print(f'{iesire}: {len(personaje)} personaje, {"un contur" if zona else "fără contur"} ({os.path.getsize(iesire) // 1024} KB)')


if __name__ == '__main__':
    main()
