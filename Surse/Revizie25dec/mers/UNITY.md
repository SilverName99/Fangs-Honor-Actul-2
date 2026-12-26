# Roderick și Bram pe drum: pașii din Editor

**Făcut** pe 25 decembrie 2026, în tura de noapte (pasul `2_06_mersul`): toți pașii de mai jos, în ordinea lor, cu proba din partea 7. Cifrele au ieșit ca în tabele, iar curbele, la cel mult 0,003° de cele probate fără Unity. Ce e altfel decât scrie mai jos:
- `Test_GrupMers` a fost scoasă din lista jocului construit (unealta o pune la loc dacă scena se reface);
- `UndeCapul` socotește doar ce e desenat acum, fără flacăra torței, deci peticul nu se mai potrivește întocmai cu codul;
- balonul replicii urcă dacă ar acoperi capul altcuiva (`ReplicileGrupului.PuneBalonul`).

Restul paginii rămâne pentru o refacere.

Tot ce se putea face fără Unity e făcut: desenele curățate și tăiate, oasele, rețelele, PSB-urile, mersul, statul pe loc și stările. Mai rămân importul (1–2), scena de probă (3), codul (4), scenele drumurilor (5) și proba în joc (7).

Cum trebuie să arate la sfârșit: `planse/grup_pe_drum.jpg` (la mărimea din joc) și `planse/grup_pe_drum.gif`. Cum s-au făcut: secțiunea „Pe drum” din `Surse/Roderick/README.md` și din `Surse/Bram/README.md`.

Comenzile se rulează în Git Bash, din rădăcina proiectului, cu Editorul deschis, în Edit. `python` înseamnă cel numit în `_teste/revizie/GHID_IMPLEMENTARE.md` (cu PIL, numpy și cv2): comanda simplă rămâne agățată pe PC-ul ăsta.

## 1. PSB-urile

```bash
cp Surse/Revizie25dec/mers/unity/Roderick_{Mers,Odihna}.psb Assets/Art/Personaje/Roderick/
cp Surse/Revizie25dec/mers/unity/Bram_{Mers,Odihna}.psb Assets/Art/Personaje/Bram/
```

Trei din patru (fără `Bram_Mers.psb`) și `.rig.txt`-urile lor au fost refăcute în seara de 24 decembrie: dacă au fost copiate mai devreme, se copiază din nou și se reia pasul 2.

PSB-urile rămân doar pe PC; în git intră `.meta`-urile lor. `Roderick.psb`, `Bram.psb` și prefaburile lor de luptă nu se ating.

## 2. Oasele, animațiile și prefaburile de drum

Ca la Finn, cu PPU 246 pentru Roderick și 258 pentru Bram:

```bash
U="unity command script run --project-path ."
G=Surse/Revizie25dec/mers/unity
for X in "Roderick roderick 246" "Bram bram 258"; do
  set -- $X; F=Assets/Art/Personaje/$1
  for D in "Mers mers" "Odihna odihna"; do
    P=${D% *}; p=${D#* }
    $U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$F/${1}_$P.psb\", $3]"
    $U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$F/${1}_$P.psb\", \"$G/${2}_$p.rig.txt\"]"
  done
  $U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.WalkContact --args "[\"Surse/$1/${2}_mers_walk.txt\"]"
  $U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args "[\"Surse/$1/${2}_odihna_idle.txt\"]"
  $U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Combined --args "[\"$F/${1}_Drum.prefab\", \"$F/${1}_Drum.controller\", [\"Odihna|$F/${1}_Odihna.psb|bazin|Odihna\", \"Mers|$F/${1}_Mers.psb|bazin|Mers\"]]"
  $U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$F/${1}_Odihna.anim\", \"$F/${1}_Odihneste.anim\", \"Odihna\", []]"
  $U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$F/${1}_Mers.anim\", \"$F/${1}_Merge.anim\", \"Mers\", []]"
  $U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args "[\"Surse/$1/${2}_drum_stari.txt\"]"
done
```

Ce trebuie să spună fiecare comandă:

| | Roderick mers | Roderick stat | Bram mers | Bram stat |
|---|---|---|---|---|
| `Configure`: imagini | 9 | 8 | 13 | 7 |
| `Rig`: oase / bucăți | 21 / 9 | 17 / 8 | 24 / 13 | 17 / 7 |
| `WalkContact` | 1,8034 s, pas de 500 px, 2,25 unități/s, corpul urcă 14 px | | 1,5134 s, 440 px, 2,25 unități/s, 15,6 px | |
| `Idle`: cât se îndoaie genunchii | | 3,3° și 4,4° | | 4,3° și 3,1° |
| `Combined`: înălțimea | 6,44 | 6,44 | 6,15 | 6,14 |

La `Rig` nu trebuie să apară niciun rând „position … vs expected …”. Apoi, curbele Editorului față de cele probate aici (trebuie să iasă sub 0,05°):

