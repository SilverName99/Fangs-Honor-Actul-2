# Vale dimineata: isi strange cureaua cizmei. Face imaginile finite, uscat si pe ploaie, din originalele neatinse din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_vale.py                        vale/dimineata.png, vale/dimineata ploaie.png
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_vale.py --vezi FOLDER          si langa cele de seara, cu cifrele
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_vale.py --referinte FOLDER     referintele (cele trimise pe 25 decembrie
#                                                 erau racite putin mai tare: marginea albastra a noptii, cu totul stinsa);
#                                                 cele pentru ploaie, in FOLDER/ploaie
import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import dimineata_tabara as D                                    # noqa: E402

FETE = D.ACT1 + "/Actul 1/Personaje/Vale Lightfinder/"
# Pe ploaie, modelul a primit imaginea uscata mutata deja sub nori (sub_nori), deci originalul are aproape toata lumina buna:
# cifrele din PLOAIE (dimineata_tabara.py), facute pentru originale calde, l-ar face albastru. Cu acestea, lana cenusie are in
# joc culoarea pietrelor cenusii din luminis si de pe camp, pe ploaie.
PLOAIE = dict(ploua=True, alb=(0.98, 0.995, 1.015), lumina=1.0, culoare=1.05, zare_=0.25)


def sub_nori(a, lumina=0.97, cald=0.80, zare=0.75):
    """Un original uscat, la marimea lui, mutat in lumina zorilor cu ploaie: fara piersiciu, rece si cenusiu. E prima referinta
    pentru imaginea pe ploaie: ce nu se schimba in editare are deja culoarea buna, iar modelul pune doar mantaua si apa."""
    a = D.potoleste(D.E.curata(a), cald=cald, rece=0.5, prag=12.0)
    return D.zare(D.ton(a, lumina, 1.0, D.PLOAIE["alb"]), zare, 7.0, (150, 158, 172))


def referinte(unde):
    portret, haine = D.RAD + "/Assets/Art/Interfata/Fete/Vale_Portret.png", FETE + "Vale A pose fata.png"
    D.referinte("vale", unde, marime=(2048, 1152), fete=(portret, FETE + "Vale Lightfinder trist.png"), haine=(haine,))
    D.referinte("vale", unde + "/ploaie", marime=(2048, 1152), fete=(portret,), haine=(haine,),
                dimineata=sub_nori(D.original("vale_dimineata_gpt_1.png")))


def main():
    if len(sys.argv) > 2 and sys.argv[1] == "--referinte":
        return referinte(sys.argv[2])
    for nume, fisier, cum in (("dimineata", "vale_dimineata_gpt_1.png", {}),
                              ("dimineata ploaie", "vale_dimineata_ploaie_gpt_1.png", PLOAIE)):
        a = D.finit(D.original(fisier), **cum)
        D.salveaza(a, "vale", nume)
        if len(sys.argv) > 2 and sys.argv[1] == "--vezi":
            D.vezi("vale", a, sys.argv[2] + ("/ploaie" if cum else ""), ploua=bool(cum))


if __name__ == "__main__":
    main()
