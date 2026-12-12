"""Puts the fight interface's images into Assets/Art/Interfata: pieces of the Act 1 interface (copied as they are, the
author allowed it), faces cut from Act 1 portraits, and the images generated for Act 2 (Surse/Interfata/generate),
with their faint haze cleared and cut to their visible part. It also makes the clock's window: the hole inside the
clock frame, as a white mask the size of the frame, and prints where the disc's centre and edge fall in it.

Usage (from the project folder):
  python Tools/img/pregateste_interfata.py "<folder Fangs&Honor Visual Novel>"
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
]


# light glows that must keep their soft edges: no haze clearing
FARA_CURATARE = {'urma_sabiei.png', 'cristal_a.png', 'disc_b.png'}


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


def salveaza(im, rel):
    path = os.path.join(OUT, rel)
    os.makedirs(os.path.dirname(path), exist_ok=True)
    im.save(path)
    print(f'  {rel} {im.size[0]}x{im.size[1]}')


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


def main():
    vn = sys.argv[1]
    ui = os.path.join(vn, 'Actul 1', 'Interfata')
    pers = os.path.join(vn, 'Actul 1', 'Personaje')
    print('Act 1 pieces:')
    for src, dst in ACT1:
        salveaza(Image.open(os.path.join(ui, src)).convert('RGBA'), dst)
    print('faces:')
    for src, box, dst in FETE:
        salveaza(Image.open(os.path.join(pers, src)).convert('RGBA').crop(box), dst)
    print('generated:')
    for src, dst in GENERATE:
        im = Image.open(os.path.join(GEN, src)).convert('RGBA')
        if src == 'medalion.png':   # a faint tan haze all round the ring
            a = np.array(im)
            a[a[:, :, 3] < 60, 3] = 0
            im = taie(Image.fromarray(a))
        else:
            im = taie(im if src in FARA_CURATARE else curata(im))
        salveaza(im, dst)
        if dst == 'Ceas/Rama.png':
            salveaza(fereastra(im), 'Ceas/Fereastra.png')


if __name__ == '__main__':
    main()
