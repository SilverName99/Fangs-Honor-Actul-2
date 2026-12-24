"""Piesele unei hărți de sat, așezate pe harta goală: o pagină în care le muți și le mărești cu mouse-ul și o imagine
de probă cu harta compusă ca în joc. E „mutatul pieselor” din planul sătucului (_teste/revizie/date/satuc_plan.md,
0.1): editorul satului (sat_editor.py) arată piesele lipite în fundal și nu le poate muta.

    python Tools/img/sat_piese.py Surse/Satuc/nou/satuc_nou.txt --pagina _teste/editor/satuc_piese.html
    python Tools/img/sat_piese.py Surse/Satuc/nou/satuc_nou.txt --imagine _teste/satuc/harta_cu_piese.jpg [--noapte]

Citește din specificația hărții „fundal=”, „piesa=”, „estompare=” și „tranzitie=” (formatul e în capul lui
Surse/Baum/harta.txt). Căile din specificație sunt față de dosarul din care rulezi (rădăcina proiectului).

--imagine  harta la 1920×1080, cu piesele puse după „piesa=” (cele de jos în fața celor de sus, „deasupra” peste
           toate) și cu estomparea de jos peste tot, ca în joc. Cu --noapte, imaginile de noapte.
--pagina   un singur fișier .html, cu imaginile înăuntru (ține-l pe PC, în _teste/). În pagină:
           - o piesă se trage cu mouse-ul; rotița (sau + și -) o mărește; săgețile o mută câte un pixel (cu Shift, 10);
           - „Noapte” arată imaginile de noapte; „Estompare” arată benzile de jos;
           - jos se văd rândurile „piesa=”, la zi; „Salvează” le scrie în <vedere>.piese.txt, de copiat în
             specificație în locul celor vechi (x, y = mijlocul marginii de jos; scara = înălțimea din ecran).
"""
import argparse
import base64
import io
import json
import os

import cv2
import numpy as np
from PIL import Image

Image.MAX_IMAGE_PIXELS = None
W, H = 1920, 1080


def citeste(cale):
    d = {}
    with open(cale, encoding='utf-8') as f:
        for linie in f:
            linie = linie.strip()
            if linie and not linie.startswith('#') and '=' in linie:
                k, v = linie.split('=', 1)
                d.setdefault(k.strip(), []).append(v.strip())
    return d


def piesele(spec):
    out = []
    for linie in spec.get('piesa', []):
        f = linie.split('|')
        out.append({'id': f[0], 'loc': f[1], 'x': float(f[2]), 'y': float(f[3]), 's': float(f[4]), 'zi': f[5],
                    'noapte': f[6] if len(f) > 6 else f[5], 'deasupra': len(f) > 7 and f[7] == 'deasupra'})
    return out


def compune(spec, noapte=False, estompare=True):
    """The map as the game shows it: the empty map, the pieces, the bottom blur over everything."""
    f = spec['fundal'][0].split('|')
    harta = Image.open(f[1] if noapte and len(f) > 1 else f[0]).convert('RGBA').resize((W, H), Image.LANCZOS)
    for p in sorted(piesele(spec), key=lambda p: (p['deasupra'], p['y'])):
        im = Image.open(p['noapte'] if noapte else p['zi']).convert('RGBA')
        h = max(1, round(p['s'] * H))
        w = max(1, round(im.width * h / im.height))
        strat = Image.new('RGBA', (W, H), (0, 0, 0, 0))
        strat.paste(im.resize((w, h), Image.LANCZOS), (round(p['x'] * W - w / 2), round(p['y'] * H - h)))
        harta.alpha_composite(strat)
    rgb = np.asarray(harta.convert('RGB'), np.float32) / 255
    if estompare:
        tranzitie = float(spec.get('tranzitie', ['0.08'])[0])
        y = (np.arange(H, dtype=np.float32) + 0.5) / H
        for banda in spec.get('estompare', []):
            de, blur = (float(v) for v in banda.split('|'))
            m = np.clip((y - de) / tranzitie, 0, 1)[:, None, None]
            rgb = rgb + (cv2.GaussianBlur(rgb, (0, 0), blur) - rgb) * m
    return Image.fromarray((np.clip(rgb, 0, 1) * 255 + 0.5).astype(np.uint8))


