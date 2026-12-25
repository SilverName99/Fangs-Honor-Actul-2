"""Puts the fight interface's images into Assets/Art/Interfata: pieces of the Act 1 interface (copied as they are, the
author allowed it), faces cut from Act 1 portraits, and the images generated for Act 2 (Surse/Interfata/generate),
with their faint haze cleared and cut to their visible part. It also makes the clock's window: the hole inside the
clock frame, as a white mask the size of the frame, and prints where the disc's centre and edge fall in it.

Usage (from the project folder):
  python Tools/img/pregateste_interfata.py "<folder Fangs&Honor Visual Novel>" [fete|iconite|decor|iteme]
With "fete", only the faces (FETE) are cut again; with "iconite", only the author's ability icons (iconita_*, also those
kept with their character in Surse/<Name>/); with "decor", only the bottom panel's engraved decorations (decor_*) and its banner;
with "iteme", only Act 1's items (Iteme/); the other images stay as they are.
"""
import os
import sys
from collections import deque
from PIL import Image
import numpy as np

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
OUT = os.path.join(ROOT, 'Assets', 'Art', 'Interfata')
GEN = os.path.join(ROOT, 'Surse', 'Interfata', 'generate')

# Act 1 pieces: (path under "Actul 1/Interfata", path under Assets/Art/Interfata)
ACT1 = [
    ('Lupta/ui_lupta_actiuni.png', 'Panou/Panou.png'),
    ('Lupta/ui_lupta_rama.png', 'Panou/Rama.png'),
    ('Lupta/ui_lupta_rama_inamic.png', 'Panou/RamaInamic.png'),
    ('Lupta/ui_lupta_buton.png', 'Panou/Buton.png'),
    ('Lupta/ui_lupta_buton_hover.png', 'Panou/ButonHover.png'),
    ('Lupta/ui_lupta_eticheta.png', 'Panou/Eticheta.png'),
    ('pe harta/ui_hud_panou.png', 'Panou/Explicatie.png'),
    ('pe harta/ui_bara_viata.png', 'Panou/BaraViata.png'),
    ('pe harta/ui_bara_rama.png', 'Panou/BaraRama.png'),
    ('pe harta/ui_hud_placuta.png', 'Panou/Placuta.png'),
    ('Dialog/ui_nume.png', 'Panou/Nume.png'),
    ('Dialog/ui_dialog_ornament.png', 'Panou/Ornament.png'),
    ('Inventar/ui_slot.png', 'Panou/Slot.png'),
    ('Inventar/ui_slot_hover.png', 'Panou/SlotHover.png'),
    ('Lupta/ui_lupta_inel.png', 'Scena/Inel.png'),
    ('Lupta/ui_lupta_inel_tinta.png', 'Scena/InelTinta.png'),
    ('Cartea/Cartea.png', 'Grupul/Cartea.png'),
    ('Cartea/stanga.png', 'Grupul/Stanga.png'),
    ('Cartea/Dreapta.png', 'Grupul/Dreapta.png'),
    ('Lupta/ui_icon_atac.png', 'Iconite/Lovitura.png'),
    ('Lupta/ui_icon_strapungere.png', 'Iconite/Impunsatura.png'),
    ('Lupta/aparare.png', 'Iconite/Aparare.png'),
    ('Lupta/schimba.png', 'Iconite/Schimba.png'),
    ('Lupta/fugi.png', 'Iconite/Fugi.png'),
    ('Lupta/obiect.png', 'Iconite/Obiect.png'),
    ('Inventar/ui_slot_haina.png', 'Iconite/Set.png'),
    ('pe harta/ui_icon_personaje.png', 'Iconite/Grupul.png'),
    ('iteme/potiune_viata.png', 'Iteme/PotiuneViata.png'),
    ('iteme/pansament.png', 'Iteme/Pansament.png'),
    ('iteme/potiune_vigoare.png', 'Iteme/PotiuneVigoare.png'),
    ('iteme/leac_otrava.png', 'Iteme/LeacOtrava.png'),
    ('iteme/paine.png', 'Iteme/Paine.png'),
    ('iteme/sabie.png', 'Iteme/Sabie.png'),
    ('iteme/scut_lemn.png', 'Iteme/ScutLemn.png'),
]

