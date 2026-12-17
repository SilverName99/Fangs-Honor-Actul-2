"""Ciorna unei zone din satul Actului 1, pentru Baum (Actul 2): descarcă de pe site-ul Actului 1 imaginile zonei și ale
locurilor ei, piesele de pe hartă și personajele, și scrie specificațiile vederilor (Surse/Baum/<zona>.txt și
<zona>_<loc>.txt), ca cele făcute de mână (formatul: Surse/Baum/harta.txt și începutul lui Tools/unity/SatBuilder.cs).

Din datele Actului 1 (clona repo-ului SilverName99/Fangs-Honor-Visual-Novel, doar citită):
- data/locations.json: imaginea, variantele (noaptea, alte ore; cele legate de o stare se scriu ca note), locurile;
- data/aranjare/<zona>[.<loc>].json: contururile locurilor și locul personajelor;
- data/npcs.json: cine stă acolo, între ce ore (fără excepțiile misiunilor), cu sprite-ul lui;
- data/sunete.json: sunetul fiecărei vederi (scris la sfârșit, ca note pentru Surse/Baum/sat.txt).

Viața (fum, lumini, frunze...) se adaugă de mână după ciornă. Un fișier care există deja nu se rescrie (--peste îl
rescrie).

    python Tools/img/act1_zona.py <clona Actului 1> <zona> [--peste]
"""
import json
import os
import sys
import urllib.request

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SITE = 'https://visual-novel.fangs-and-honor.com/assets/'


def descarca(cale_site, dosar):
    os.makedirs(dosar, exist_ok=True)
    tinta = os.path.join(dosar, os.path.basename(cale_site))
    if os.path.exists(tinta):
        return tinta
    try:
        with urllib.request.urlopen(SITE + cale_site, timeout=60) as r:
            date = r.read()
        if not date.startswith(b'\x89PNG'):
            return None
        with open(tinta, 'wb') as f:
            f.write(date)
        return tinta
    except Exception:
        return None


def rel(cale):
    return os.path.relpath(cale, ROOT).replace('\\', '/')


def ora(hhmm):
    h, m = hhmm.split(':')
    return f'{int(h) + int(m) / 60:g}'


def variante(baza, lista, dosar, note):
    """(noapte, [(imagine, de, pana, zi|noapte)]) din variantele Actului 1; cele legate de stări devin note."""
    noapte, alte = None, []
    for v in lista:
        cale = v.get('imagine') or baza.replace('.png', v.get('sufix', '') + '.png')
        c = v.get('conditii', {})
        restul = {k: x for k, x in c.items() if k not in ('moment', 'ora', 'oricare')}
        if restul:
            note.append(f'# varianta {cale} cere {json.dumps(restul, ensure_ascii=False)} (de hotărât)')
            continue
        local = descarca(cale, dosar)
        if not local:
            note.append(f'# varianta {cale}: nu e pe site')
            continue
        ore = c.get('ora') or next((o['ora'] for o in c.get('oricare', []) if 'ora' in o), None)
        if 'noaptea' in c.get('moment', []) and not ore and noapte is None:
            noapte = local
        elif ore or c.get('oricare'):
            de = ora(c['ora']['min']) if 'ora' in c and 'min' in c['ora'] else None
            pana = ora(c['ora']['max']) if 'ora' in c and 'max' in c['ora'] else None
            for o in c.get('oricare', []):
                if 'ora' in o and 'min' in o['ora']:
                    de = ora(o['ora']['min'])
                if 'ora' in o and 'max' in o['ora']:
                    pana = ora(o['ora']['max'])
            alte.append((local, de or '0', pana or '24', 'noapte' if 'noaptea' in c.get('moment', []) else 'zi'))
        else:
            note.append(f'# varianta {cale}: {json.dumps(c, ensure_ascii=False)}')
    return noapte, alte


def personaje(npcs, cheie, fisier, aranjare, dosar):
    """Cei care stau aici (cheie: zona sau zona/loc), cu sprite-ul lor: personaj=<id>|<imagine>|<x>|<y>|<scara>|<de>|<pana>."""
    linii = []
    for p in npcs:
        if cheie not in p.get('locuriSprite', []):
            continue
        for x in p.get('program', []):
            if x.get('loc') != cheie or x.get('conditii'):
                continue
            nume = f'sprites/{p["id"]}_{fisier}' + (f'_{x["sprite"]}' if x.get('sprite') else '') + '.png'
            local = descarca(nume, dosar)
            poz = (aranjare.get('obiecte', {}).get(f'{p["id"]}@{x["sprite"]}') if x.get('sprite') else None) \
                or aranjare.get('obiecte', {}).get(p['id'])
            if not local or not poz:
                linii.append(f'# {p["nume"]} {x["de"]}–{x["pana"]}: {x.get("ce", "")} (fără sprite sau loc: {nume})')
                continue
            pid = p['id'] + (f'_{x["sprite"]}' if x.get('sprite') else '')
            if any(l.startswith(f'personaj={pid}|') for l in linii):
                pid += '_' + x['de'].replace(':', '')
            linii.append(f'# {p["nume"]}: {x.get("ce", "")}')
            linii.append(f'personaj={pid}|{rel(local)}|{poz["x"]}|{poz["y"]}|{poz["scara"]}|{ora(x["de"])}|{ora(x["pana"])}')
    return linii


