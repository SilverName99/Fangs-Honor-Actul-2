# Kaia: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă (pe jos, varianta din Groapă)

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `kaia_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Kaia & Ember/Pe jos/vanatoare_pejos_idle.png`, 601×849), adusă la RGBA. E referința.
- `kaia_idle_gen.png` (1760×2352): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 3:4, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same hooded woman with the same face mask, the same brown hooded cloak, belts, bracers, trousers and boots, the same ring-shaped bladed glaive in her right hand at the same angle, the same left hand stretched forward, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing right. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet, the whole glaive inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `kaia_idle.png` (1189×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Kaia/kaia_idle_gen.png Surse/Kaia/kaia_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `kaia_lupta.rig.json`: 12 oase și 5 bucăți: capul cu gluga și masca, brațul întins spre inamic (cel din spate, desenat în spatele pelerinei), cele două picioare și trunchiul cu haina, cu brațul dinspre noi și glaiva. Glaiva e un inel prin care se vede haina, așa că rămâne pe trunchi, odată cu brațul care o ține. Completările: gâtul sub glugă, umărul brațului întins sub pelerină, coapsele sub haină.
- `kaia_lupta_idle.txt`: animația (1,5 s). Corpul coboară 9 px și își mută puțin greutatea în față (stă larg, gata de salt), tălpile rămân pe loc, pieptul respiră, capul se mișcă puțin, iar mâna întinsă se leagănă.
- `kaia_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 232: Kaia are ~6,9 unități. **Ales de Claude**: are capul desenat mic (cu glugă și mască); potrivită după cap (de la ochi la bărbie, ~77 px pe desen), ar fi ieșit cu o treime mai înaltă decât Vale, așa că e potrivită după statură, cam cât Vale.

**Ce iese în Unity:** `Assets/Art/Personaje/Kaia/`: `Kaia.psb`, `Kaia_Stat.anim`, `Kaia.controller` și `Kaia.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Kaia/kaia_lupta.rig.json _teste/kaia/bucati
python Tools/rig/rig_mesh.py _teste/kaia/bucati _teste/kaia/kaia_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/kaia/bucati Assets/Art/Personaje/Kaia/Kaia.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Kaia
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Kaia.psb\", 232]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Kaia.psb\", \"_teste/kaia/kaia_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Kaia/kaia_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Kaia/kaia_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Kaia.psb\", \"$R/Kaia.prefab\", \"$R/Kaia.controller\"]"
```

**Contururile și oasele** le-a trasat Claude; se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Kaia/kaia_lupta.rig.json _teste/kaia/editor_contururi.html`.

## În luptă (provizoriu)

- Fișa: `Surse/luptatori.txt` (cifre propuse de Claude și o singură abilitate, Glaiva (o aruncă spre un inamic, oriunde ar fi); **de hotărât** de autor).
- Imaginile de lovitură: pozele de atac și lovit din Actul 1 (`kaia_atac_act1.png`, `kaia_lovit_act1.png`), puse pe aceeași pânză cu `Tools/img/lovituri_act1.py` (vezi `Surse/lovituri.txt`). Se generează din nou, întregi, după ce autorul le aprobă pe cele ale lui Vale și ale lupului.
- Fața și portretul: din `Kaia normala.png` (`Tools/img/pregateste_interfata.py`), aceleași ca la Kaia & Ember. Kaia pe jos și Kaia & Ember sunt aceeași persoană: în grup intră doar una.

## Kaia călare pe Ember: statul în luptă

Cerut de autor (13 decembrie 2026), ca la Kaia pe jos; aici e ceva mai mult de lucru: tigrul are patru picioare, iar Kaia stă în șa.

**Sursa:**
- `kaia_ember_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Kaia & Ember/Kaia & Ember idle.png`, 719×469), adusă la RGBA.
- `kaia_ember_idle_gen.png` (2496×1664): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 3:2, 1,5 credite). Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same woman warrior with the same blue-plumed helmet and blue and silver armor, riding the same large orange striped saber-toothed tiger with the same green mane, the same armored saddle and leg armor, the same ring-shaped bladed glaive raised in her hand, the same pose of the tiger's legs, head and tail, the same pose of the arms, legs and feet, the same proportions and the same side view facing right. Do not change the pose, the design or the colors. Framing: the whole tiger from its nose to the tip of its tail, all four paws, the whole rider and the whole glaive inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `kaia_ember_idle.png` (1741×1300): cea regenerată, tăiată la ce se vede și adusă la 1300 px înălțime.

```bash
python Tools/img/crop_alpha.py Surse/Kaia/kaia_ember_idle_gen.png Surse/Kaia/kaia_ember_idle.png --height 1300 --margin 12 --threshold 30
```