```bash
python Tools/rig/rig_anim.py cifre Surse/Roderick/roderick_mers_walk.txt --anim Assets/Art/Personaje/Roderick/Roderick_Mers.anim
python Tools/rig/rig_anim.py cifre Surse/Bram/bram_mers_walk.txt --anim Assets/Art/Personaje/Bram/Bram_Mers.anim
```

La sfârșit, pentru Bram, și `PumnBuilder.Build` cu `Surse/Bram/bram_torta.txt` (pumnul pe torță, 25 decembrie 2026). Roderick n-are desenul pumnului.

## 3. Scena de probă

```bash
$U --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Revizie25dec/mers/grup_mers_test.txt"]'
```

Face `Assets/Scenes/Test_GrupMers.unity`: cei cinci pe drumul prin pădure. În Play, cu panoul F2 deschis: Space îi oprește și îi pornește, 1–4 schimbă momentul zilei, V vremea. De urmărit:
- tălpile nu alunecă pe pământ;
- la oprire și la pornire, desenul nou apare lin peste cel vechi, iar capul nu sare;
- mărimile sunt ca în `planse/cinci_in_mers.jpg` și `planse/cinci_pe_loc.jpg`.

Scena e doar de probă, dar unealta o trece singură în Build Settings, ca pe Test_ElianMers și Test_FinnMers; dacă nu trebuie în jocul construit, se scoate din File > Build Profiles > Scene List.

## 4. Codul

În `Assets/Scripts/Sat/DrumulDeAproape.cs`, prin peticul de lângă PSB-uri:

```bash
git apply Surse/Revizie25dec/mers/unity/DrumulDeAproape.patch
```

E făcut pe fișierul din 24 decembrie, ora 17 (cu întrebarea de seară în `Mergi`). Compilat pe o copie, cu tot codul jocului: fără erori. Dacă nu se mai potrivește, schimbările sunt patru:
- **`LaIncarcare`**: `d.m_Grup.AddRange(mers)` devine `d.Aseaza(mers)`. Se întâmplă înainte de `Start`-ul fiecăruia, deci `TestMers` își ține minte locul cel nou.
- **`Aseaza`** (nouă): scena îi are pe toți cei care știu să meargă; ea îi stinge (`SetActive(false)`) pe cei care nu sunt în `Grupul.Membri`, îi pune pe ceilalți pe locurile scenei, în ordinea grupului, și mută tot șirul ca mijlocul lui să rămână în același loc pe ecran. Camera îl urmărește pe primul.
- **`Mijloc`** și **`AlLui`** (noi): mijlocul primelor locuri; al cui e desenul, după primul cuvânt din nume (Vale 1, Elian_Drum 2, Roderick_Drum 4).
- **`UndeCapul`**: caută omul tot prin `AlLui`. Balonul cu replica apare deci și peste capul lui Roderick sau al lui Bram; replicile lor există deja în `ReplicileGrupului`.

## 5. Scenele drumurilor

Jocul folosește patru (`sector_teren` din `Surse/Sector7/sector.txt`). Lista lor de oameni crește la cinci, apoi se refac din surse:

```bash
for f in Padure/padure Campie/campie Lanuri/lanuri Podis/podis; do
  sed -i -e 's#Finn/Finn_Drum.prefab|3|#Finn/Finn_Drum.prefab,Assets/Art/Personaje/Roderick/Roderick_Drum.prefab,Assets/Art/Personaje/Bram/Bram_Drum.prefab|5|#' \
         -e 's|^# cei din grup: Vale, Elian și Finn, .*|# cei care știu să meargă: Vale, Elian, Finn, Roderick și Bram, în ordinea asta (prefaburile se iau pe rând). În joc se văd doar cei din grup (DrumulDeAproape.Aseaza); scena jucată direct îi arată pe toți|' \
         Surse/Fundaluri/${f}_drum.txt
  $U --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args "[\"Surse/Fundaluri/${f}_drum.txt\"]"
done
```

`FundalBuilder` trebuie să spună `group: 5 x …`, `12.9 units from first to last` și `torch in Vale 1's fist; torch in Finn_Drum 3's fist; torch in Bram_Drum 5's fist`. Scenele n-au în ele nimic în afară de ce face unealta (ultima schimbare, 17 decembrie, tot din ea), deci refacerea nu pierde nimic.

Codul (4) și scenele (5) merg împreună: cu scenele noi și codul vechi, ar merge toți cinci, mereu. Cele opt `Test_Trecere*`, `Test_ElianMers` și `Test_FinnMers` rămân cu trei, cum a cerut autorul pe 16 decembrie. Dacă trecerile intră în călătorie, au nevoie și ele de cei cinci (`Surse/Fundaluri/Trecere/README.md`).

## 6. Cum merge grupul

**Ordinea** e cea din `Grupul.Membri`: Vale, Elian, Finn, apoi Roderick și Bram, cum s-au alăturat.