def contur(aranjare, lid):
    pts = aranjare.get('zone', {}).get(lid)
    return ' '.join(f'{x:.4f},{y:.4f}' for x, y in pts) if pts else None


def main():
    clona, zid = sys.argv[1], sys.argv[2]
    peste = '--peste' in sys.argv
    L = json.load(open(os.path.join(clona, 'data', 'locations.json'), encoding='utf-8'))
    npcs = json.load(open(os.path.join(clona, 'data', 'npcs.json'), encoding='utf-8'))['personaje']
    sunete = json.load(open(os.path.join(clona, 'data', 'sunete.json'), encoding='utf-8'))['ambiante']
    z = next(x for x in L['zone'] if x['id'] == zid)
    dosar = os.path.join(ROOT, 'Surse', 'Baum', zid)

    def aranjare(nume):
        cale = os.path.join(clona, 'data', 'aranjare', nume + '.json')
        return json.load(open(cale, encoding='utf-8')) if os.path.exists(cale) else {}

    def scrie(nume, linii):
        cale = os.path.join(ROOT, 'Surse', 'Baum', nume + '.txt')
        if os.path.exists(cale) and not peste:
            print(f'{rel(cale)} există: nu-l rescriu (--peste)')
            return
        with open(cale, 'w', encoding='utf-8', newline='\n') as f:
            f.write('\n'.join(linii) + '\n')
        print(f'{rel(cale)}: {len(linii)} rânduri')

    def vedere(id_vedere, titlu, imagine, lista_var, cheie, fisier, ar, locuri):
        note = []
        zi = descarca(imagine, dosar) if imagine else None
        if not zi:
            print(f'{id_vedere}: fără imagine ({imagine})')
            return None
        noapte, alte = variante(imagine, lista_var, dosar, note)
        linii = [f'# {titlu} (Actul 2), ca în Actul 1 (data/locations.json, „{cheie}”; data/aranjare). Ciornă din',
                 f'# Tools/img/act1_zona.py; imaginile de pe site-ul Actului 1.',
                 'fundal=' + rel(zi) + ('|' + rel(noapte) if noapte else '')]
        if not noapte and not any(v[3] == 'noapte' for v in alte):
            linii.append('noapte_din_zi=1')
        for img, de, pana, fel in alte:
            linii.append(f'varianta_fundal={rel(img)}|{de}|{pana}|{fel}')
        linii += note
        for lid, lnume, spre in locuri:
            c = contur(ar, lid)
            linii.append(f'loc={lid}|{lnume}|{spre}')
            if c:
                linii.append(f'contur={lid}|{c}')
            else:
                linii.append(f'# {lid}: fără contur în aranjare')
        linii += personaje(npcs, cheie, fisier, ar, dosar)
        linii.append('')
        linii.append('# ---- Viața (Claude) ----')
        s = sunete.get(cheie.replace('/', '.'))
        if s:
            linii.append('# sunetul în Actul 1: ' + json.dumps(s, ensure_ascii=False))
        return linii

    locuri_zona = [(l['id'], l['nume'], f'{zid}_{l["id"]}' if l.get('imagine') else '-')
                   for l in z.get('locuri', []) if not l.get('din')]
    linii = vedere(zid, z['nume'], z.get('imagine'), z.get('variante', []), zid, zid, aranjare(zid), locuri_zona)
    if linii:
        scrie(zid, linii)
    for l in z.get('locuri', []):
        if not l.get('imagine'):
            continue
        sub = [(x['id'], x['nume'], f'{zid}_{x["id"]}') for x in z.get('locuri', []) if x.get('din') == l['id'] and x.get('imagine')]
        linii = vedere(f'{zid}_{l["id"]}', l['nume'], l['imagine'], l.get('variante', []), f'{zid}/{l["id"]}',
                       f'{zid}_{l["id"]}', aranjare(f'{zid}.{l["id"]}'), sub)
        if linii:
            scrie(f'{zid}_{l["id"]}', linii)
    for p in z.get('piese', []):
        descarca(p['imagine'], dosar)
        for v in p.get('variante', []):
            descarca(v.get('imagine') or p['imagine'].replace('.png', v.get('sufix', '') + '.png'), dosar)


if __name__ == '__main__':
    main()