# faces cut from Act 1 portraits: (path under "Actul 1/Personaje", box x0, y0, x1, y1, path under Assets/Art/Interfata)
FETE = [
    ('Vale Lightfinder/Vale Lightfinder normal.png', (175, 130, 505, 460), 'Fete/Vale.png'),
    ('Vale Lightfinder/Vale Lightfinder normal.png', (30, 10, 690, 670), 'Fete/Vale_Portret.png'),
    ('Lup/Lup idle.png', (8, 128, 248, 368), 'Fete/Lup.png'),
    # the other fighters (13 December 2026): the face from the portrait ("normal"), the allies also the portrait for the
    # bottom panel; Kaia & Ember use Kaia's face, the boar's face comes from his fighting picture, as the wolf's
    ('Roderick Lightfinder/Roderick Lightfinder normal.png', (140, 40, 460, 360), 'Fete/Roderick.png'),
    ('Roderick Lightfinder/Roderick Lightfinder normal.png', (0, 0, 647, 647), 'Fete/Roderick_Portret.png'),
    ('Fratele Elian/Fratele Elian normal.png', (170, 60, 490, 380), 'Fete/Elian.png'),
    ('Fratele Elian/Fratele Elian normal.png', (0, 0, 673, 673), 'Fete/Elian_Portret.png'),
    ('Bram Emberforge/Bram Emberforge normal.png', (290, 20, 650, 380), 'Fete/Bram.png'),
    ('Bram Emberforge/Bram Emberforge normal.png', (20, 0, 809, 789), 'Fete/Bram_Portret.png'),
    ('Kaia & Ember/Kaia normala.png', (170, 85, 490, 405), 'Fete/Kaia.png'),
    ('Kaia & Ember/Kaia normala.png', (0, 0, 696, 696), 'Fete/Kaia_Portret.png'),
    # Finn in his boar-leather clothes (asked by the author, 17 December 2026): from his new fight drawing, not Act 1
    ('Surse/Finn/finn_lupta.png', (345, 75, 565, 295), 'Fete/Finn.png'),
    ('Surse/Finn/finn_lupta.png', (235, 0, 665, 430), 'Fete/Finn_Portret.png'),
    ('Mistret/Mistres idle.png', (20, 250, 280, 510), 'Fete/Mistret.png'),
    ('Orc normal/Orc normal normal.png', (195, 0, 525, 330), 'Fete/Orc.png'),
    ('Orc zdrobitor/orc_zdrobitor_normal.png', (60, 30, 320, 290), 'Fete/Zdrobitor.png'),
    ('Orc aruncator/orc_aruncator_normal.png', (35, 65, 285, 315), 'Fete/Aruncator.png'),
    ('Orcul la toba/orc_toba_normal.png', (90, 15, 490, 415), 'Fete/Tobosar.png'),
]

