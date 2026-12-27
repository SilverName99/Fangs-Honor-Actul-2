# Grupul călare, pe drumul văzut de aproape

Făcut pe 25 decembrie 2026: Vale și Finn pe zimbrac, Fratele Elian pe murgul cu stea albă, cu oase, cu pas și cu stat pe loc.

**De văzut întâi:** `_teste/revizie/runda2/ramuri/schite/CALARE_planse.jpg`, apoi `CALARE_mers_pe_drum.gif` și `CALARE_noaptea.gif`, din același loc.

**În joc din 27 decembrie 2026** (pasul `6_01`): prefabricatele `Assets/Resources/Calare/Zimbrac_Calare` și `Cal_Calare`, puse pe drum de `Assets/Scripts/Sat/DrumulDeAproape.Calare.cs`, când grupul e din Vale, Finn și Fratele Elian și are amândouă animalele. În Unity, copitele alunecă pe drum cel mult cu câțiva pixeli, cât se așază; cât stau pe pământ, cu unul. Cum se refac, pas cu pas: `_teste/revizie/runda2/ramuri/LIPIRE_CALARE.md`, partea 1.

## Ce e aici

| Ce | Unde |
|---|---|
| Originalele generate, neatinse; macheta și schița după care s-au făcut; măștile; cererile, întocmai (`prompturi.txt`) | `generate/` |
| Desenele gata: `*_calare.png` cu călăreți, `*_gol.png` același animal fără ei | `zimbrac/`, `cal/` |
| Ce ia Unity: PSB-urile, oasele (`*.rig.txt`), pasul și statul (`*_curbe.txt`), stările, pumnul torței, scena de probă, `CurbeBuilder.cs` | `unity/` |
| Planșele: opt momente din fiecare pas, statul, încheieturile mărite, drumurile, lângă cei care merg azi pe jos, noaptea lângă o captură din joc | `planse/` |

Imaginile și PSB-urile stau doar pe PC; în git intră textele și codul.

## Desenele

- **Zimbracul e desenul tău**, întors spre dreapta: blana ruginie, coama bălană, șaua lungă cu creasta de ținte, pătura cu dungi, desaga, sulul. N-are coarne.
- **Șuvița roșie** din coama zimbracului (semnul birului, pe care jucătorul o poate lăsa) nu se vede pe drum: e prinsă pe partea lui stângă, iar aici i se vede dreapta.
- **Murgul e cel din prima iesle** a grajdurilor: blana roșcată, coama neagră, o singură stea pe frunte. Șaua și pătura albastră cu tiv auriu sunt ale grajdurilor regelui.
- **Oamenii** sunt făcuți după desenele lor de mers, după fețele lor și după A-pose; Finn, în pielea din Actul 2.
- **Mărimile sunt cele adevărate**: cocoașa zimbracului e cam la sprânceana lui Vale în picioare, greabănul murgului la bărbia lui Elian. Fețele au aceeași mărime ca la cei care merg pe jos.
- **De ce animalul și călăreții într-o singură imagine**, și nu lipiți: așa stau cu adevărat în șa, cu hățul în pumn și cu aceeași lumină. Apoi aceeași imagine a fost refăcută fără ei, ca să fie pictat și ce acopereau.

Îndreptate din cod, după generare: al treilea cuțit al lui Finn, care lipsea; brâul de frânghie al lui Elian, unde ieșise o curea cu cataramă; culoarea părului și a hainelor, ca în desenele lor de mers.

Au costat 5,5 credite din cele 13 ale părții: 2 + 2 desenele, 0,75 + 0,75 aceleași fără călăreți. Toate patru au ieșit din prima.

## Oasele și pașii

| | Zimbracul | Murgul |
|---|---|---|
| Bucăți / oase | 10 / 43 | 9 / 39 |
| Pixeli pe unitate | 236 | 212 |
| Un pas întreg | 1,8 s | 1,9 s |
| Cât stă o copită pe pământ | 65% din pas | 63% |
| Statul pe loc | 9 s | 8,5 s |