def date_url(img, fel):
    b = io.BytesIO()
    img.save(b, 'JPEG', quality=88) if fel == 'jpeg' else img.save(b, 'PNG', optimize=True)
    return f'data:image/{fel};base64,' + base64.b64encode(b.getvalue()).decode('ascii')


PAGINA = r'''<!doctype html><html lang="ro"><meta charset="utf-8"><title>Piesele hărții</title>
<style>
body{margin:0;background:#1c1c1c;color:#ddd;font:14px "Segoe UI",sans-serif}
#bara{padding:6px 10px;display:flex;gap:10px;align-items:center}
button{font:inherit;padding:3px 10px}
#cadru{overflow:hidden}
#scena{position:relative;width:1920px;height:1080px;transform-origin:0 0;background-size:100% 100%}
.piesa{position:absolute;cursor:move;user-select:none;-webkit-user-drag:none}
.piesa.ales{filter:drop-shadow(0 0 2px #fff) drop-shadow(0 0 14px rgba(255,214,120,.95))}
.banda{position:absolute;left:0;right:0;pointer-events:none}
#text{width:calc(100% - 24px);margin:8px 10px;height:150px;background:#111;color:#ddd;font:12px Consolas,monospace}
</style>
<div id="bara"><b id="titlu"></b><button id="bnoapte">Noapte</button><button id="bestompare">Estompare</button>
<button id="bsalveaza">Salvează</button><span id="info"></span></div>
<div id="cadru"><div id="scena"></div></div><textarea id="text" readonly></textarea>
<script>
const D = /*DATE*/null;
const scena = document.getElementById('scena'), cadru = document.getElementById('cadru');
let noapte = false, ales = null, zoom = 1;
document.getElementById('titlu').textContent = 'Piesele hărții „' + D.vedere + '”';
function potriveste(){ zoom = Math.min(1, (window.innerWidth - 4) / 1920); scena.style.transform = 'scale(' + zoom + ')';
  cadru.style.height = (1080 * zoom) + 'px'; }
window.addEventListener('resize', potriveste); potriveste();
const imgs = D.piese.map(p => { const e = document.createElement('img'); e.className = 'piesa'; e.draggable = false;
  scena.appendChild(e); e.addEventListener('mousedown', ev => porneste(ev, p)); p.e = e; return e; });
D.benzi.forEach(b => { const e = document.createElement('div'); e.className = 'banda';
  e.style.top = (b[0] * 100) + '%'; e.style.bottom = '0'; e.style.backdropFilter = 'blur(' + b[1] + 'px)';
  e.style.display = 'none'; e.style.zIndex = 30000; scena.appendChild(e); });
function arata(){
  scena.style.backgroundImage = 'url(' + (noapte ? D.fundalNoapte : D.fundal) + ')';
  D.piese.forEach(p => { const e = p.e; e.src = noapte ? p.imgNoapte : p.img;
    const h = p.s * 1080, w = h * p.raport; e.style.height = h + 'px'; e.style.width = w + 'px';
    e.style.left = (p.x * 1920 - w / 2) + 'px'; e.style.top = (p.y * 1080 - h) + 'px';
    e.style.zIndex = (p.deasupra ? 20000 : 0) + Math.round(p.y * 10000); e.classList.toggle('ales', p === ales); });
  document.getElementById('text').value = D.piese.map(rand).join('\n');
  document.getElementById('info').textContent = ales ? ales.id + ': x ' + ales.x.toFixed(4) + ', y ' + ales.y.toFixed(4) +
    ', scara ' + ales.s.toFixed(4) + ' (' + Math.round(ales.s * 1080) + ' px)' : 'alege o piesă';
}
function rand(p){ return 'piesa=' + [p.id, p.loc, p.x.toFixed(4), p.y.toFixed(4), p.s.toFixed(4), p.zi, p.noapte]
  .concat(p.deasupra ? ['deasupra'] : []).join('|'); }
function porneste(ev, p){ ales = p; const x0 = ev.clientX, y0 = ev.clientY, px = p.x, py = p.y;
  const misca = e => { p.x = px + (e.clientX - x0) / zoom / 1920; p.y = py + (e.clientY - y0) / zoom / 1080; arata(); };
  const gata = () => { window.removeEventListener('mousemove', misca); window.removeEventListener('mouseup', gata); };
  window.addEventListener('mousemove', misca); window.addEventListener('mouseup', gata); arata(); ev.preventDefault(); }
scena.addEventListener('wheel', ev => { if (!ales) return; ales.s *= ev.deltaY < 0 ? 1.02 : 1 / 1.02; arata();
  ev.preventDefault(); }, {passive: false});
window.addEventListener('keydown', ev => { if (!ales) return; const k = ev.shiftKey ? 10 : 1;
  if (ev.key === 'ArrowLeft') ales.x -= k / 1920; else if (ev.key === 'ArrowRight') ales.x += k / 1920;
  else if (ev.key === 'ArrowUp') ales.y -= k / 1080; else if (ev.key === 'ArrowDown') ales.y += k / 1080;
  else if (ev.key === '+' || ev.key === '=') ales.s *= 1.01; else if (ev.key === '-') ales.s /= 1.01; else return;
  arata(); ev.preventDefault(); });
document.getElementById('bnoapte').onclick = () => { noapte = !noapte; arata(); };
document.getElementById('bestompare').onclick = () => document.querySelectorAll('.banda').forEach(
  e => e.style.display = e.style.display === 'none' ? 'block' : 'none');
document.getElementById('bsalveaza').onclick = () => { const a = document.createElement('a');
  a.href = URL.createObjectURL(new Blob([D.piese.map(rand).join('\n') + '\n'], {type: 'text/plain'}));
  a.download = D.vedere + '.piese.txt'; a.click(); };
arata();
</script></html>
'''


