# Fiarele Aldariei

Alese de autor pe 24 decembrie 2026: Lupul de ceață, Scorburarul, Sălămâzdra, Pietrosul. **De văzut întâi: `planse/fiarele_toate.jpg`.**

Imaginile și PSB-urile stau doar pe PC (prin `.gitignore`); în git intră textele și codul. Nimic de aici nu e încă în joc.

## Ce e aici

| Ce | Unde | De unde vine |
|---|---|---|
| Desenele gata: în picioare, cele două fapte, lovit, ferit, căzut, fața | `poze/` | generate și curățate; rețetele și creditele în `README_A.md` (lupul, Scorburarul) și `README_B.md` (Sălămâzdra, Pietrosul) |
| Originalele, neatinse | `generate/` | GPT Image 2.6 |
| Oasele: desenul, `X.rig.json`, statul (`X_idle.txt`), Animator-ul (`X_stari.txt`) | `lup_ceata/`, `scorburar/`, `salamazdra/`, `pietros/` | puse de Claude, pe desenele de mai sus |
| Ce ia Unity: `X.psb` și `X.rig.txt` | `unity/` | le face `oase.py` |
| Codul de lipit: o imagine în locul celui care stă; inamicul căzut se vede | `cod/poze_pe_camp.patch` | scris de Claude, compilat, neîncercat în joc |
| Planșele | `planse/`; oasele și mișcarea, în `planse/oase/` | `plansa.py`, `oase.py --schite` |

Cifrele, regulile și întâlnirile: `_teste/revizie/date/fiare.md`. Punerea în joc, pas cu pas: `_teste/revizie/runda2/ramuri/LIPIRE_FIARE.md`.

## Oasele

Fiarele doar stau și respiră (inamicii n-au mers), așa că fiecare desen e **o singură plasă moale**, fără tăieturi: nu are ce să se rupă în blană, în scoarță sau în ceață și nu e nimic de completat dedesubt. În plus, lupul se poate face străveziu fără să i se vadă bucățile una prin alta. La lup și la mistreț desenul e tăiat în bucăți; aici nu a fost nevoie.

Ce se îndoaie și unde e pictat în `X.rig.json`, la `paint`: un os de bază, apoi zone puse peste el, fiecare cu osul ei și cu marginea moale (`feather`, în pixeli).

| | Oase | O răsuflare | Cum stă | PPU |
|---|---|---|---|---|
| Lupul de ceață | 26 | 4,4 s | nemișcat; urechile pe rând; coada (3 oase) și ceața de pe spate, crupă și burtă (4 oase) plutesc | 266 |
| Scorburarul | 25 | 3,4 s | greu; scoarța se ridică cu răsuflarea, de la umeri spre crupă; adulmecă | 251 |
| Sălămâzdra | 22 | 2,8 s | gușa pulsează de două ori la o răsuflare; se mișcă vârful cozii | 245,6 |
| Pietrosul | 21 | 5,2 s | abia se mișcă; capul greu se leagănă din gât | 234,6 |

Verificat fără Unity: labele stau pe loc (0 px), nicio parte nu se întoarce pe dos, cele mai mari îndoiri au fost privite mărit la gât, umeri, labe și coadă.

**Refacerea**, din rădăcina proiectului (`python` cu numpy, Pillow și opencv-python):

```bash
python Surse/Fiare/oase.py toate --schite Surse/Fiare/planse/oase     # sau: lup_ceata, scorburar, salamazdra, pietros
python Surse/Fiare/plansa.py                                          # planșa cea mare
```

Dacă se schimbă un desen: `poze/X_Idle.png` se copiază peste `<nume>/<nume>_idle.png`, apoi cele două comenzi. La aceeași mărime, oasele rămân bune. La lupul de ceață nu se rulează `curata_desen.py` sau `crop_alpha.py --threshold 30`: îi taie ceața.

## Datele, cu o singură comandă

```bash
python Surse/Fiare/fiare_aplica.py .            # doar spune ce ar face
python Surse/Fiare/fiare_aplica.py . --scrie    # copiază imaginile, fețele și PSB-urile, scrie rândurile
```

Pune doar ce poate primi jocul de atunci și spune ce mai așteaptă și de ce; se rulează din nou după fiecare pas care îi lipsea. Ce e deja pus lasă cum e. Rândurile sunt cele din `fiare.md`: dacă se schimbă pagina, se schimbă și în capul lui `fiare_aplica.py`.