- **Pasul e în patru bătăi:** spate aproape, față aproape, spate departe, față departe. Copitele nu alunecă la viteza grupului (2,254 unități pe secundă). Capul coboară când calcă un picior din față.
- **Fiecare picior** are omoplatul sau coapsa înăuntrul trupului și încă trei bucăți sub el. Sus se îndoaie odată cu trupul, deci nu se vede nicio tăietură. Cele de departe sunt cele de aproape, mai întunecate.
- **Pătura de sub șa** stă întreagă: umărul alunecă pe sub ea și nu-i ascunde colțul din față.
- **Călăreții** se leagănă cu o jumătate de bătaie în urma spinării; Finn, puțin mai târziu decât Vale. La Elian se mișcă și poalele, și cordonul.
- **Statul pe loc:** răsuflă, bat o dată din coadă, mișcă o ureche. Zimbracul saltă o vreme o copită din spate. Murgul stă cu un picior odihnit pe vârf și apoi se lasă pe el; Elian se uită la gâtul lui.

Pașii sunt scriși ca numere, de `calare.py`, fiindcă unealta de mers a jocului (`AnimBuilder`) știe doar de două picioare. `CurbeBuilder.cs` doar le trece într-un clip.

## Noaptea

- **Torța o ține Vale**, în mâna de pe coapsă, care era desenată deja strânsă. Finn stă chiar în spatele lui, iar Fratele Elian are amândouă mâinile pe hăț.
- **Cât e de aplecată** (33 de grade): flacăra rămâne în urma celui care merge. Mai dreaptă, i-ar trece lui Vale peste gât și bărbie; mai culcată, ar arde în coama zimbracului.
- **Cât luminează:** la fel de tare ca torțele de pe jos, dar mai departe (10 unități, nu 4,5), fiindcă arde mai sus și e singura. Ajunge la drum și la capul murgului. Fratele Elian, mai în urmă, se vede în lumina nopții.
- **Lumina din planșe e cea din joc**, măsurată pe capturi din el (`proba_lumina.py`). Cei cinci care merg azi pe jos, desenați la fel, ies ca în captura de la ora 22: `planse/noapte_ca_in_joc.jpg`.

## Refacerea

Din rădăcina proiectului, cu Python-ul din `_teste/revizie/GHID_IMPLEMENTARE.md`:

```bash
python Surse/Calare/construieste.py               # din zimbrac/ și cal/: bucățile, PSB-urile, oasele, pașii, pumnul
python Surse/Calare/construieste.py --desene      # la fel, dar pornește de la generate/ (rescrie zimbrac/ și cal/)
python Surse/Calare/planse.py mers drum           # planșele, câte vrei; toate, cam șase minute
python Surse/Calare/proba_lumina.py               # lumina jocului, măsurată pe capturi, și noaptea alături de el
```

**Dacă repictezi ceva**, pictează peste `zimbrac/zimbrac_calare.png` sau `cal/cal_calare.png` (2048 × 2048, fără să muți nimic), rulează prima comandă, apoi pașii din Editor. A doua comandă ar șterge ce ai pictat.

| Fișierul | Ce face |
|---|---|
| `unelte.py` | măști, blană continuată, umbre |
| `pregateste.py` | de la original la desenul gata, cu ce s-a îndreptat |
| `zimbrac_bucati.py`, `cal_bucati.py` | tăierea; ce e ascuns sub fiecare bucată e pictat |
| `zimbrac.py`, `cal.py` | oasele, cât ține fiecare, pasul, statul |
| `calare.py` | mersul în patru picioare, rețelele, fișierele pentru Unity |
| `drum.py`, `planse.py` | drumurile jocului cu grupul pe ele, fără Unity: straturile, lumina orei, torța cu flacăra ei |
| `proba_lumina.py` | de unde știm că lumina e cea din joc |

## Verificat și neverificat

- **Verificat aici:** copitele stau pe loc (sub o zecime de pixel); nicio încheietură nu iese din loc; fiecare animal are patru picioare care ajung la pământ; tălpile stau în scări, hățul ajunge în pumn; nu se văd găuri nici pe fond magenta. `CurbeBuilder.cs` se compilează.
- **Nu s-a rulat nimic în Unity.** În planșele de noapte lipsesc stelele, iar torța nu pâlpâie.
- `*_gol.png` sunt imagini întregi, cu șaua goală. În PSB, trupul are sub călăreți umbră pictată, deci nu se pot stinge doar oamenii.
