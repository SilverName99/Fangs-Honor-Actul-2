"""The food and the drink the rations are made of, the things of the camp's evening and the goods the beasts leave
(Assets/Scripts/Sat/Ratia.cs), with Act 1's item pictures (the author allowed Act 1's interface to be used as it is):
trimmed and made 256 px, into Assets/Resources/Merinde.

    python Tools/img/merinde.py
"""
import os

from PIL import Image

ACT1 = os.path.join(os.path.expanduser('~'), 'Desktop', 'Fangs&Honor Visual Novel', 'Actul 1', 'Interfata', 'iteme')
OUT = 'Assets/Resources/Merinde'
LUCRURI = {
    'Paine': 'paine.png',
    'Carne': 'carne_gatita.png',
    'Tocana': 'tocana_orz.png',
    'Ciuperci': 'ciuperci.png',
    'Apa': 'apa.png',
    'Lapte': 'quest items/lapte.png',
    'Bere': 'bere.png',
    'BlanaLup': 'blana_lup.png',
    'Piele': 'piele.png',
    'Miere': 'quest items/miere.png',   # these four: one an evening, at the camp (TreburiTabara.Rucsac.cs)
    'Alifie': 'quest items/alifie_ember.png',
    'Musetel': 'musetel.png',
    'Lumanari': 'quest items/lumanari.png',
    'Sunatoare': 'sunatoare.png',   # not a thing of the backpack: its disc by the road (DrumulDeAproape.Margine.cs)
}


def main():
    os.makedirs(OUT, exist_ok=True)
    for nume, f in LUCRURI.items():
        im = Image.open(os.path.join(ACT1, f)).convert('RGBA')
        im = im.crop(im.getbbox())
        im.thumbnail((256, 256), Image.LANCZOS)
        c = Image.new('RGBA', (256, 256))
        c.paste(im, ((256 - im.width) // 2, (256 - im.height) // 2), im)
        c.save(os.path.join(OUT, nume + '.png'))
        print(nume, im.size)


if __name__ == '__main__':
    main()
