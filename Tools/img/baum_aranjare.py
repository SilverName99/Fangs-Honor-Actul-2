"""A page for the author to arrange Baum on Sector 7's map (asked by the author, 19 December 2026): the buildings of
Baum's maps seen up close (Surse/Baum/harta/piesa_*.png, Surse/Baum/marginea/piesa_*.png) over the sector's map
round Baum, each where it is now; the author moves them, makes them bigger or smaller, turns them, adds or takes
away, and draws the wooden walls, where the wall has fallen and the watch towers; he also puts single trees and
dense bushes (asked by the author once Baum was first painted). "Salvează" gives a file (baum.aranjare.txt) and
"Imaginea" a picture of the arrangement; from them Baum is painted anew.

    python Tools/img/baum_aranjare.py [pagina.html] [--din baum.aranjare.txt] [--fundal harta.png]

--din starts from an arrangement saved before; --fundal shows another map under it (e.g. the one Baum was painted
into), in the same 3840×2160 pixels.
"""
import argparse
import base64
import io
import json
import math
import os
import random

from PIL import Image, ImageDraw, ImageFilter

REG = (1000, 520, 820, 560)   # the part of the sector's map shown, in its 1920×1080 pixels: x, y, width, height

# the pieces: id, name, file, and where each is now on the sector's map (the bottom middle, in 1920 pixels) and how wide
PIESE = [
    ('biserica', 'Biserica', 'Surse/Baum/harta/piesa_biserica.png', 1435, 690, 100),
    ('fierar', 'Fierăria', 'Surse/Baum/harta/piesa_fierar.png', 1232, 735, 100),
    ('piata', 'Piața', 'Surse/Baum/harta/piesa_piata.png', 1280, 792, 130),
    ('moara', 'Moara', 'Surse/Baum/harta/piesa_moara.png', 1405, 782, 62),
    ('taverna', 'Taverna', 'Surse/Baum/harta/piesa_taverna.png', 1478, 815, 120),
    ('poarta', 'Poarta', 'Surse/Baum/harta/piesa_poarta_libera.png', 1228, 862, 120),
    ('casa', 'Casa lui Vale', 'Surse/Baum/harta/piesa_casa.png', 1325, 860, 100),
    ('ferma', 'Ferma (pășunea)', 'Surse/Baum/harta/piesa_ferma.png', 1440, 878, 140),
    ('culturi', 'Lanul de grâu', 'Surse/Baum/harta/piesa_culturi.png', 1150, 985, 170),
    ('cimitir', 'Cimitirul', 'Surse/Baum/marginea/piesa_cimitir.png', 1582, 865, 140),
    ('antrenament', 'Manechinul', 'Surse/Baum/marginea/piesa_antrenament_manechin.png', 1632, 818, 70),
    ('casa_finn', 'Casa lui Finn', 'Surse/Baum/marginea/piesa_casa_finn.png', 1513, 902, 78),
    ('contrabandist', 'Contrabandistul', 'Surse/Baum/marginea/piesa_contrabandist.png', 1594, 942, 68),
    ('coliba', 'Coliba ierbăresei', 'Surse/Baum/marginea/piesa_coliba.png', 1511, 995, 78),
]
# the small houses of the village with no place of their own (a cottage's picture, for now)
CASE = [(1296, 690, 62), (1155, 762, 66), (1388, 834, 48)]
# the wooden walls as they are now, roughly, and where it has fallen
ZIDURI = [
    {'fel': 'zid', 'puncte': [[1132, 762], [1168, 778], [1200, 798]]},
    {'fel': 'zid', 'puncte': [[1270, 858], [1330, 888], [1375, 910], [1437, 937]]},
    {'fel': 'cazut', 'puncte': [[1437, 937], [1476, 950]]},
    {'fel': 'zid', 'puncte': [[1122, 730], [1160, 708], [1205, 688]]},
    {'fel': 'zid', 'puncte': [[1298, 652], [1332, 640]]},
    {'fel': 'zid', 'puncte': [[1532, 672], [1560, 700], [1582, 730], [1578, 770], [1572, 790]]},
    {'fel': 'zid', 'puncte': [[1585, 850], [1560, 872], [1530, 895], [1520, 918]]},
    {'fel': 'zid', 'puncte': [[1348, 636], [1380, 630]]},
    {'fel': 'zid', 'puncte': [[1485, 655], [1512, 672]]},
]
TURNURI = [[1393, 925]]
# single trees and dense bushes: id, name, how wide when put (map pixels)
COPACI = [
    ('copac', 'Copac de toamnă', 26),
    ('copac_verde', 'Copac verde', 24),
    ('brad', 'Brad', 16),
    ('tufa', 'Tufă deasă', 13),
]