**Specificațiile:**
- `kaia_ember_lupta.rig.json`: 23 de oase și 11 bucăți, trasate întâi de Claude.
  - **Refăcute de autor** (14 decembrie 2026) în editorul de contururi (`Tools/rig/rig_editor.py`). A mutat toate oasele pe desen: spatele mai sus, pe linia coloanei, iar umerii, coatele și genunchii la încheieturile din desen. A trasat contururile pe marginile adevărate ale bucăților: Kaia are acum 215 puncte în loc de 17, iar brațul cu glaiva 69. Umplerile și ordinea de desenare au rămas aceleași. Claude a refăcut din ele bucățile, rețelele, PSB-ul, prefab-ul și animația de stat, cu comenzile de mai jos. Proba în luptă: fără găuri, iar respirația se mișcă lin.
  - **Pana albastră a coifului** (cerut de autor, 14 decembrie 2026): până atunci era în bucata „rest” a tigrului, deci se mișca odată cu corpul lui, nu cu capul Kaiei.
    - Acum are bucata ei, `pana`, moale pe lanțul cap → `pana1` (de la creastă în sus) → `pana2` (spre stânga) → `pana3` (în jos, până la vârf).
    - E desenată sub coif și sub trunchiul Kaiei, cu o completare sub marginea coifului, ca rădăcina să nu se vadă goală când se leagănă.
    - Oasele le-a pus întâi Claude, apoi autorul le-a mutat în editor (14 decembrie 2026). Rădăcina e acum la 772/73 și creasta la 747/23. Mijlocul penei a coborât la 701/121, de unde ultimul os cade spre vârf, la 598/211. Tot atunci autorul a potrivit pe umăr marginea de jos a conturului.
  - **Animația** (cerut de autor, 14 decembrie 2026):
    - brațul cu glaiva se îndoaie mai mult: umărul 2,6° în loc de 1,5°, iar cotul îl urmează, 2,2°;
    - pana se leagănă după cap, vârful mai mult și mai târziu (1,5°, 3°, 5,5°).
  - Ember, ca lupul: spatele (rădăcina, la șold), pieptul, gâtul, capul, coada din 3 bucăți și 4 picioare cu câte 3 oase. `a` și `b` sunt picioarele din față, `c` și `d` cele din spate; `a` și `d` sunt cele dinspre noi.
  - Kaia: trunchiul, capul cu coiful și pana, și brațul cu glaiva. Glaiva e o bucată pe antebraț, iar mâna cu frâul rămâne pe trunchi.
  - Coada e desenată peste corp, picioarele dinspre noi tot peste corp, cele din spate sub el.
  - Completările: corpul sub coadă, cap și picioarele dinspre noi, picioarele din spate sub corp, trunchiul Kaiei sub cap și braț, iar șaua sub trunchiul ei.
- `kaia_ember_lupta_idle.txt`: animația (1,8 s). Tigrul coboară 6 px din șolduri, spatele se rotește puțin în jurul lor, labele rămân pe loc, pieptul respiră, capul mârâie după corp, iar coada se leagănă, vârful mai mult. Kaia se mișcă odată cu el și își leagănă puțin trunchiul, capul și brațul cu glaiva.
- `kaia_ember_stari.txt`: Animator-ul, cu o singură stare, „Stat”.

**Mărimea:** PPU 180: ~9,7 unități lungime și ~7,2 înălțime. **Ales de Claude**: Ember are la greabăn cam 1,2 m, iar Kaia, cât Vale (~6,9 unități, adică 1,75 m), așa că tigrul iese mare. Capul Kaiei (în coif) iese cam cât pe jos. Stă pe un singur loc și se suprapune cu vecinii; **decis de autor** (14 decembrie 2026): ocupă un singur loc.

**Ce iese în Unity:** `Assets/Art/Personaje/KaiaEmber/`: `KaiaEmber.psb`, `KaiaEmber_Stat.anim`, `KaiaEmber.controller` și `KaiaEmber.prefab`.

**Refacerea** (după cea de sus, cu aceleași comenzi, schimbând numele):

```bash
python Tools/rig/rig_cut.py Surse/Kaia/kaia_ember_lupta.rig.json _teste/kaia_ember/bucati
python Tools/rig/rig_mesh.py _teste/kaia_ember/bucati _teste/kaia_ember/kaia_ember_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/kaia_ember/bucati Assets/Art/Personaje/KaiaEmber/KaiaEmber.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/KaiaEmber
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/KaiaEmber.psb\", 180]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/KaiaEmber.psb\", \"_teste/kaia_ember/kaia_ember_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Kaia/kaia_ember_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Kaia/kaia_ember_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/KaiaEmber.psb\", \"$R/KaiaEmber.prefab\", \"$R/KaiaEmber.controller\"]"
```

**În luptă:** fișa `KaiaEmber` din `Surse/luptatori.txt`, cu cele 4 abilități de mai jos. Fața e cea a Kaiei. **Kaia călare pe Ember ocupă un singur loc** (decis de autor, 14 decembrie 2026).

### Abilitățile, cu imaginile autorului (14 decembrie 2026)

Autorul le-a făcut în ChatGPT; originalele stau în `Fangs&Honor Visual Novel/Actul 2/Personaje/Kaia` și n-au fost atinse. Aici sunt copiate cu nume după regulă:

| Aici | Originalul |
|---|---|
| `kaia_ember_glaive_ul.png` | `Glaive-ul.png` (e chiar `Kaia & Ember atac.png` din Actul 1, ales de autor) |
| `kaia_ember_saltul_lui_ember.png` | `Saltul lui Ember.png` |
| `kaia_ember_ragetul_lui_ember.png` | `Răgetul lui Ember.png` |
| `kaia_ember_semnul_vanatoarei.png` | `Semnul vânătoarei.png` |
| `kaia_ember_lovit.png` | `Kaia & Ember livita.png` (tot cel din Actul 1) |
| `kaia_ember_ferit.png` | `Ferit.png` |
| `kaia_ember_cazut.png` | `Cazut.png` |
| `kaia_ember_iconita_glaive_ul.png`, `…_saltul_lui_ember.png`, `…_ragetul_lui_ember.png`, `…_semnul_vanatoarei.png` | `Iconița Glaive-ul.png`, `Iconița Saltul lui Ember.png`, `Iconița Răgetul lui Ember.png`, `Iconița Semnul vânătoarei.png` |
| `kaia_glaive.png` | `Actul 1/Personaje/Kaia & Ember/Glaive.png`: glaive-ul care zboară |

**În joc:** `python Tools/img/curata_desen.py Surse/Kaia/kaia_ember_<nume>.png Assets/Art/Lovituri/KaiaEmber_<Nume>.png --margin 4 --denoise 5` (Glaive, Saltul, Raget, Semnul, Lovit, Ferit, Cazut). Iconițele se fac cu `pregateste_interfata.py ... iconite`, în `Assets/Art/Interfata/Abilitati/KaiaEmber_*.png`. Glaive-ul din zbor și semnul vânătoarei le face `Tools/img/efecte_lumina.py`, în `Assets/Art/Efecte/Lumina/`:
- `Glaive.png` e desenul din Actul 1, tăiat la ce se vede;
- `Semn.png` e ținta din iconița Semnului (cercul și crucea, fără liniile de viteză), cu cerneala albă, ca jocul s-o coloreze în roșu.

**Mărimea**, față de desenul de pe câmp (`KaiaEmber_Stat.png`), după capul tigrului și al Kaiei. S-a potrivit automat (SIFT cu RANSAC), iar unde reperele nu s-au înțeles, cu ochiul, pe imagini puse alături:
- Glaive-ul 0,99, Saltul 1,0, Semnul 1,01, Lovit 0,98;
- Răgetul 1,15, cu glaive-ul ridicat deasupra;
- Ferit 1,2;
- Căzut 0,58 (culcat, cam cât e de lung în picioare).

**Punctele** (`palme=`): mâna din care pleacă glaive-ul (0,70/0,17), gura din care pleacă răgetul (0,88/0,55), degetul care arată (0,79/0,20).

**Abilitățile** (regulile, alese de autor; cifrele, propuse de Claude, **de hotărât**):
- **Glaive-ul**: de la mijloc sau din spate, pe oricine. Lovește inamicul ales, apoi ricoșează în cel mai apropiat neatins și încă o dată, fiecare lovit o singură dată (`ricoseu=2,0.25`). Daunele scad de fiecare dată: 0,8, apoi 0,6, apoi 0,4 din daunele ei. Vine de departe, deci nu primește ripostă.
  - Efectul: glaive-ul pleacă din mâna ei, se rotește, sare vizibil pe un arc mic de la un inamic la altul și se întoarce în mâna ei. Nu lasă altă urmă.
  - Inamicii lovesc pe rând, la 0,24 s unul după altul. La mouse se luminează toți trei.
- **Saltul lui Ember**: de oriunde, pe un inamic din față sau de la mijloc. Face daunele întregi și sângerare: 2 pe tură, 3 ture. După salt, Kaia și Ember ajung pe primul loc al liniei lor, iar cel de acolo trece în locul lor (`lafata=1`).
  - Efectul: trei zgârieturi albe de gheare peste piept, desenate peste sânge, și sângele.
- **Răgetul lui Ember**: din față sau de la mijloc, pe toți inamicii, două runde. Ei capătă starea **Îngrozit**: 15 precizie mai puțin și 15% daune mai puțin. Nu ratează (`sigur=1`).
  - Efectul: un val de aer cald pornește din gura lui și trece peste inamici; fiecare tresare când îl atinge valul. „Îngrozit” apare o singură dată.
  - Iconița stării e iconița Răgetului.
- **Semnul vânătoarei**: nu din față, pe un inamic, oriunde, două runde. El capătă starea **Vânat**: oricine îl lovește are 15 precizie și 15% daune în plus. Nu ratează.
  - Efectul: ținta roșie (din iconița autorului) coboară pe pieptul lui.
  - Pe câmp, cât ține, ținta stă deasupra capului lui și se rotește încet, cu margine închisă și o strălucire roșie. Iconița stării e cea a Semnului.

Când lovitura are 3 inamici sau mai mulți, scena îi strânge puțin, ca toți să încapă pe ecran.
