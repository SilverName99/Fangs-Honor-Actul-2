"""Puts Baum, painted anew from the author's arrangement, into Sector 7's map: the picture the model gave (the same
framing as baum_colaj.py's guide) is made the size of its part of the 3840×2160 map and laid only over what changed
(the village inside its walls, a little wider, the forest in the north-west corner and the old church's place), with
soft edges, so the rest of the map stays as it was.

    python Tools/img/baum_pune.py <the painted Baum> <the map it goes into> <the new map> <the arrangement>
    python Tools/img/baum_pune.py Surse/Sector7/baum_nou/zi_a.png Surse/Sector7/generate/v7_zi.png \
        Surse/Sector7/generate/v8_zi.png Surse/Sector7/baum_nou/baum.aranjare.txt
"""
import json
import sys

from PIL import Image, ImageFilter

sys.path.insert(0, 'Tools/img')
import baum_colaj as bc   # noqa: E402


def main():
    pictat, harta_in, harta_out, aranjare = sys.argv[1:5]
    harta = Image.open(harta_in).convert('RGB')
    k = harta.width / 1920
    x0, y0, x1, y1 = bc.ZONA
    cutie = (round(x0 * k), round(y0 * k), round(x1 * k), round(y1 * k))
    w, h = cutie[2] - cutie[0], cutie[3] - cutie[1]
    nou = Image.open(pictat).convert('RGB').resize((w, h), Image.LANCZOS)

    ziduri = json.load(open(aranjare, encoding='utf-8'))['ziduri']
    sat = [tuple(p) for p in bc.inlantuie(z['puncte'] for z in ziduri)]
    vechi = [[(a, b), (c, b), (c, d), (a, d)] for a, b, c, d in bc.VECHI]
    # in the guide's pixels, then the size of the map's part
    W, H = (x1 - x0) * bc.K, (y1 - y0) * bc.K
    m = bc.masca([sat, bc.PADURE] + vechi, 30, 12, W, H).resize((w, h), Image.LANCZOS)

    parte = harta.crop(cutie)
    harta.paste(Image.composite(nou, parte, m), cutie[:2])
    harta.save(harta_out)
    print(harta_out, harta.size)


if __name__ == '__main__':
    main()