def copac(tip, seed=1):
    """A tree or a bush painted roughly, as a sign of where one goes (the model paints the real one)."""
    rnd = random.Random(seed)
    if tip == 'brad':
        w, h = 120, 260
        im = Image.new('RGBA', (w, h))
        d = ImageDraw.Draw(im)
        d.rectangle([54, 215, 66, 255], fill=(78, 52, 30, 255))
        for i in range(7):
            y = 30 + i * 28
            lat = 18 + i * 8
            for j, col in enumerate([(26, 52, 34), (38, 74, 44), (52, 96, 54)]):
                off = j * 3
                d.polygon([(60 - lat + off, y + 40 - off), (60 + off - 2, y - 4 + off), (60 + lat - off, y + 40 - off)],
                          fill=col + (255,))
        return im.filter(ImageFilter.GaussianBlur(0.6))
    if tip == 'tufa':
        w, h = 200, 130
        pal = [(44, 70, 34), (60, 90, 40), (78, 108, 46), (96, 120, 52), (150, 110, 40)]
        cx, cy, rx, ry, nr, rr = 100, 78, 82, 42, 70, (12, 24)
    else:
        w, h = 200, 250
        pal = ([(170, 82, 26), (204, 116, 34), (226, 150, 48), (240, 186, 76), (150, 64, 24)] if tip == 'copac'
               else [(54, 84, 36), (74, 108, 44), (96, 130, 52), (124, 150, 64), (44, 68, 32)])
        cx, cy, rx, ry, nr, rr = 100, 98, 82, 78, 90, (16, 30)
    im = Image.new('RGBA', (w, h))
    d = ImageDraw.Draw(im)
    if tip != 'tufa':
        d.polygon([(93, 245), (107, 245), (104, 140), (96, 140)], fill=(84, 58, 34, 255))
    for _ in range(nr):
        a = rnd.uniform(0, 2 * math.pi)
        r = math.sqrt(rnd.random())
        x, y = cx + math.cos(a) * rx * r * 0.85, cy + math.sin(a) * ry * r * 0.85
        rad = rnd.uniform(*rr)
        lum = (x - cx) / rx * 0.5 + (y - cy) / ry * 0.5          # the light from the upper left
        i = min(len(pal) - 1, max(0, int((0.5 - lum * 0.6) * (len(pal) - 1) + rnd.uniform(-0.8, 0.8))))
        d.ellipse([x - rad, y - rad, x + rad, y + rad], fill=pal[i] + (255,))
    return im.filter(ImageFilter.GaussianBlur(0.8))


def imagine(tip):
    """The picture of one kind of piece, trimmed to what is drawn."""
    fisiere = {p[0]: p[2] for p in PIESE}
    fisiere['casa_mica'] = fisiere['casa_finn']
    im = copac(tip) if tip in {c[0] for c in COPACI} else Image.open(fisiere[tip]).convert('RGBA')
    return im.crop(im.getbbox())