def pagina(spec, vedere, iesire):
    f = spec['fundal'][0].split('|')
    fundal = Image.open(f[0]).convert('RGB').resize((W, H), Image.LANCZOS)
    noapte = Image.open(f[1] if len(f) > 1 else f[0]).convert('RGB').resize((W, H), Image.LANCZOS)
    piese = []
    for p in piesele(spec):
        zi, nt = Image.open(p['zi']).convert('RGBA'), Image.open(p['noapte']).convert('RGBA')
        cap = max(64, round(2 * p['s'] * H))                 # at most twice its height on screen
        if zi.height > cap:
            zi = zi.resize((round(zi.width * cap / zi.height), cap), Image.LANCZOS)
        nt = nt.resize(zi.size, Image.LANCZOS)
        piese.append(dict(p, raport=zi.width / zi.height, img=date_url(zi, 'png'), imgNoapte=date_url(nt, 'png')))
    date = {'vedere': vedere, 'fundal': date_url(fundal, 'jpeg'), 'fundalNoapte': date_url(noapte, 'jpeg'),
            'piese': piese, 'benzi': [[float(v) for v in b.split('|')] for b in spec.get('estompare', [])]}
    os.makedirs(os.path.dirname(os.path.abspath(iesire)), exist_ok=True)
    with open(iesire, 'w', encoding='utf-8') as fo:
        fo.write(PAGINA.replace('/*DATE*/null', json.dumps(date, ensure_ascii=False)))
    print(f'{iesire}: {len(piese)} piese ({os.path.getsize(iesire) // 1024} KB)')


def main():
    ap = argparse.ArgumentParser(description='Piesele unei hărți: pagina de așezat și imaginea de probă.')
    ap.add_argument('spec')
    ap.add_argument('--pagina')
    ap.add_argument('--imagine')
    ap.add_argument('--noapte', action='store_true')
    ap.add_argument('--fara-estompare', dest='fara', action='store_true')
    a = ap.parse_args()
    spec = citeste(a.spec)
    vedere = os.path.splitext(os.path.basename(a.spec))[0]
    if a.imagine:
        im = compune(spec, a.noapte, not a.fara)
        os.makedirs(os.path.dirname(os.path.abspath(a.imagine)), exist_ok=True)
        im.save(a.imagine, quality=92)
        print(f'{a.imagine}: {im.width}x{im.height}, {len(piesele(spec))} piese')
    if a.pagina:
        pagina(spec, vedere, a.pagina)
    if not a.imagine and not a.pagina:
        ap.error('dă --pagina sau --imagine')


if __name__ == '__main__':
    main()
