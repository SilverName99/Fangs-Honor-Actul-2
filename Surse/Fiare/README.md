# Fiarele Aldariei

Alese de autor pe 24 decembrie 2026: Lupul de ceață, Scorburarul, Sălămâzdra, Pietrosul. **De văzut întâi: `planse/fiarele_toate.jpg`.**

Imaginile și PSB-urile stau doar pe PC (prin `.gitignore`); în git intră textele și codul.

**În joc, întregi** (26 decembrie 2026, pasul 5_07): desenele, oasele și marfa lor (din pasul 4_03), regulile și întâlnirile de pe drum.
- **Pe drum**: `Surse/Drum/evenimente.txt` (`lup_ceata`, `scorburar`, `salamazdra`, `pietros`), picturile în `Assets/Resources/Evenimente/<id>.png`. Scorburarul și Pietrosul vin sigur pe ocoliș (`sector_ghid=` din `Surse/Sector7/sector.txt`); lupii vin pe ceață și Sălămâzdra pe ploaie, prima dată când se potrivesc (`sigur=1`). Vorbele de după: `Assets/Resources/Drum/vorbe.txt`.
- **În luptă**: `Assets/Scripts/Lupta/Fiarele.cs`; cifrele, regulile și textele, în `Surse/luptatori.txt`. Două fiare stau o vreme în alt desen (`camp=` la abilitatea lor): Scorburarul făcut buștean și Pietrosul ridicat (`pe_camp.py` îi scoate pietricelele din aer).
- **Cât se vede un lup în ceață**: `k_InCeata` din `Assets/Scripts/Lupta/SemnePeCamp.cs` (0,48).

## Ce e aici

| Ce | Unde | De unde vine |
|---|---|---|
| Desenele gata: în picioare, cele două fapte, lovit, ferit, căzut, fața | `poze/` | generate și curățate; rețetele și creditele în `README_lup.md` (Lupul de ceață, cel ales de autor pe 25 decembrie), `README_A.md` (Scorburarul și lupul de dinainte) și `README_B.md` (Sălămâzdra, Pietrosul) |
| Originalele, neatinse | `generate/` | GPT Image 2.6 |
| Oasele: desenul, `X.rig.json`, statul (`X_idle.txt`), Animator-ul (`X_stari.txt`) | `lup_ceata/`, `scorburar/`, `salamazdra/`, `pietros/` | puse de Claude, pe desenele de mai sus; ale lupului de dinainte, în `lup_ceata/vechi/` |
| Ce ia Unity: `X.psb` și `X.rig.txt` | `unity/` | le face `oase.py` |
| Codul | `Assets/Scripts/Lupta/Fiarele.cs` (cum alege fiecare), `Assets/Scripts/Lupta/SemnePeCamp.cs` (`Poza`: o altă imagine în locul celui care stă; inamicul căzut se vede căzut), `Assets/Scripts/Interfata/InterfataLupta.Fiare.cs` (ce se scrie) | scris de Claude |
| Planșele | `planse/`; oasele și mișcarea, în `planse/oase/`. Lupul de acum e în `a2_lupul_ales.jpg`; `a_fiarele.jpg`, `a_pe_camp.jpg` și `primele_patru.jpg` îl arată încă pe cel de dinainte | `plansa.py`, `oase.py --schite` |

Cifrele, regulile și întâlnirile: `_teste/revizie/date/fiare.md`. Punerea în joc, pas cu pas: `_teste/revizie/runda2/ramuri/LIPIRE_FIARE.md`.

## Oasele

Fiarele doar stau și respiră (inamicii n-au mers), așa că fiecare desen e **o singură plasă moale**, fără tăieturi: nu are ce să se rupă în blană, în scoarță sau în ceață și nu e nimic de completat dedesubt. În plus, lupul se poate face străveziu fără să i se vadă bucățile una prin alta. La lup și la mistreț desenul e tăiat în bucăți; aici nu a fost nevoie.

Ce se îndoaie și unde e pictat în `X.rig.json`, la `paint`: un os de bază, apoi zone puse peste el, fiecare cu osul ei și cu marginea moale (`feather`, în pixeli).

| | Oase | O răsuflare | Cum stă | PPU |
|---|---|---|---|---|
| Lupul de ceață | 32 | 6 s | nemișcat; urechile înalte se întorc pe rând; coada (4 oase) și părul de pe spate, de sub burtă și de la jaret (8 oase) plutesc ca iarba sub apă | 257 |
| Scorburarul | 25 | 3,4 s | greu; scoarța se ridică cu răsuflarea, de la umeri spre crupă; adulmecă | 251 |
| Sălămâzdra | 22 | 2,8 s | gușa pulsează de două ori la o răsuflare; se mișcă vârful cozii | 245,6 |
| Pietrosul | 21 | 5,2 s | abia se mișcă; capul greu se leagănă din gât | 234,6 |

Verificat fără Unity: labele stau pe loc (0 px), nicio parte nu se întoarce pe dos, cele mai mari îndoiri au fost privite mărit la gât, umeri, labe și coadă.

**Refacerea**, din rădăcina proiectului (`python` cu numpy, Pillow și opencv-python):

```bash
python Surse/Fiare/oase.py toate --schite Surse/Fiare/planse/oase     # sau: lup_ceata, scorburar, salamazdra, pietros
python Surse/Fiare/plansa.py                                          # planșa cea mare
```

Dacă se schimbă un desen: `poze/X_Idle.png` se copiază peste `<nume>/<nume>_idle.png`, apoi cele două comenzi. La aceeași mărime, oasele rămân bune. La lupul de ceață nu se rulează `curata_desen.py` sau `crop_alpha.py --threshold 30`: îi taie părul.

## Datele, cu o singură comandă

```bash
python Surse/Fiare/fiare_aplica.py .            # doar spune ce ar face
python Surse/Fiare/fiare_aplica.py . --scrie    # copiază imaginile, fețele și PSB-urile, scrie rândurile
```

Pune doar ce poate primi jocul de atunci și spune ce mai așteaptă și de ce; se rulează din nou după fiecare pas care îi lipsea. Ce e deja pus lasă cum e. Rândurile sunt cele din `fiare.md`: dacă se schimbă pagina, se schimbă și în capul lui `fiare_aplica.py`.