# generated images: (file in Surse/Interfata/generate, path under Assets/Art/Interfata)
GENERATE = [
    ('lovitura_scut.png', 'Iconite/LovituraScut.png'),
    ('taietura_larga.png', 'Iconite/TaieturaLarga.png'),
    ('garda.png', 'Iconite/Garda.png'),
    ('strigat.png', 'Iconite/Strigat.png'),
    ('contraatac.png', 'Iconite/Contraatac.png'),
    ('ochiul_dragonului.png', 'Iconite/OchiulDragonului.png'),
    ('lacat.png', 'Iconite/Lacat.png'),
    ('cristal_a.png', 'Iconite/Cristal.png'),
    ('vreme_senin.png', 'Vreme/Senin.png'),
    ('vreme_ceata.png', 'Vreme/Ceata.png'),
    ('vreme_ploaie.png', 'Vreme/Ploaie.png'),
    ('vreme_torentiala.png', 'Vreme/Torentiala.png'),
    ('stare_sangerare.png', 'Stari/Sangerare.png'),
    ('stare_ametit.png', 'Stari/Ametit.png'),
    ('medalion.png', 'Panou/Medalion.png'),
    ('disc_b.png', 'Ceas/Disc.png'),
    ('rama_ceas_a.png', 'Ceas/Rama.png'),
    ('sange_a.png', 'Efecte/Sange.png'),
    ('urma_sabiei.png', 'Efecte/Urma.png'),
    ('crit.png', 'Efecte/Crit.png'),
    ('panou_a.png', 'Panou/PanouJos.png'),
    ('buton.png', 'Panou/Placa.png'),
    ('tesatura.png', 'Panou/Tesatura.png'),
    # the third round (13 December 2026), in the style of the author's mockup
    ('m_sectiune.png', 'Panou/Sectiune.png'),
    ('steag_drapat.png', 'Panou/Steag.png'),   # the same banner, draped over the panel's rim (asked by the author, 14 December 2026; the old one: m_steag.png)
    ('m_rama_abilitate.png', 'Panou/RamaAbilitate.png'),
    ('m_buton.png', 'Panou/ButonActiune.png'),
    ('m_bara_rand.png', 'Panou/BaraRand.png'),
    ('m_fereastra.png', 'Panou/Fereastra.png'),
    ('m_fereastra_rosie.png', 'Panou/FereastraRosie.png'),
    ('m_inel_aur.png', 'Panou/InelAur.png'),
    ('m_inel_rosu.png', 'Panou/InelRosu.png'),
    ('ab_lovitura.png', 'Abilitati/Lovitura.png'),
    # Vale's 4 abilities: the author's icons (ink drawing on old parchment, made in ChatGPT, 13 December 2026), in place
    # of the painted ones (ab_*.png, still in the folder)
    ('iconita_impunsatura.png', 'Abilitati/Impunsatura.png'),
    ('iconita_lovitura_scut.png', 'Abilitati/LovituraScut.png'),
    ('iconita_taietura_larga.png', 'Abilitati/TaieturaLarga.png'),
    ('iconita_garda.png', 'Abilitati/Garda.png'),
    ('ab_strigat.png', 'Abilitati/Strigat.png'),
    ('ab_contraatac.png', 'Abilitati/Contraatac.png'),
    # Roderick's and Elian's abilities: the author's icons (ChatGPT, 13 December 2026), kept with their characters
    ('../../Roderick/roderick_iconita_lovitura.png', 'Abilitati/Roderick_Lovitura.png'),
    ('../../Roderick/roderick_iconita_strapungerea.png', 'Abilitati/Roderick_Strapungere.png'),
    ('../../Roderick/roderick_iconita_riposta.png', 'Abilitati/Roderick_Riposta.png'),
    ('../../Roderick/roderick_iconita_strigatul_strajii.png', 'Abilitati/Roderick_Strigat.png'),
    ('../../Elian/elian_iconita_vindecarea.png', 'Abilitati/Elian_Vindecarea.png'),
    ('../../Elian/elian_iconita_lumina_orbitoare.png', 'Abilitati/Elian_LuminaOrbitoare.png'),
    ('../../Elian/elian_iconita_scutul_de_lumina.png', 'Abilitati/Elian_ScutulDeLumina.png'),
    ('../../Elian/elian_iconita_razele_arzatoare.png', 'Abilitati/Elian_RazeleArzatoare.png'),
    ('../../Bram/bram_iconita_lovitura_de_topor.png', 'Abilitati/Bram_LovituraDeTopor.png'),
    ('../../Bram/bram_iconita_despicatura.png', 'Abilitati/Bram_Despicatura.png'),
    ('../../Bram/bram_iconita_zidul.png', 'Abilitati/Bram_Zidul.png'),
    ('../../Bram/bram_iconita_mana_de_fierar.png', 'Abilitati/Bram_ManaDeFierar.png'),
    ('../../Kaia/kaia_ember_iconita_glaive_ul.png', 'Abilitati/KaiaEmber_Glaive.png'),
    ('../../Kaia/kaia_ember_iconita_saltul_lui_ember.png', 'Abilitati/KaiaEmber_Saltul.png'),
    ('../../Kaia/kaia_ember_iconita_ragetul_lui_ember.png', 'Abilitati/KaiaEmber_Raget.png'),
    ('../../Kaia/kaia_ember_iconita_semnul_vanatoarei.png', 'Abilitati/KaiaEmber_Semnul.png'),
    ('../../Finn/finn_iconita_cutitul_aruncat.png', 'Abilitati/Finn_CutitulAruncat.png'),
    ('../../Finn/finn_iconita_cutitele_gemene.png', 'Abilitati/Finn_CutiteleGemene.png'),
    ('../../Finn/finn_iconita_pas_in_umbra.png', 'Abilitati/Finn_PasInUmbra.png'),
    ('../../Finn/finn_iconita_cutitul_otravit.png', 'Abilitati/Finn_CutitulOtravit.png'),
    ('ab_ochiul_dragonului.png', 'Abilitati/OchiulDragonului.png'),
    # the bottom panel's decorations, gold engraved on its slate (asked by the author, 14 December 2026): the mages' tower
    # of Wall II, an Oath Pillar of Wall III, the Sol Library, a dragon's eye
    ('decor_turnul_magilor.png', 'Decor/TurnulMagilor.png'),
    ('decor_stalpul_juramantului.png', 'Decor/StalpulJuramantului.png'),
    ('decor_biblioteca_sol.png', 'Decor/BibliotecaSol.png'),
    ('decor_ochi_dragon.png', 'Decor/OchiDragon.png'),
    ('cer_senin.png', 'Cer/Senin.png'),
    ('cer_innorat.png', 'Cer/Innorat.png'),
    ('cer_furtuna.png', 'Cer/Furtuna.png'),
    ('cer_noapte.png', 'Cer/Noapte.png'),
]

