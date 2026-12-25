# Vale dimineata: isi strange cureaua cizmei. Face imaginea finita din originalul neatins din generate/.
#
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_vale.py                        vale/dimineata.png
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_vale.py --vezi FOLDER          si langa cea de seara, cu cifrele
#   python -I -X utf8 Surse/Tabara/v3/unelte/dimineata_vale.py --referinte FOLDER     referintele (cele trimise pe 25 decembrie
#                                                 erau racite putin mai tare: marginea albastra a noptii, cu totul stinsa)
import os
import sys

sys.dont_write_bytecode = True
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import dimineata_tabara as D                                    # noqa: E402

FETE = D.ACT1 + "/Actul 1/Personaje/Vale Lightfinder/"


def main():
    if len(sys.argv) > 2 and sys.argv[1] == "--referinte":
        return D.referinte("vale", sys.argv[2], marime=(2048, 1152),
                           fete=(D.RAD + "/Assets/Art/Interfata/Fete/Vale_Portret.png", FETE + "Vale Lightfinder trist.png"),
                           haine=(FETE + "Vale A pose fata.png",))
    a = D.finit(D.original("vale_dimineata_gpt_1.png"))
    D.salveaza(a, "vale")
    if len(sys.argv) > 2 and sys.argv[1] == "--vezi":
        D.vezi("vale", a, sys.argv[2])


if __name__ == "__main__":
    main()