def b64(im, fmt, **kw):
    buf = io.BytesIO()
    im.save(buf, fmt, **kw)
    return base64.b64encode(buf.getvalue()).decode('ascii')


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument('out', nargs='?', default='_teste/baum_aranjare/baum_aranjare.html')
    ap.add_argument('--din')
    ap.add_argument('--fundal', default='Surse/Sector7/sector_zi.png')
    a = ap.parse_args()
    harta = Image.open(a.fundal).convert('RGB')
    k = harta.width / 1920
    x, y, w, h = REG
    fundal = harta.crop((int(x * k), int(y * k), int((x + w) * k), int((y + h) * k)))
    imagini = {}
    tipuri = [{'id': p[0], 'nume': p[1]} for p in PIESE] + [{'id': 'casa_mica', 'nume': 'Casă de sat (alta)'}]
    for t in [p['id'] for p in tipuri] + [c[0] for c in COPACI]:
        im = imagine(t)
        im.thumbnail((512, 512), Image.LANCZOS)
        imagini[t] = {'src': 'data:image/png;base64,' + b64(im, 'PNG', optimize=True), 'r': im.height / im.width}
    copaci = [{'id': c[0], 'nume': c[1], 'w': c[2]} for c in COPACI]
    if a.din:
        j = json.load(open(a.din, encoding='utf-8'))
        start = {'piese': [{'tip': p['tip'], 'x': p['x'], 'y': p['y'], 'w': p['latime'], 'flip': p['intoarsa']}
                           for p in j['piese']], 'ziduri': j['ziduri'], 'turnuri': j['turnuri']}
    else:
        piese = [{'tip': p[0], 'x': p[3], 'y': p[4], 'w': p[5], 'flip': False} for p in PIESE]
        piese += [{'tip': 'casa_mica', 'x': cx, 'y': cy, 'w': cw, 'flip': False} for cx, cy, cw in CASE]
        start = {'piese': piese, 'ziduri': ZIDURI, 'turnuri': TURNURI}
    date = {
        'reg': {'x': x, 'y': y, 'w': w, 'h': h},
        'fundal': 'data:image/jpeg;base64,' + b64(fundal, 'JPEG', quality=90),
        'imagini': imagini,
        'tipuri': tipuri,
        'copaci': copaci,
        'cheie': 'baum_aranjare_' + (os.path.basename(a.din) + '_' + os.path.basename(a.fundal) if a.din else 'v1'),
        'opac': 100 if a.din else 55,
        'start': start,
    }
    html = PAGINA.replace('/*DATE*/null', json.dumps(date, ensure_ascii=False))
    os.makedirs(os.path.dirname(a.out), exist_ok=True)
    with open(a.out, 'w', encoding='utf-8') as f:
        f.write(html)
    print(a.out, round(len(html) / 1e6, 1), 'MB')