# sheets of several icons, split along their empty rows and columns: (file, [names in reading order])
FOI = [
    ('m_actiuni.png', ['Iconite/Apara.png', 'Iconite/SchimbaLocul.png', 'Iconite/FugiOm.png']),
    ('m_mici.png', ['Mici/Inima.png', 'Mici/Scut.png', 'Mici/Viteza.png', 'Mici/Precizie.png',
                    'Mici/Daune.png', 'Mici/Critic.png', 'Mici/Eschiva.png', 'Mici/Clepsidra.png']),
]


# light glows that must keep their soft edges: no haze clearing
FARA_CURATARE = {'urma_sabiei.png', 'cristal_a.png', 'disc_b.png', 'tesatura.png', 'cer_senin.png', 'cer_innorat.png',
                 'cer_furtuna.png', 'cer_noapte.png', 'ab_lovitura.png', 'ab_impunsatura.png', 'ab_lovitura_scut.png',
                 'ab_taietura_larga.png', 'ab_garda.png', 'ab_strigat.png', 'ab_contraatac.png', 'ab_ochiul_dragonului.png'}


def curata(im, alpha=140, light=185):
    a = np.array(im.convert('RGBA'))
    haze = (a[:, :, 3] < alpha) & (a[:, :, :3].min(axis=2) > light)
    a[haze, 3] = 0
    return Image.fromarray(a)


def taie(im, threshold=8):
    a = np.array(im)[:, :, 3]
    ys, xs = np.nonzero(a > threshold)
    if len(xs) == 0:
        return im
    return im.crop((xs.min(), ys.min(), xs.max() + 1, ys.max() + 1))


def fara_culori_ascunse(im, prag=8, pasi=64):
    """Act 1's items keep bright colours under pixels that are (almost) transparent. Drawn smaller and compressed, those
    colours come out at the edge (a yellow line along the sword's blade, in the inventory). They take the colour of the
    nearest pixel that is seen; how transparent each is stays, so what is seen stays."""
    a = np.array(im.convert('RGBA'))
    stiut = a[:, :, 3] > prag
    for _ in range(pasi):
        if stiut.all() or not stiut.any():
            break
        nou = stiut.copy()
        for muta in ((0, 1), (0, -1), (1, 0), (-1, 0)):
            de_aici = np.roll(stiut, muta, (0, 1)) & ~nou
            a[de_aici, :3] = np.roll(a[:, :, :3], muta, (0, 1))[de_aici]
            nou |= de_aici
        stiut = nou
    return Image.fromarray(a)


