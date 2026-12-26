# Bram: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `bram_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Bram Emberforge/Bram idle.png`, 589×792), adusă la RGBA. E referința.
- `bram_idle_gen.png` (1760×2352): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 3:4, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same stocky bearded blacksmith, the same face and bandana, the same rolled-up shirt, leather apron with tools and trousers, the same boots, the same big axe held across his body in both hands at the same angle, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing right. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet, the whole axe inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `bram_idle.png` (1174×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Bram/bram_idle_gen.png Surse/Bram/bram_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `bram_lupta.rig.json`: 14 oase și 10 bucăți: capul (cu basmaua, barba și coada din barbă), capetele basmalei de la ceafă, toporul (fierul, coada, capătul și inelul cârpei), cele două mâini, antebrațul de sus, cârpa, trunchiul (cu brațele de sus și șorțul) și cele două picioare, care urcă sub șorț. Completările: gâtul sub barbă, coapsele sub șorț, părul sub capetele basmalei, mâneca de sus sub coadă și sub pumn, corpul sub antebrațul de sus.
  - **Toporul și brațele** (cerut de autor, 13 decembrie 2026): toporul are osul lui (`topor`), cu pivotul în mâna de jos. Mâna de jos e pe el, iar pumnul de sus e pe `mana_f`, copilul lui, deci amândouă rămân pe coadă. Palmele sunt desenate peste coadă, ca degetele s-o cuprindă. Antebrațul de sus (`brat_f`) urmează pumnul cu atât mai puțin cu cât e mai departe de încheietură (`blends`, pe 150 px). Brațul de sus e îndoit spre noi, așa că o încheietură prinsă prin IK ar fi făcut cotul să sară.
  - Sub topor, mâna de jos și cârpă, șorțul își ia partea ascunsă din `bram_idle_fara_topor.png`, dar numai unde e corpul în spate (`hidden_from.polygon`), nu sub fierul din aer.
  - Cârpa (cerut de autor, 13 decembrie 2026: mai multă mișcare la fiecare) are două oase din inelul de la coada toporului (`carpa1`, `carpa2`, pe topor). E tăiată după luminozitate, fiindcă e mult mai deschisă decât șorțul, și își ia cu ea marginea de 4 px, estompată (`feather`).
  - Desenul fără topor, mână și cârpă e refăcut cu `Tools/img/umple_textura.py`: din petice de șorț și cămașă, fără brațe, barbă, uneltele din buzunar și sforile cârpei (`bram_umplere.json`), cu fierul lăsat neumplut și lumina potrivită cu a pânzei din jur (`--light 8`).
  - Capetele basmalei sunt o bucată pe osul lor (`basma`), din nodul de la ceafă.
- `bram_lupta_idle.txt`: animația (1,8 s). Corpul greu coboară 6 px și își mută greutatea 10 px în față, pe piciorul din față: piciorul din spate (dreptul lui) e aproape întins, deci o coborâre dreaptă i-ar îndoi genunchiul mult (13°); așa se îndoaie ~7° (cerut de autor). Cizmele rămân pe loc, pieptul respiră, trunchiul (cu toporul) se apleacă puțin, iar capul cu barba urmează cu mică întârziere. Toporul se rotește 1,5° în jurul mâinii de jos, deci fierul urcă și coboară, puțin după corp. Cârpa se leagănă după topor, iar capetele basmalei după cap, puțin mai târziu, cu o a doua legănare mică de două ori pe buclă.
- `bram_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 238, ca fața (de la ochi la bărbie, ~100 px pe desen, bărbia sub barbă) să fie cât a lui Vale în luptă (0,42 unități). Bram are ~6,7 unități: mai scund și mai lat decât Roderick.

**Ce iese în Unity:** `Assets/Art/Personaje/Bram/`: `Bram.psb`, `Bram_Stat.anim`, `Bram.controller` și `Bram.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/img/umple_textura.py Surse/Bram/bram_lupta.rig.json carpa,topor,mana_s Surse/Bram/bram_idle_fara_topor.png --regions Surse/Bram/bram_umplere.json --near 0.002 --light 8
python Tools/rig/rig_cut.py Surse/Bram/bram_lupta.rig.json _teste/bram/bucati
python Tools/rig/rig_mesh.py _teste/bram/bucati _teste/bram/bram_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/bram/bucati Assets/Art/Personaje/Bram/Bram.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Bram
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Bram.psb\", 238]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Bram.psb\", \"_teste/bram/bram_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Bram/bram_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Bram/bram_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Bram.psb\", \"$R/Bram.prefab\", \"$R/Bram.controller\"]"
```

**Contururile și oasele** le-a trasat Claude, iar autorul le-a mutat apoi în editor (13 decembrie 2026): a pus din nou scheletul și contururile capului, basmalei, cârpei și picioarelor. Toporul, mâinile și antebrațul de sus le-a adăugat Claude după aceea, iar autorul le-a tras apoi strâns în editor: mâinile, pumnul de sus, coada, capătul și inelul, plus osul toporului și încheietura de sus. Ca sforile cârpei și vârful ei să nu se estompeze, miezul cârpei (`feather.core`) le cuprinde și pe ele. Mâneca e completată și sub partea de sus a pumnului, până unde e mânecă în spate, nu aer. Sub tivul șorțului și sub cizme, desenul avea un abur alb aproape transparent, care în joc se vedea ca o pată alb-gri (văzut de autor); `haze_clean` îl scoate la tăiere. Coapsa din spate e completată sub șorț doar până la vreo 50 px de marginea lui din stânga (lângă tiv urmează colțul șorțului), fiindcă la îndoirea genunchiului coapsa se mută până la ~30 px și ieșea pe lângă șorț (văzut de autor). Editorul: `python Tools/rig/rig_editor.py Surse/Bram/bram_lupta.rig.json _teste/bram/editor_contururi.html`.

## Pe drum

Cerut de autor (23 decembrie 2026): Bram merge și el, pe drumul văzut de aproape, când e în grup. Făcut în tura de noapte (24 → 25 decembrie 2026), întâi fără Unity; **în joc din 25 decembrie 2026** (importul, codul și scenele: `Surse/Revizie25dec/mers/UNITY.md`). Cum arată: `Surse/Revizie25dec/mers/planse/` (`bram_mers.gif`, `cinci_in_mers.jpg`, `grup_pe_drum.jpg`).

**Desenele** (cum s-au generat: `Surse/Revizie25dec/mers/README.md`), curățate de `curata_desene.py`, de acolo, pe aceeași pânză, fără marginea albăstruie și fără ceața din jur:
- `bram_mers.png` (1060×1600): mersul, în poza de contact, din lateral, spre dreapta, fără topor.
- `bram_odihna.png` (1041×1600): statul pe loc, din trei sferturi. Nitul de pe cureaua din dreapta era o gaură prin care se vedea fundalul: e copiat de pe cealaltă curea.

**Specificațiile** (oasele și contururile, trasate de Claude):
- `bram_mers.rig.json`: 24 de oase, 13 bucăți: capul, capetele basmalei, cele două brațe, șorțul (în față și colțul din spate), cârpa din inel, uneltele, sforile, capătul curelei, cele două picioare și trunchiul.
  - **Uneltele din buzunar** (ciocanul și cleștele) stau pe osul șorțului, deci merg cu el și nu se mișcă în buzunar.
  - **Vârful bocancului are osul lui**, ca la Roderick: se îndoaie 50° când împinge.
  - **Ce e ascuns:** șorțul de sub cârpă și unelte e refăcut din petice de piele (`bram_mers_fara_carpa.png`, cu `umple_textura.py` și `bram_mers_umplere.json`); coapsele, colțul șorțului și cămașa de sub brațul apropiat sunt pictate în `bram_mers_ascuns_*.png`, cu `ascunse.py`.
- `bram_odihna.rig.json`: 17 oase, 7 bucăți; șorțul e una singură, cu tot ce e pe el. Cămașa de sub brațul apropiat: `bram_odihna_ascuns.png`. Ea și antebrațul din spate se opresc, sub ce le acoperă, pe marginea lor (`feather`). Verificat pe magenta: `bram_odihna_cadre.jpg`. Editorul de contururi păstrează `feather`, dar nu-l arată: dacă muți conturul de lângă el, mută-l și pe el, în fișier.

**Animațiile** (alese de Claude):
- `bram_mers_walk.txt`: merge scund, lat și apăsat, cu pas mai scurt (440 px, 1,71 unități; Finn 1,90) și mai des (1,3 pași pe secundă; bucla, 1,51 s). Trunchiul se leagănă o dată la doi pași, capul rămâne drept, iar șorțul merge cu coapsele (până la 7°). Corpul urcă și coboară 16 px, genunchiul stă îndoit 27–34° cât ține corpul, iar talpa de pe pământ se abate cel mult 1,3 px de la locul ei.
- `bram_odihna_idle.txt`: statul pe loc (3 s), cu respirație rară. Corpul coboară 1,2 px (genunchii, ~4°, ca la Finn), brațele și șorțul abia se clatină.
- `bram_drum_stari.txt`: Animator-ul de drum, cu Odihna și Mers, ca la Finn. Și în luptă, pe drum, stă în Odihna.

**Mărimea:** PPU 258 la amândouă: fața iese cât a celorlalți, iar Bram are 6,15 unități, adică 0,95 din Roderick, ca în luptă (6,7 față de 7,1).

**Ce iese în Unity:** `Assets/Art/Personaje/Bram/`: `Bram_Mers.psb`, `Bram_Odihna.psb`, clipurile lor și `Bram_Drum.prefab`, cu `Bram_Drum.controller`. `Bram.prefab` din luptă rămâne neatins.

**Refacerea** (Git Bash, din rădăcina proiectului), apoi pașii 1 și 2 din `UNITY.md`:

```bash
M=Surse/Revizie25dec/mers
python $M/curata_desene.py                      # doar dacă se schimbă desenele; le face și pe ale lui Roderick
python Tools/img/umple_textura.py Surse/Bram/bram_mers.rig.json carpa,unelte Surse/Bram/bram_mers_fara_carpa.png --regions Surse/Bram/bram_mers_umplere.json --near 0.004 --light 30 --search 220,260 --patch 13
for n in mers odihna; do
  python $M/ascunse.py bram_$n
  python Tools/rig/rig_cut.py Surse/Bram/bram_$n.rig.json $M/unity/bucati/bram_$n
  python Tools/rig/rig_mesh.py $M/unity/bucati/bram_$n $M/unity/bram_$n.rig.txt
done
python Tools/rig/rig_psb.py $M/unity/bucati/bram_mers $M/unity/Bram_Mers.psb
python Tools/rig/rig_psb.py $M/unity/bucati/bram_odihna $M/unity/Bram_Odihna.psb
python $M/planse.py bram grup                   # planșele și GIF-urile, fără Unity
```

Contururile se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Bram/bram_<mers|odihna>.rig.json _teste/bram_<mers|odihna>/editor_contururi.html`.

### Torța în pumn, noaptea (făcut, 25 decembrie 2026; propus de Claude)

Noaptea, Bram merge ultimul, în penumbră: torțele erau la Vale și la Finn. Acum are și el una, în mâna dinspre noi, cea depărtată de ceilalți: lumina cade pe el și pe drumul din urmă. O ține ca ei, în pumn, la mers și la stat.

- **Pumnii**: Nano Banana 3, 2K, 16:9, cu mască doar pe mâini, 0,75 credite pentru amândoi, pe o singură foaie (`bram_pumni_nano_1.png`: statul în stânga, mersul în dreapta). Referințe: pumnul lui Vale pe gri (`Surse/Vale/vale_mers_pumn_gri.png`) și Bram cu toporul în mâini (`bram_idle.png`), pentru degetele lui. Cele două pătrate din ea sunt `bram_odihna_pumn_gri.png` și `bram_mers_pumn_gri.png`; pumnii tăiați stau în `Assets/Art/Personaje/Bram/Bram_*_Pumn.png`, cu locul lor în `bram_*_pumn.json`.
- **Cât e aplecată**: la mers, 55° în față, nu 40° ca la Vale și la Finn: antebrațul lui e mai înclinat, iar la 40° torța stătea lipită de el și ajungea cu flacăra în barbă când mâna vine în față. La stat, 40°.
- `bram_torta.txt` pune pe prefab mâna și pumnul fiecărui desen (`TortaInMana`). După `RigBuilder.Combined` pe `Bram_Drum.prefab`, se rulează din nou `PumnBuilder`. Cine ține torțe pe un drum spune rândul `torches=` din `Surse/Fundaluri/<loc>/<loc>_drum.txt`.
- Văzut fără Unity: `python Surse/Revizie25dec/mers/planse.py noapte`. Lumina și flacăra sunt măsurate pe capturile din joc: aceeași clipă, desenată din nou, diferă de captură cu 2 trepte din 255 pe Bram și cu mai puțin de una pe drum. În douăsprezece momente ale pasului, miezul flăcării rămâne pe piept; doar strălucirea ei ajunge la vârful bărbii, când mâna e în față.

```bash
B=Surse/Revizie25dec/mers/unity/bucati                 # (lungimea: 2,4 unități la PPU 258)
python Tools/img/pumn_torta.py pregateste Surse/Bram/bram_mers.rig.json $B/bram_mers mana_fata _teste/pumn/bram_mers --grip 0.55 --angle -55 --length 619
python Tools/img/pumn_torta.py pregateste Surse/Bram/bram_odihna.rig.json $B/bram_odihna mana_aproape _teste/pumn/bram_odihna --grip 0.55 --angle -40 --length 619
for n in mers odihna; do python Tools/img/pumn_torta.py extrage _teste/pumn/bram_$n Surse/Bram/bram_${n}_pumn_gri.png _teste/pumn/bram_${n}_pumn.png --wrist 20; done
unity command script run --project-path . --file Tools/unity/PumnBuilder.cs --entry PumnBuilder.Build --args '["Surse/Bram/bram_torta.txt"]'
```

> Image 1 shows, on flat grey, two paintings of the same bare right forearm of a stocky blacksmith (image 3), hanging down, its back toward us, with the open hand; across each hand lies the dark wooden handle of a torch, only laid over it. Repaint only inside the mask: close both hands. Each becomes a strong fist that firmly grips the handle, the way the fist in image 2 grips its handle: the back of the hand and the row of knuckles toward us, the four thick fingers wrapped around the handle and curling under it, the thumb closing round it from the other side, at the right; the handle passes through the fist. The handles stay exactly where they are, at exactly the same angle and thickness (…). The hands are his, as in image 3 where he grips his axe: broad, heavy, short thick fingers, big knuckles, weathered ruddy skin; the same skin colour, light, painterly brushwork and thin dark outline as the forearms in image 1; the wrist joins the forearm without a seam and keeps its width. Exactly four fingers and one thumb on each hand; nothing of the old open fingers is left hanging below: there the plain grey shows. Change nothing else. The background stays the same flat plain grey: no shadow, no glow, no text.

## În luptă

- Fișa și cele 4 abilități (Lovitura de topor, Despicătura, Zidul, Mâna de fierar, alese de autor): `Surse/luptatori.txt`. Mâna de fierar ajunge la orice aliat, oriunde ar sta (cerut de autor, 14 decembrie 2026). Cifrele sunt **de hotărât** (propuse de Claude): Lovitura de topor, daune 1,25; Despicătura, 1,3 la amândoi inamicii din față; Zidul, două runde, 4 armură în plus; Mâna de fierar, 3–5 armură refăcută, până la cea întreagă.
- Fața și portretul: din `Bram Emberforge normal.png` (`Tools/img/pregateste_interfata.py`).

### Imaginile autorului (14 decembrie 2026)

Autorul le-a făcut în ChatGPT; originalele stau în `Fangs&Honor Visual Novel/Actul 2/Personaje/Bram` și n-au fost atinse. Aici sunt copiate cu nume după regulă:

| Aici | Originalul |
|---|---|
| `bram_lovitura_de_topor.png` | `Lovitura de topor.png` |
| `bram_despicatura.png` | `Despicătura.png` |
| `bram_zidul.png` | `Zidul.png` |
| `bram_mana_de_fierar.png` | `Mâna de fierar.png` |
| `bram_lovit.png` | `Lovit.png` |
| `bram_ferit.png` | `Ferit.png` |
| `bram_cazut.png` | `Cazut.png` |
| `bram_iconita_lovitura_de_topor.png` | `Iconița Lovitura de topor.png` |
| `bram_iconita_despicatura.png` | `Iconița Despicătura.png` |
| `bram_iconita_zidul.png` | `Vintage Woodcut Axe Wielder.png` (iconița Zidului: toporul ținut orizontal, ca o barieră) |
| `bram_iconita_mana_de_fierar.png` | `Iconița Mâna de fierar.png` |

**În joc**, ca la ceilalți: `python Tools/img/curata_desen.py Surse/Bram/bram_<nume>.png Assets/Art/Lovituri/Bram_<Nume>.png --margin 4 --denoise 5` (LovituraDeTopor, Despicatura, Zidul, ManaDeFierar, Lovit, Ferit, Cazut), iar iconițele cu `pregateste_interfata.py ... iconite` (în `Assets/Art/Interfata/Abilitati/Bram_*.png`). La Mâna de fierar, curățarea scoate scânteile mici desenate lângă ciocan (le ia drept praf); scânteile vin din efectul jocului, care se mișcă.

**Mărimea** față de el pe câmp (`Bram_Stat.png`), potrivită după cap: media a două potriviri automate ale feței (SIFT cu RANSAC și după șablon, pe mai multe mărimi și unghiuri), care au ieșit apropiate. Lovitura de topor 1,08, Despicătura 1,15 (cu toporul sus), Zidul 0,99, Mâna de fierar 1,06, Lovit 1,04, Ferit 1,17. Căzut: 0,36, ca la Elian (lungimea imaginii cam cât el în picioare).

**Urmele** (cerut de autor):
- Lovitura de topor: un arc scurt (85 de grade) de sus în jos, în jurul mâinii de jos (0,66/0,56), până la tăiș (0,91/0,66);
- Despicătura: un arc mare care urcă de jos în sus pe direcția toporului, în jurul mâinii de jos (0,59/0,34), până la tăișul de sus (0,87/0,09): arcul de tăietură obișnuit, întors pe dos;
- Zidul și Mâna de fierar: niciuna.

**Efectele** (desenate în cod, fără credite; alese de Claude, cu mână liberă de la autor):
- **Zidul**: cât stă zidul, pe pământ, o linie caldă, aurie, care pleacă de la Bram înapoi pe linia lui, pe sub cei pe care îi apără, cu câteva sclipiri care aleargă pe ea (`SemnePeCamp`). În cartea luptătorului, starea „Zid: apără linia”, cu iconița Zidului. O lovitură spre cineva din spatele lui, de pe linia lui, ajunge la Bram, care apare lovit; armura în plus o ia întâi.
- **Mâna de fierar**: la fiecare din cele trei bătăi de ciocan, o sclipire pe ciocan și, pe pieptul celui a cărui armură se reface, un fulger cald și scântei de forjă care sar și cad; apoi armura lucește puțin, rece, ca oțelul proaspăt. Cifra armurii primite, în culoarea oțelului („+4”; pe el însuși, „+4 armură”).

**Căzut:** imaginea autorului, culcat, cu toporul lângă el; respiră ușor din cod (`SemnePeCamp`).