PAGINA = r'''<!DOCTYPE html>
<html lang="ro"><head><meta charset="utf-8"><title>Baum pe harta Sectorului 7: aranjarea</title>
<style>
  * { box-sizing: border-box; }
  body { margin: 0; background: #1b1712; color: #eadfc8; font: 14px Georgia, serif; display: flex; height: 100vh; overflow: hidden; }
  #st { width: 270px; padding: 12px; background: #251f18; border-right: 2px solid #6b5432; overflow-y: auto; }
  #st h1 { font-size: 18px; color: #f2c46b; margin: 0 0 8px; }
  #st h2 { font-size: 14px; color: #f2c46b; margin: 14px 0 6px; border-bottom: 1px solid #6b5432; }
  .b { display: block; width: 100%; margin: 3px 0; padding: 6px 8px; background: #3a2f22; color: #eadfc8; border: 1px solid #6b5432; border-radius: 4px; cursor: pointer; text-align: left; font: inherit; }
  .b:hover { background: #4a3c2a; }
  .b.on { background: #7a5a26; border-color: #f2c46b; color: #fff; }
  .p { display: flex; align-items: center; gap: 6px; padding: 3px; border-radius: 4px; cursor: pointer; }
  .p:hover { background: #3a2f22; }
  .p img { width: 44px; height: 32px; object-fit: contain; }
  .p.on { background: #7a5a26; outline: 1px solid #f2c46b; }
  .mic { font-size: 12px; color: #b8a888; line-height: 1.45; }
  #zona { flex: 1; position: relative; }
  canvas { position: absolute; left: 0; top: 0; cursor: default; }
  label { display: block; margin: 4px 0; }
</style></head><body>
<div id="st">
  <h1>Baum, pe harta Sectorului 7</h1>
  <div class="mic">Clădirile sunt cele din harta Baumului văzută de aproape, puse unde sunt acum. Aranjează-le cum trebuie, trage zidurile și apoi apasă „Salvează” și „Imaginea” și trimite-mi-le.</div>
  <h2>Ce faci cu mouse-ul</h2>
  <button class="b on" data-mod="muta">Mută clădirile</button>
  <button class="b" data-mod="zid">Trage zid de lemn</button>
  <button class="b" data-mod="cazut">Trage zid căzut</button>
  <button class="b" data-mod="turn">Pune turn de pază</button>
  <button class="b" data-mod="sterge">Șterge un zid, un turn sau un copac</button>
  <div class="mic" id="ajutor"></div>
  <h2>Clădirea aleasă</h2>
  <div class="mic" id="ales">Niciuna. Un clic pe o clădire o alege.</div>
  <button class="b" id="mare">Mai mare (rotița în sus)</button>
  <button class="b" id="mica">Mai mică (rotița în jos)</button>
  <button class="b" id="intoarce">Întoarce-o (F)</button>
  <button class="b" id="dubla">Încă una la fel (D)</button>
  <button class="b" id="scoate">Scoate-o (Delete)</button>
  <h2>Copaci și tufe</h2>
  <div class="mic">Alege unul, apoi fiecare clic pe hartă pune unul. Se mută, se măresc și se scot ca o clădire (după „Mută clădirile”).</div>
  <div id="copaci"></div>
  <button class="b" id="faracopaci">Șterge toți copacii și tufele</button>
  <h2>Adaugă o clădire</h2>
  <div id="paleta"></div>
  <h2>Cum se vede</h2>
  <label>Harta de sub ea: <input type="range" id="opac" min="0" max="100" value="55"></label>
  <label><input type="checkbox" id="cladiri" checked> Clădirile și zidurile</label>
  <label><input type="checkbox" id="nume" checked> Numele clădirilor</label>
  <h2>Gata</h2>
  <button class="b" id="salveaza">Salvează (baum.aranjare.txt)</button>
  <button class="b" id="imaginea">Imaginea (baum_aranjare.png)</button>
  <button class="b" id="incarca">Încarcă o aranjare salvată</button>
  <input type="file" id="fisier" accept=".txt,.json" style="display:none">
  <button class="b" id="zidurilejos">Șterge toate zidurile</button>
  <button class="b" id="dinnou">Ia-o de la capăt</button>
  <div class="mic" style="margin-top:8px">Se ține minte și singură în browser, până o salvezi.</div>
</div>
<div id="zona"><canvas id="c"></canvas></div>
<script>
const D = /*DATE*/null;
const R = D.reg;
const cv = document.getElementById('c'), cx = cv.getContext('2d');
const fundal = new Image(); fundal.src = D.fundal;
const img = {};
for (const [k, v] of Object.entries(D.imagini)) { const i = new Image(); i.src = v.src; img[k] = { i, r: v.r }; }
const numeTip = Object.fromEntries(D.tipuri.concat(D.copaci).map(t => [t.id, t.nume]));
const ECOPAC = new Set(D.copaci.map(c => c.id));
const CHEIE = D.cheie;
let tipCopac = null;
document.getElementById('opac').value = D.opac;
const cuCladiri = () => document.getElementById('cladiri').checked;
let st = JSON.parse(localStorage.getItem(CHEIE) || 'null') || JSON.parse(JSON.stringify(D.start));
let mod = 'muta', ales = null, trage = null, linie = null, s = 1, ox = 0, oy = 0;

const AJUTOR = {
  muta: 'Trage o clădire ca s-o muți. Rotița pe ea o mărește sau o micșorează. F o întoarce, D face încă una, Delete o scoate.',
  zid: 'Un clic pentru fiecare punct al zidului. Dublu-clic sau Enter îl termină. Backspace scoate ultimul punct, Esc renunță.',
  cazut: 'La fel ca zidul, dar pentru bucata unde zidul e căzut (se vede roșie, întreruptă).',
  turn: 'Un clic pune un turn de pază pe zid.',
  sterge: 'Un clic pe un copac, o tufă, un turn sau un zid îl șterge.',
  copac: 'Fiecare clic pune unul. Ca să-l muți sau să-l scoți, treci pe „Mută clădirile”.',
};

function pastreaza() { localStorage.setItem(CHEIE, JSON.stringify(st)); }
function marime() {
  const z = document.getElementById('zona');
  s = Math.min(z.clientWidth / R.w, z.clientHeight / R.h);
  cv.width = Math.round(R.w * s); cv.height = Math.round(R.h * s);
  ox = 0; oy = 0; deseneaza();
}
// map pixels (1920 space) <-> canvas
const ec = (x, y) => [(x - R.x) * s, (y - R.y) * s];
const hart = (px, py) => [px / s + R.x, py / s + R.y];
function cutie(p) {
  const o = img[p.tip]; const h = p.w * o.r;
  return { x0: p.x - p.w / 2, y0: p.y - h, x1: p.x + p.w / 2, y1: p.y, h };
}
function deseneaza() {
  cx.fillStyle = '#5b5a3c'; cx.fillRect(0, 0, cv.width, cv.height);
  cx.globalAlpha = document.getElementById('opac').value / 100;
  cx.drawImage(fundal, 0, 0, cv.width, cv.height);
  cx.globalAlpha = 1;
  // the walls under the buildings
  if (cuCladiri()) {
    for (const z of st.ziduri) zid(z.puncte, z.fel);
    for (const t of st.turnuri) turn(t);
  }
  if (linie) zid(linie.puncte, linie.fel, true);
  const ordine = st.piese.filter(vizibil).sort((a, b) => a.y - b.y);
  for (const p of ordine) {
    const o = img[p.tip]; const c = cutie(p);
    const [x0, y0] = ec(c.x0, c.y0);
    cx.save();
    if (p.flip) { cx.translate(x0 + p.w * s, y0); cx.scale(-1, 1); cx.drawImage(o.i, 0, 0, p.w * s, c.h * s); }
    else cx.drawImage(o.i, x0, y0, p.w * s, c.h * s);
    cx.restore();
    if (p === ales) { cx.strokeStyle = '#f2c46b'; cx.lineWidth = 2; cx.setLineDash([6, 4]); cx.strokeRect(x0, y0, p.w * s, c.h * s); cx.setLineDash([]); }
  }
  if (document.getElementById('nume').checked && cuCladiri())
    for (const p of st.piese.filter(p => !ECOPAC.has(p.tip))) {
      const [tx, ty] = ec(p.x, p.y);
      const t = numeTip[p.tip] || p.tip;
      cx.font = '12px Georgia'; const lw = cx.measureText(t).width + 8;
      cx.fillStyle = 'rgba(20,14,8,.75)'; cx.fillRect(tx - lw / 2, ty + 2, lw, 16);
      cx.fillStyle = '#f2d9a0'; cx.fillText(t, tx - lw / 2 + 4, ty + 14);
    }
}
function zid(puncte, fel, cutPunct) {
  if (!puncte.length) return;
  const p = puncte.map(q => ec(q[0], q[1]));
  cx.lineCap = 'round'; cx.lineJoin = 'round';
  if (fel === 'cazut') {
    cx.strokeStyle = 'rgba(230,60,40,.95)'; cx.lineWidth = Math.max(4, 5 * s); cx.setLineDash([8, 7]);
  } else {
    cx.strokeStyle = 'rgba(40,24,10,.95)'; cx.lineWidth = Math.max(6, 7 * s); cx.setLineDash([]);
  }
  cx.beginPath(); cx.moveTo(p[0][0], p[0][1]); for (const q of p.slice(1)) cx.lineTo(q[0], q[1]); cx.stroke();
  if (fel !== 'cazut') { cx.strokeStyle = 'rgba(150,100,50,.95)'; cx.lineWidth = Math.max(3, 3.5 * s); cx.setLineDash([3, 3]); cx.stroke(); }
  cx.setLineDash([]);
  if (cutPunct) for (const q of p) { cx.fillStyle = '#f2c46b'; cx.beginPath(); cx.arc(q[0], q[1], 4, 0, 7); cx.fill(); }
}
function turn(t) {
  const [x, y] = ec(t[0], t[1]); const r = Math.max(7, 9 * s);
  cx.fillStyle = '#3a2410'; cx.fillRect(x - r, y - 2.4 * r, 2 * r, 2.4 * r);
  cx.fillStyle = '#8a5a2a'; cx.beginPath(); cx.moveTo(x - 1.4 * r, y - 2.4 * r); cx.lineTo(x, y - 3.4 * r); cx.lineTo(x + 1.4 * r, y - 2.4 * r); cx.fill();
}
function vizibil(p) { return cuCladiri() || ECOPAC.has(p.tip); }
function cePiesa(mx, my) {
  const [hx, hy] = hart(mx, my);
  const ordine = st.piese.filter(vizibil).sort((a, b) => b.y - a.y);
  const sub = p => { const c = cutie(p); return hx >= c.x0 && hx <= c.x1 && hy >= c.y0 && hy <= c.y1; };
  // a tree or a bush first: they are small, and a building's frame (with its empty corners) would hide them
  return ordine.find(p => ECOPAC.has(p.tip) && sub(p)) || ordine.find(sub) || null;
}
function distSeg(p, a, b) {
  const dx = b[0] - a[0], dy = b[1] - a[1]; const l = dx * dx + dy * dy;
  let t = l ? ((p[0] - a[0]) * dx + (p[1] - a[1]) * dy) / l : 0; t = Math.max(0, Math.min(1, t));
  return Math.hypot(p[0] - a[0] - t * dx, p[1] - a[1] - t * dy);
}
function arataAles() {
  document.getElementById('ales').textContent = ales ? `${numeTip[ales.tip]} (lată de ${Math.round(ales.w)} px pe hartă)` : 'Niciuna. Un clic pe o clădire o alege.';
}
function puneMod(m) {
  mod = m; linie = null;
  if (m !== 'copac') tipCopac = null;
  document.querySelectorAll('#copaci .p').forEach(b => b.classList.toggle('on', b.dataset.tip === tipCopac));
  document.querySelectorAll('[data-mod]').forEach(b => b.classList.toggle('on', b.dataset.mod === m));
  document.getElementById('ajutor').textContent = AJUTOR[m];
  cv.style.cursor = m === 'muta' ? 'default' : 'crosshair';
  deseneaza();
}
function termina() {
  if (linie && linie.puncte.length > 1) { st.ziduri.push(linie); pastreaza(); }
  linie = null; deseneaza();
}
cv.addEventListener('mousedown', e => {
  const [hx, hy] = hart(e.offsetX, e.offsetY);
  if (mod === 'muta') {
    ales = cePiesa(e.offsetX, e.offsetY); arataAles();
    if (ales) trage = { dx: hx - ales.x, dy: hy - ales.y };
    deseneaza();
  } else if (mod === 'zid' || mod === 'cazut') {
    if (e.detail > 1) return;
    if (!linie) linie = { fel: mod, puncte: [] };
    linie.puncte.push([Math.round(hx), Math.round(hy)]); deseneaza();
  } else if (mod === 'copac') {
    const c = D.copaci.find(c => c.id === tipCopac);
    st.piese.push({ tip: c.id, x: Math.round(hx), y: Math.round(hy), w: c.w, flip: Math.random() < 0.5 });
    pastreaza(); deseneaza();
  } else if (mod === 'turn') {
    st.turnuri.push([Math.round(hx), Math.round(hy)]); pastreaza(); deseneaza();
  } else if (mod === 'sterge') {
    const p = [hx, hy]; const prag = 10 / s;
    const t = st.turnuri.findIndex(q => Math.hypot(q[0] - hx, q[1] - hy) < 2 * prag);
    const c = cePiesa(e.offsetX, e.offsetY);
    if (c && ECOPAC.has(c.tip)) { st.piese.splice(st.piese.indexOf(c), 1); if (ales === c) { ales = null; arataAles(); } }
    else if (t >= 0) st.turnuri.splice(t, 1);
    else {
      const z = st.ziduri.findIndex(w => w.puncte.some((q, i) => i > 0 && distSeg(p, w.puncte[i - 1], q) < prag));
      if (z >= 0) st.ziduri.splice(z, 1);
    }
    pastreaza(); deseneaza();
  }
});
cv.addEventListener('dblclick', () => { if (mod === 'zid' || mod === 'cazut') termina(); });
window.addEventListener('mousemove', e => {
  if (!trage || !ales) return;
  const r = cv.getBoundingClientRect();
  const [hx, hy] = hart(e.clientX - r.left, e.clientY - r.top);
  ales.x = Math.round(hx - trage.dx); ales.y = Math.round(hy - trage.dy); deseneaza();
});
window.addEventListener('mouseup', () => { if (trage) { trage = null; pastreaza(); } });
cv.addEventListener('wheel', e => {
  if (mod !== 'muta') return;
  const p = cePiesa(e.offsetX, e.offsetY) || ales; if (!p) return;
  e.preventDefault(); ales = p; mareste(e.deltaY < 0 ? 1.06 : 1 / 1.06);
}, { passive: false });
function mareste(f) { if (!ales) return; ales.w = Math.max(10, Math.min(500, ales.w * f)); arataAles(); pastreaza(); deseneaza(); }
function intoarce() { if (!ales) return; ales.flip = !ales.flip; pastreaza(); deseneaza(); }
function dubla() { if (!ales) return; const n = JSON.parse(JSON.stringify(ales)); n.x += 20; n.y += 10; st.piese.push(n); ales = st.piese[st.piese.length - 1]; arataAles(); pastreaza(); deseneaza(); }
function scoate() { if (!ales) return; st.piese.splice(st.piese.indexOf(ales), 1); ales = null; arataAles(); pastreaza(); deseneaza(); }
window.addEventListener('keydown', e => {
  if (e.target.tagName === 'INPUT') return;
  if (mod === 'zid' || mod === 'cazut') {
    if (e.key === 'Enter') termina();
    else if (e.key === 'Escape') { linie = null; deseneaza(); }
    else if (e.key === 'Backspace' && linie) { linie.puncte.pop(); deseneaza(); e.preventDefault(); }
    return;
  }
  if (e.key === 'f' || e.key === 'F') intoarce();
  else if (e.key === 'd' || e.key === 'D') dubla();
  else if (e.key === 'Delete') scoate();
});
document.querySelectorAll('[data-mod]').forEach(b => b.onclick = () => puneMod(b.dataset.mod));
document.getElementById('mare').onclick = () => mareste(1.1);
document.getElementById('mica').onclick = () => mareste(1 / 1.1);
document.getElementById('intoarce').onclick = intoarce;
document.getElementById('dubla').onclick = dubla;
document.getElementById('scoate').onclick = scoate;
document.getElementById('opac').oninput = deseneaza;
document.getElementById('nume').onchange = deseneaza;
document.getElementById('cladiri').onchange = () => { if (ales && !vizibil(ales)) { ales = null; arataAles(); } deseneaza(); };
const pc = document.getElementById('copaci');
for (const c of D.copaci) {
  const d = document.createElement('div'); d.className = 'p'; d.dataset.tip = c.id;
  d.innerHTML = `<img src="${D.imagini[c.id].src}"><span>${c.nume}</span>`;
  d.onclick = () => { tipCopac = c.id; puneMod('copac'); };
  pc.appendChild(d);
}
// the pane shows no browser dialogs (confirm() answers no there), so these ask on the button itself: press twice
function cuConfirmare(id, fa) {
  const b = document.getElementById(id), text = b.textContent;
  const inapoi = () => { delete b.dataset.sigur; b.textContent = text; b.classList.remove('on'); };
  b.onclick = () => {
    if (b.dataset.sigur) { inapoi(); fa(); return; }
    b.dataset.sigur = 1; b.textContent = 'Sigur? Apasă încă o dată'; b.classList.add('on');
    setTimeout(() => { if (b.dataset.sigur) inapoi(); }, 4000);
  };
}
cuConfirmare('faracopaci', () => { st.piese = st.piese.filter(p => !ECOPAC.has(p.tip)); ales = null; arataAles(); pastreaza(); deseneaza(); });
const pal = document.getElementById('paleta');
for (const t of D.tipuri) {
  const d = document.createElement('div'); d.className = 'p';
  d.innerHTML = `<img src="${D.imagini[t.id].src}"><span>${t.nume}</span>`;
  d.onclick = () => {
    st.piese.push({ tip: t.id, x: Math.round(R.x + R.w / 2), y: Math.round(R.y + R.h / 2), w: 90, flip: false });
    ales = st.piese[st.piese.length - 1]; puneMod('muta'); arataAles(); pastreaza(); deseneaza();
  };
  pal.appendChild(d);
}
function descarca(nume, url) { const a = document.createElement('a'); a.href = url; a.download = nume; a.click(); }
document.getElementById('salveaza').onclick = () => {
  const text = JSON.stringify({ harta: 'Surse/Sector7/sector_zi.png (1920×1080)', piese: st.piese.map(p => ({ tip: p.tip, nume: numeTip[p.tip], x: p.x, y: p.y, latime: Math.round(p.w), intoarsa: p.flip })), ziduri: st.ziduri, turnuri: st.turnuri }, null, 1);
  descarca('baum.aranjare.txt', URL.createObjectURL(new Blob([text], { type: 'text/plain' })));
};
document.getElementById('imaginea').onclick = () => { const n = document.getElementById('nume').checked; document.getElementById('nume').checked = false; deseneaza(); descarca('baum_aranjare.png', cv.toDataURL('image/png')); document.getElementById('nume').checked = n; deseneaza(); };
document.getElementById('incarca').onclick = () => document.getElementById('fisier').click();
document.getElementById('fisier').onchange = e => {
  const f = e.target.files[0]; if (!f) return;
  f.text().then(t => {
    const j = JSON.parse(t);
    st = { piese: j.piese.map(p => ({ tip: p.tip, x: p.x, y: p.y, w: p.latime || p.w, flip: !!(p.intoarsa || p.flip) })), ziduri: j.ziduri || [], turnuri: j.turnuri || [] };
    ales = null; arataAles(); pastreaza(); deseneaza();
  });
};
cuConfirmare('zidurilejos', () => { st.ziduri = []; st.turnuri = []; pastreaza(); deseneaza(); });
cuConfirmare('dinnou', () => { st = JSON.parse(JSON.stringify(D.start)); ales = null; arataAles(); pastreaza(); deseneaza(); });
window.addEventListener('resize', marime);
puneMod('muta');
Promise.all([fundal, ...Object.values(img).map(o => o.i)].map(i => i.complete ? 0 : new Promise(r => i.onload = r))).then(marime);
marime();
</script></body></html>
'''

if __name__ == '__main__':
    main()