def salveaza(im, rel):
    path = os.path.join(OUT, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    im.save(path)
    print(f'  {rel} {im.size[0]}x{im.size[1]}')


def segmente(proiectie, prag=0, gol=6):
    """The runs of a projection above a threshold, joined over gaps shorter than gol."""
    runs, start = [], None
    for i, v in enumerate(proiectie):
        if v > prag and start is None:
            start = i
        elif v <= prag and start is not None:
            runs.append([start, i])
            start = None
    if start is not None:
        runs.append([start, len(proiectie)])
    joined = []
    for r in runs:
        if joined and r[0] - joined[-1][1] < gol:
            joined[-1][1] = r[1]
        else:
            joined.append(r)
    return [r for r in joined if r[1] - r[0] > 8]


def imparte(im):
    """The icons of a sheet, in reading order: rows by the empty rows between them, then icons by the empty columns."""
    a = np.array(im)[:, :, 3] > 40
    out = []
    for y0, y1 in segmente(a.sum(axis=1), gol=20):
        for x0, x1 in segmente(a[y0:y1].sum(axis=0), gol=20):
            out.append(taie(im.crop((x0, y0, x1, y1))))
    return out


def panou_fara_tinte(im):
    """The bottom panel's frame without the small gold diamonds in the middle of its top and bottom edges (a stretched
    frame would stretch them too): each is covered with the plain edge beside it, and the top one is kept apart, to be
    put back unstretched."""
    a = np.array(im)
    h, w = a.shape[:2]
    cx, lat, inalt = w // 2, 26, 40
    # the diamond: gold pixels of the top-middle, filled across each row between its outermost gold pixels
    reg = a[0:inalt, cx - lat:cx + lat].copy()
    r, g, b = reg[:, :, 0].astype(int), reg[:, :, 1].astype(int), reg[:, :, 2].astype(int)
    aur = (r > 110) & (r - b > 45) & (reg[:, :, 3] > 100)
    masca = np.zeros_like(aur)
    for y in range(inalt):
        xs = np.nonzero(aur[y])[0]
        if len(xs) > 1:
            masca[y, xs.min():xs.max() + 1] = True
    diamant = reg.copy()
    diamant[~masca, 3] = 0
    for y0, y1 in ((0, inalt), (h - inalt, h)):
        a[y0:y1, cx - lat:cx + lat] = a[y0:y1, cx - lat - 2 * lat:cx - lat]
    return Image.fromarray(a), doar_rombul(taie(Image.fromarray(diamant)))


def doar_rombul(im):
    """Only the stud's rhombus: the rows of the frame's gold edging that run through it were taken whole, as bars on
    both sides of it, and showed as a stray line over the panel's edge (seen by the author, 17 December 2026)."""
    a = np.array(im)
    h, w = a.shape[:2]
    yy, xx = np.mgrid[0:h, 0:w]
    romb = np.abs(xx + 0.5 - w / 2) / (w * 0.31) + np.abs(yy + 0.5 - h / 2) / (h / 2) <= 1.0
    a[~romb, 3] = 0
    return taie(Image.fromarray(a))


def fereastra(rama):
    """The hole of the clock frame: the transparent pixels joined to the middle of the arch."""
    a = np.array(rama)[:, :, 3]
    h, w = a.shape
    gol = a < 40
    seen = np.zeros_like(gol)
    start = (int(h * 0.6), w // 2)
    q = deque([start])
    seen[start] = True
    while q:
        y, x = q.popleft()
        for dy, dx in ((1, 0), (-1, 0), (0, 1), (0, -1)):
            ny, nx = y + dy, x + dx
            if 0 <= ny < h and 0 <= nx < w and gol[ny, nx] and not seen[ny, nx]:
                seen[ny, nx] = True
                q.append((ny, nx))
    ys, xs = np.nonzero(seen)
    mask = np.zeros((h, w, 4), np.uint8)
    mask[seen] = (255, 255, 255, 255)
    # the disc turns about the middle of the opening's straight bottom edge, and must reach every corner of it
    cx, cy = (xs.min() + xs.max()) / 2, ys.max()
    r = np.sqrt((xs - cx) ** 2 + (ys - cy) ** 2).max()
    print(f'  window: bottom-middle at ({cx / w:.4f}, {1 - cy / h:.4f}) of the frame (x from left, y from bottom), '
          f'radius {r / w:.4f} of its width; opening {xs.min()}..{xs.max()} x {ys.min()}..{ys.max()} of {w}x{h}')
    return Image.fromarray(mask)


def iconita(im):
    """One of the author's ability icons: a palette png, its parchment at alpha 252-253 and a faint ring at 1 round it."""
    a = np.array(im)
    a[a[:, :, 3] <= 10, 3] = 0
    a[a[:, :, 3] >= 245, 3] = 255
    im = taie(Image.fromarray(a))
    return im.resize((512, round(512 * im.height / im.width)), Image.LANCZOS)   # shown at ~100 px


def decor(im):
    """One of the panel's decorations: its faint haze cleared, cut to what shows, its longer side 512 px (shown at ~200)."""
    im = taie(curata(im))
    k = 512 / max(im.size)
    return im.resize((round(im.width * k), round(im.height * k)), Image.LANCZOS)


def main():
    vn = sys.argv[1]
    ui = os.path.join(vn, 'Actul 1', 'Interfata')
    pers = os.path.join(vn, 'Actul 1', 'Personaje')
    doar_fete = len(sys.argv) > 2 and sys.argv[2] == 'fete'
    doar_iconite = len(sys.argv) > 2 and sys.argv[2] == 'iconite'
    if len(sys.argv) > 2 and sys.argv[2] == 'decor':
        print('the panel\'s decorations:')
        for src, dst in GENERATE:
            if (src.startswith('decor_') or src == 'steag_drapat.png') and os.path.exists(os.path.join(GEN, src)):
                salveaza(decor(Image.open(os.path.join(GEN, src)).convert('RGBA')), dst)
        return
    if doar_iconite:
        print('the author\'s ability icons:')
        for src, dst in GENERATE:
            if 'iconita_' in os.path.basename(src) and os.path.exists(os.path.join(GEN, src)):
                salveaza(iconita(Image.open(os.path.join(GEN, src)).convert('RGBA')), dst)
        return
    doar_iteme = len(sys.argv) > 2 and sys.argv[2] == 'iteme'
    if not doar_fete:
        print('Act 1 pieces:')
        for src, dst in ACT1:
            if doar_iteme and not dst.startswith('Iteme/'):
                continue
            im = Image.open(os.path.join(ui, src)).convert('RGBA')
            salveaza(fara_culori_ascunse(im) if dst.startswith('Iteme/') else im, dst)
    if doar_iteme:
        return
    print('faces:')
    for src, box, dst in FETE:
        cale = os.path.join(ROOT, src) if src.startswith('Surse/') else os.path.join(pers, src)   # ours, or from Act 1
        salveaza(Image.open(cale).convert('RGBA').crop(box), dst)
    if doar_fete:
        return
    print('generated:')
    pan = os.path.join(GEN, 'm_panou.png')
    if os.path.exists(pan):
        rama, diamant = panou_fara_tinte(taie(Image.open(pan).convert('RGBA')))
        salveaza(rama, 'Panou/PanouLupta.png')
        salveaza(diamant, 'Panou/Diamant.png')
    for src, nume in FOI:
        if not os.path.exists(os.path.join(GEN, src)):
            continue
        bucati = imparte(curata(Image.open(os.path.join(GEN, src)).convert('RGBA')))
        if len(bucati) != len(nume):
            print(f'  {src}: {len(bucati)} pieces, {len(nume)} names expected')
        for im, dst in zip(bucati, nume):
            salveaza(im, dst)
    for src, dst in GENERATE:
        if not os.path.exists(os.path.join(GEN, src)):
            print(f'  (missing {src})')
            continue
        im = Image.open(os.path.join(GEN, src)).convert('RGBA')
        if 'iconita_' in os.path.basename(src):
            im = iconita(im)
        elif src.startswith('decor_') or src == 'steag_drapat.png':
            im = decor(im)
        elif src == 'medalion.png':   # a faint tan haze all round the ring, and a whiter band along its top edge
            a = np.array(im)
            a[a[:, :, 3] < 60, 3] = 0
            im = taie(curata(Image.fromarray(a), alpha=100, light=200))
        else:
            im = taie(im if src in FARA_CURATARE else curata(im))
        salveaza(im, dst)
        if dst == 'Ceas/Rama.png':
            salveaza(fereastra(im), 'Ceas/Fereastra.png')


if __name__ == '__main__':
    main()