**Locurile** le dă aceeași așezare ca până acum (la întâmplare, sămânța 2, cam 2,9 unități între doi). Primele trei nu se schimbă, deci **cu trei oameni drumul arată exact ca azi**. Pe un ecran de 1920, de la stânga:

| Câți merg | 1 | 2 | 3 | 4 | 5 |
|---|---|---|---|---|---|
| 3 | 879 | 709 | 581 | | |
| 4 | 915 | 745 | 617 | 544 | |
| 5 | 1006 | 836 | 708 | 635 | 453 |

**Cine nu e în grup** nu se vede și nu lasă gol. Când pleacă cineva (la sătuc), scena drumului nu e deschisă; la drumul următor, `Aseaza` îi pune din nou.

**Al șaselea** (grupul are cel mult șase): când va avea desen de drum, prefabul lui se adaugă la sfârșitul rândului `group=`, cu 6 în loc de 5. Codul rămâne. Cineva fără desen de drum e sărit.

**Torțele, noaptea:** Vale, Finn și, din 25 decembrie 2026, Bram (`torches=1,3,5`, cu pumnii lor). Roderick merge lângă Finn, deci e luminat; Bram, ultimul, mergea în penumbră. Cum arată: `planse/grup_noaptea.jpg`.

## 7. Proba în joc

```bash
T=_teste/revizie/unelte/unity
$U --file $T/deschide.cs --entry DeschideScena.Baum   # după 3 și 5 a rămas deschisă o scenă de drum
$U --file $T/murdar.cs --entry Murdar.S                      # trebuie: edit Assets/Scenes/Baum.unity clean
unity command editor.playmode start --project-path .
$U --file $T/PodTest.cs --entry PodTest.Incepe               # harta Kaiei, harta sectorului
$U --file $T/SosireTest.cs --entry SosireTest.Grup --args '["Roderick", 1]'
$U --file $T/SosireTest.cs --entry SosireTest.Grup --args '["Bram", 1]'
$U --file $T/SectorTest.cs --entry SectorTest.Porneste --args '["satuc"]'
$U --file $T/SectorTest.cs --entry DrumTest.DeAproape        # nu merge cât e un eveniment deschis
$U --file $T/SosireTest.cs --entry SosireTest.Cap --args '["drum_cinci", 2500]'
```

De probat, fiecare de la un Play nou:
1. **Trei** (fără cele două rânduri cu `Grup`): ca azi, Roderick și Bram nu se văd.
2. **Patru** (doar Bram): el stă pe al patrulea loc, fără gol înaintea lui.
3. **Cinci**: ca în `planse/grup_pe_drum.jpg`; la un eveniment se opresc toți, apoi pornesc toți.
4. **Noaptea**: în scena de probă, tasta 4 (în joc, alegerea de seară de a merge mai departe prin întuneric): torțele lui Vale, Finn și Bram.
5. **Sosirea la sătuc**: în locul celor două rânduri cu `Grup`, cei doi vin ca din discuție: `$U --file $T/SosireTest.cs --entry SosireTest.DaSiCap --args '["grup=+Roderick@satuc,+Bram@satuc", "vin_amandoi", 200]'` (`Grup` îi ia fără „până la sătuc”, deci n-ar mai pleca). Apoi, pe drum, `SosireTest.Sari` cu `[0.4]`: la sosire cei doi pleacă din grup, iar la drumul următor merg iar trei.

## 8. De știut

- **Vârful cizmei e un os** (`degete_picior_fata`, `degete_picior_spate`): la ceilalți trei, cizma e o singură bucată. Constructorul n-are nevoie de nimic nou: îndoirea e scrisă în `*_mers_walk.txt`, din `tilt` și trei unde.
- Pe drum, în luptă, stau în Odihna, ca Finn (`Lupta` e în Animator, dar nicio stare n-o folosește).
- Contururile și oasele le-a trasat Claude. Autorul le poate muta în editor: `python Tools/rig/rig_editor.py Surse/Bram/bram_mers.rig.json _teste/bram_mers/editor_contururi.html` (la fel pentru celelalte trei).

**De pus în `Tools/README.md`**, după paragraful lui `rig_overlay.py` (unealta e nouă):

> `rig_anim.py <comandă> ...` arată un mers sau un stat pe loc fără Unity: aceleași curbe ca `AnimBuilder` (din aceleași fișiere), bucățile îndoite cu greutățile din `.rig.txt`. Probată pe mersul lui Vale, Elian și Finn: curbele ies ca ale Editorului (sub 0,04°).
> - `cifre`: pasul, viteza, cât se îndoaie genunchii, cât alunecă talpa; cu `--anim`, diferența față de clipul făcut de Unity;
> - `foaie`, `cadre`, `gif`: cadrele buclei, pe o foaie, separat sau în mișcare;
> - `incheieturi`: fiecare încheietură, mărită, la capetele mișcării ei;
> - `drum`: oamenii pe drumul unei scene, cum îi vede camera jocului.
