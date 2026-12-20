"""Puts a piece of a map, painted anew (the same framing as the crop given to the model), back into the map: made the
size of its box on the map and laid over it with soft edges, so the rest stays as it was. The box is in the map's
1920×1080 pixels (the map itself may be bigger: 3840×2160).

    python Tools/img/bucata_pune.py <bucata> <harta> <harta noua> x0,y0,x1,y1 [marginea moale, px pe 1920]
    python Tools/img/bucata_pune.py Surse/Sector7/pod/zi_a.png Surse/Sector7/generate/v8_zi.png \
        Surse/Sector7/generate/v9_zi.png 440,600,800,802 14
"""
import sys

from PIL import Image, ImageDraw, ImageFilter


def main():
    bucata, harta_in, harta_out, cutie = sys.argv[1:5]
    moale = float(sys.argv[5]) if len(sys.argv) > 5 else 12.0
    harta = Image.open(harta_in).convert('RGB')
    k = harta.width / 1920
    x0, y0, x1, y1 = (float(v) for v in cutie.split(','))
    box = (round(x0 * k), round(y0 * k), round(x1 * k), round(y1 * k))
    w, h = box[2] - box[0], box[3] - box[1]
    nou = Image.open(bucata).convert('RGB').resize((w, h), Image.LANCZOS)
    m = Image.new('L', (w, h), 0)
    r = moale * k
    ImageDraw.Draw(m).rectangle([r, r, w - r, h - r], fill=255)
    m = m.filter(ImageFilter.GaussianBlur(r / 2))
    harta.paste(Image.composite(nou, harta.crop(box), m), box[:2])
    harta.save(harta_out)
    print(harta_out, harta.size)


if __name__ == '__main__':
    main()
