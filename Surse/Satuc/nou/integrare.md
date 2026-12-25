# The hamlet made like Baum: how to put it into the game

For the agent who does it, alone at the Unity Editor. Written on 25 December 2026 by the team that made the pictures; it takes the place of the notes its four stages had left here (where each of them went: the last section).

**Ready.** Every picture of the new hamlet is finished and was accepted by an independent critic: the map as an empty plain with six pieces standing on it, five close places by day and by night, a new room (the inn's hall), the people at work, the animals, fourteen portraits for the talks. Also written: the rows that place them, two small changes in the code, and a script that does the whole swap and takes it back out.

**In the game since 25 December 2026, 06:50** (step `3_01_satucul`; its report: `_teste/revizie/implementare/3_01_satucul.md`). Steps 0–7 are done and played; keep them for the way back (step 8, tried again as a trial after the changes below: it still finds everything). What the play showed and what was changed for it, in the live files and in `nou/*_nou.txt` alike:
- the well had no talk attached (its row `vorbeste=fantana|…` was missing from the map's spec);
- the morning mist still had the numbers from before Baum's was made whitish and thinner: `ceata=` 0.4–0.5 → 0.22–0.27, lower over the ground;
- the inn's sign was cut out through its rounded bottom, so slivers of it stayed behind while it swung: `decupaj=firma` now follows its edge; the manor's flag likewise; the two banners' wind was under half a pixel;
- a day cut-out goes out under its night picture (`zd.stingeZiua` in `SatBuilder.cs`), or its soft edge showed as a pale line in the dark; Baum's too;
- `PersonajSat.cs`, `ZiNoapte.cs`, `FumSat.cs`: when a view opens, the people, the picture and the fires of that hour are there at once (`OnEnable`); before, those of the hour one had left faded for a second more;
- `SemneMisiuni.cs`: on a map the „!” stands on the roof, not above it, where it fell in the yard behind;
- „Hanul e închis” on the inn's card on the map, 23–6;
- from the step's test: people and pictures go by the hour of the arrival while the walk in passes its minutes (`TimpSat.OraLocului`), a light never burns past its last hour (`LuminaSat.cs`), a sign never covers a way's plate (`SemneMisiuni.cs`), and Berta's line about the frost fits the yard too;
- part C, 1 (the music of the closed inn) is done otherwise, without touching its row: `sound_layer=<view>|<from>|<to>` in `Surse/Baum/sat.txt`;
- part C, 7 (the portraits with an emotion) is done without rewriting the talks: `chip=<talk>|<face>[|<choice>]`, at the end of `Surse/Satuc/discutii.txt`. **Whoever renames or takes out a talk or a choice (C4, C5) changes its `chip=` row too**: the builder stops and names it.

Everything is still „propus de Claude”; the author has not seen it in the game yet.

**The way:** 0 when · 1 before · 2 the swap, one command · 3 compile · 4 the pictures of the game · 5 rebuild the scene · 6 look · 7 the documents and the commit · 8 the way back. Then: **A** what to change when something does not sit well · **B** every changed line, for doing one by hand · **C** optional things · **D** what the packs C5 (the boyar's gift) and C4 (the evening at the inn) need after this · **E** when a picture has to be made again.

Three rules hold all the way:
- **No picture is ever deleted.** None is in git, so none can be brought back. The script only moves them.
- One agent at the Editor; the guide is `_teste/revizie/GHID_IMPLEMENTARE.md`.
- If a step does not give what is written here, stop there and look; do not go on to the next one. Step 8 works from any point.

All the commands are for Git Bash, from the project's root:

```bash
cd "C:/Users/axise/Desktop/Fangs&Honor Actul 2"
PY="C:/Users/axise/AppData/Local/Temp/claude/s/003104233612/scratchpad/venv/Scripts/python.exe"
N=Surse/Satuc/nou; T=_teste/revizie/unelte/unity
u() { unity command script run --timeout 120 --project-path . --file "$T/$1.cs" --entry "$2" ${3:+--args "$3"}; }
```

`PY` is the Python with PIL, numpy and cv2 which the guide names; it lives in a temporary folder and may be gone (the guide says where to read about it). `satuc_aplica.py` needs none of the three: any Python 3 runs it.

## 0. When

- **After pack `I1`** (one inventory screen, the shop at the inn), because both change the inn's talk. Test: `grep -c "marfa=hangita" Surse/Satuc/discutii.txt` gives 3. On 25 December, at 4:10, it was already in the working tree. If it is not in: add `--fara-texte` at step 2, and run the script once more, without it, after `I1`. Tried on a copy: the two go in cleanly that way.
- **Before the packs `C4`** (the evening at the inn) **and `C5`** (the boyar's gift): see part D. The index of round two (`_teste/revizie/runda2/CUPRINS.md`) puts the hamlet in round three, beside `C2` and `V1`.
- For the rest, any order. No patch waiting in `_teste/revizie/runda2/ramuri/peticele/` touches a line changed here (looked at on 25 December, 4:26). The guide wants saving and the interface first (`S`, `U1`, `K1`, `D1`).

## 1. Before

1. Nobody else's unfinished work in the files that change. This must print nothing:

   ```bash
   git status --short -- Surse/Baum/sat.txt Surse/Baum/program.txt Surse/Dialog/portrete.txt Surse/Satuc/*.txt Surse/Satuc/README.md \
     Surse/Revizie25dec/pregateste.py Surse/Revizie25dec/locuri Tools/unity/SatBuilder.cs Assets/Scripts/Sat/PersonajSat.cs Assets/Scripts/Sat/ZiNoapte.cs \
     Assets/Art/Satuc Assets/Art/Dialog Assets/Scenes/Baum.unity
   ```
2. The Editor stands in Edit, on a saved scene: `u murdar Murdar.S` → `edit Assets/Scenes/Baum.unity clean`.
3. The trial, which writes nothing:

   ```bash
   "$PY" -I -X utf8 $N/satuc_aplica.py .
   ```

   It must end with `A trial: 37 text changes, 14 files to move, 67 to copy; nothing was written.`
   - A line with `!!` names a place that is no longer as it was on 25 December, and then the script writes nothing at all. If another pack has rewritten that place: find the change in part B by its name, do it by hand with the same meaning, and run again with `--fara="<words of its name>"` (it can be given several times).
   - If it says that one of the hamlet's specs has changed: `git log -p -- <file>`, carry what is new into `$N/<place>_nou.txt`, then run with `--peste`.
4. The captures of before exist already: `_teste/revizie/cap/sat_<place>_<1dimineata|2amiaza|3seara|4noapte>.jpg`, for the hamlet and for Baum.

## 2. The swap

```bash
"$PY" -I -X utf8 $N/satuc_aplica.py . --scrie
"$PY" -I -X utf8 $N/satuc_aplica.py .            # again: every line says "already", and 0 changes, 0 to move, 0 to copy
```

What it does, in this order:

| | From | To |
|---|---|---|
| a copy of every file it changes, and of the game's pictures of the hamlet | | `_teste/satuc_inainte/` (the way back reads it: do not delete it) |
| the 14 old pictures of the map and of the places | `Surse/Satuc/harta/`, `zone/` | `Surse/Satuc/vechi2/harta/`, `vechi2/zone/` |
| the 62 new ones, with the same names | `nou/harta/` (16), `nou/zone/` (16), `nou/oameni/` (16), `nou/portrete/` (14) | `Surse/Satuc/harta/`, `zone/`, `oameni/`, `portrete/` |
| the hamlet's card on the sector's map | `nou/harta/harta_intreaga_card.png`, `harta_intreaga.png` | `Surse/Revizie25dec/locuri/satuc.png`, `locuri/mari/satuc.png`, `Assets/Resources/Locuri/satuc.png`; the old card is kept in `Surse/Satuc/vechi2/locuri/` |
| the seven specs and the walkers' file | `nou/<place>_nou.txt`, `nou/satuc_nou.aranjare.txt` | `Surse/Satuc/<place>.txt`, `satuc.aranjare.txt` |
| the rows of the other files, the talks, the code, the hamlet's README | part B | |

The old drawings of the people, in `Surse/Satuc/oameni/` and `act1/`, stay where they are: the recipes begin from them. What is in `nou/proba/`, `generate/` and `planse/` never goes into the game.

`--fara-texte` leaves out eight small changes of words (part B, „The talks”): the talks then say, for a while, things the new pictures do not show.

## 3. Compile, outside the Editor

```bash
"$PY" -I -X utf8 _teste/revizie/unelte/compila.py . --unelte --probe
```

`== the game: … files, no errors`, and no error in `SatBuilder.cs`. (A test helper of a pack that is not in yet may fail; that is not ours.)

## 4. The pictures of the game

```bash
for p in satuc:Harta han:Han han_sala:HanSala posta:Posta grajduri:Grajduri tarc:Tarc conac:Conac; do
  "$PY" -I -X utf8 Tools/img/sat_imagini.py Surse/Satuc/${p%%:*}.txt Assets/Art/Satuc/${p##*:} || echo "!! ${p%%:*}"
done
"$PY" -I -X utf8 Tools/img/portrete_dialog.py        # "87 portraits; the dialogue frame copied" (73 before, 14 more)
wc -l Assets/Art/Satuc/*/asezare.txt                 # Harta 27, Han 10, HanSala 7, Posta 11, Grajduri 16, Tarc 20, Conac 9
```

- About a minute. No `!!`, and no row about a picture that is missing.
- Pictures of the old hamlet that nobody uses any more stay in `Assets/Art/Satuc/`: `Harta/contur_{conac,grajduri,han,posta,tarc}.png`, `Conac/{ember,kaia}_satuc.png`. Leave them.

## 5. Rebuild the scene

```bash
unity command asset refresh --project-path .                       # ~45 s
unity command console get --level error --project-path .           # "compilationFailed":false and no new error
unity command script run --timeout 120 --project-path . --file Tools/unity/SatBuilder.cs --entry SatBuilder.Build --args '["Surse/Baum/sat.txt"]'
u murdar Murdar.S                                                  # edit Assets/Scenes/Baum.unity clean
```

In the builder's answer:

| | before | after |
|---|---|---|
| `view satuc:` | 5 places | **7 places** (the well, the high road west) |
| `view han:` | 1 | **2** (the bench, the hall's door) |
| `view han_sala:` | – | **0 places** (a new view; the people in it are not counted here) |
| `view posta:` / `grajduri:` / `tarc:` / `conac:` | 1 / 1 / 0 / 0 | the same |
| portraits | 73 | **14 more** |
| talks | | **4 more** (one more with `--fara-texte`) |

The builder sets the import of the new pictures and picks up the new portraits by itself; nothing is dragged by hand in the Editor.

## 6. Look

```bash
unity command editor.playmode start --project-path .               # then ~5 s
u JocView JocView.Pune '[3]'                                       # Full HD; at the end '[0]'
u PodTest PodTest.Loc '["satuc"]'                                  # the group is in the hamlet
```

A Play begun straight from `Baum.unity` begins anew each time and does not touch the author's own journey. If pack `S` is in, `SalvareTest.La '["satuc", "satuc", 5, 14, ""]'` puts the game in the hamlet at once (`LIPIRE_S.md`).

### 6.1 The four moments, beside Baum

```bash
V=satuc,han,han_sala,posta,grajduri,tarc,conac
u VizualTest VizualTest.Vederi "[\"$V\",8,\"1dimineata\"]"
u VizualTest VizualTest.Vederi "[\"$V\",13,\"2amiaza\"]"
u VizualTest VizualTest.Vederi "[\"$V\",19,\"3seara\"]"
u VizualTest VizualTest.Vederi "[\"$V\",23.5,\"4noapte\"]"          # → _teste/revizie/cap_dupa/10_vizual_<place>_<moment>.png
"$PY" -I -X utf8 $N/planse/fa_comparatie.py _teste/revizie/cap_dupa/satuc_nou --una _teste/revizie/cap_dupa/satuc_nou/toate.jpg
```

The last command makes a sheet for each place (the new one | its pair in Baum | how it was) and prints how light and how warm each is, with „bine” or „DE PRIVIT”. **Open the sheets.** The two must look like the same game, painted by the same hand. How it should come out: `planse/49_langa_baum.jpg` and `planse/48_cele_patru_momente.jpg`, made outside Unity with the game's own light. They lack what the game adds (fires, smoke, mist, clouds, walkers, the glow of outlines, the buttons).

The light of each place, by that preview (its pair in Baum, from captures, in brackets):

| | 8:00 | 13:00 | 19:00 | 23:30 |
|---|---|---|---|---|
| the map (Baum's) | 0.29 (0.26) | 0.30 (0.31) | 0.28 (0.30) | 0.10 (0.11) |
| the inn (the tavern) | 0.26 (0.22) | 0.27 (0.24) | 0.25 (0.23) | 0.09 (0.09) |
| the hall (the tavern's) | 0.18 (0.17) | 0.19 (0.18) | 0.18 (0.18) | 0.19 (0.19) |
| the messengers' house (Finn's) | 0.32 (0.29) | 0.34 (0.32) | 0.31 (0.30) | 0.11 (0.09) |
| the stables (the smithy) | 0.28 (0.23) | 0.29 (0.23) | 0.27 (0.22) | 0.09 (0.09) |
| the pen (the fields) | 0.34 (0.26) | 0.35 (0.31) | 0.33 (0.30) | 0.16 (0.17) |
| the manor (Vale's house) | 0.35 (0.24) | 0.37 (0.26) | 0.34 (0.24) | 0.10 (0.09) |

A capture that is off by more than 0.03 from the first number has something wrong in how it is built (a picture missing, a night on the day's row), not in the picture.

### 6.2 Hour by hour

`u SatTest SatTest.Ora '[<hour>]'` and `u SatTest2 SatTest2.Arata '["<place>"]'`, then a look; or `VizualTest.Vederi` with a label of its own (`'["tarc,grajduri",20.9167,"20h55"]'`).

| Hour | What changes |
|---|---|
| 4:30–7:30 | the night leaves, softly |
| 5 | Odo is at the stables; horses and zimbraci go back to their places of the day |
| 6 | the inn opens: Berta sweeps in the yard, left of the door; Frida at the pen |
| 7 | Tessa shoots at the targets; her horse stands at the rail |
| 8 | Dobromir, in front of the steps |
| 11 | Berta goes in, behind the counter |
| 17–22 | the messengers' hearth burns |
| 17:30 | on the map, the inn's ground floor lights up |
| 18–23 | the inn close by is lit; the two lanterns of the stables burn |
| 18:30–22 | the night comes, softly |
| 19 | Tessa, Frida and Odo leave their places. In the hall: Odo eats (till 21), Tessa mends her arrows by the hearth (till 22) |
| 20 | Dobromir leaves |
| 21 | the horses draw together at the fence, the zimbraci lie down |
| 23–6 | the inn is dark; the hall is locked |

To look at in particular:
- **At 21 and at 5** (`20.95`, `21`, `21.1`; `4.95`, `5`, `5.1`), at the stables and at the pen: only the animals change, within a second. The light and the sky must not jump, and no animal may be seen twice.
- **At 23**, the inn: only the lights go out. Nothing moves, and the sky does not flash (this is what the change in `ZiNoapte.cs` is for; Baum's tavern, at 2, gains by it too: look at it once).
- **At 19**: Odo and Tessa are never in two places at once.
- **At 20, 21:30, 23 and 5**, whoever is still outside must be in the night's colours, not in the day's.

### 6.3 With the mouse: all that can be clicked

`FiseTest.Toate` gives the cards of a view; `VizualTest.Mouse '[<x>, <y>, "<name>"]'` (parts of the picture) says what is under a point, with a capture. For a real click: `VizualTest.MouseAdevarat`, then `unity command runtime simulate_pointer --project-path . -- --x <x> --y <y>` (pixels, y from the bottom), and at the end `PodTest.TasteLaLoc`.

| Where | What | A click gives |
|---|---|---|
| the map | the five houses and yards | the place; each lights up on its own shape |
| | Fântâna de la răscruce | the talk that begins „Jgheabul e lung…” |
| | Drumul mare, spre apus | „Până acolo e cale lungă.” (meant so, until one can leave for Altaris) |
| the inn | the small door at the left | Sala hanului, 6–23; after 23: „Ușa e zăvorâtă pe dinăuntru…” |
| | Banca hanului | waiting, as before |
| | Berta, 6–11 | her talk, with the shop and the bed |
| the hall | Berta 11–23, Odo 19–21, Tessa 19–22 | their talks; in the evening Odo and Tessa begin with other words |
| the messengers | Tabla mesagerilor; Tessa 7–19 | as before |
| the stables | Gardul cailor, at any hour; Odo 5–19 | as before; at night the watch by the fence |
| the pen | Frida 6–19 | as before |
| the manor | Dobromir 8–20 | as before |

- The hamlet's missions must still go through, every step within reach: „Caii neliniștiți” (Odo, then the horses' fence at night), „Mesagerul care nu s-a întors” (Tessa, Berta, the board), „Scrisoarea boierului”, „Zimbracul promis”. `u MisiuniTest MisiuniTest.Lipsuri` prints nothing; `MisiuniTest.Vorba` plays a talk.
- The talk with each of the five: the portrait is beside the text, turned towards Vale, as large as Baum's people. It is always the calm one, `normal`: the hamlet's talks (`discutie=`) have no emotions. The other nine wait (part C, 7).
- With the group in the hall at 23: nobody is thrown out; one leaves with „Înapoi”, and then the door is locked.

### 6.4 With the gift promised

The rows for the boyar's gift are in and work with the game of today, where he gives everything at once. To see each state: `u DialogTest DialogTest.Semn '["dar_promis"]'`, and back with `u DialogTest ScoateTest.Scoate '["dar_promis"]'`.

| Signs | At the pen | At the stables |
|---|---|---|
| none | the young zimbrac, loose, 5–21 | the bay at the trough, no saddle |
| `dar_promis` (only with C5) | saddled, behind the gate, at any hour | the saddle on the bay; Odo stays till 21, not in the hall |
| `zimbrac`, `cal` | the same animal, until the group leaves | no saddle again |

The saddled zimbrac has a copy for dusk (20–21:30 and 5–6) and one for the night (21:30–5): look at him beside the herd at 12, 20:30, 23 and 5:30.

### 6.5 What to look at closely

1. **The shadow under everybody's feet**, by day and by night: soft, dark, under them and never over them, seen between the boards of a fence.
2. **Who stands behind what**: Odo and Frida behind the fence, seen between its boards; the saddled zimbrac behind the gate; Berta behind the counter, with the jug, the bread and the candle in front of her; Odo's arms on the table, the spoon in the bowl.
3. **The saddle on the bay** (`murg_sa`) sits to the pixel over the painted horse. Tessa's horse: its legs end in the rail's wood, with no gap.
4. **The people on the map** (five at once, none going west): they pass in front of and behind the pieces as they should, above all at the manor's gate, at the well and behind the inn. Three hens by the trough.
5. **No building stands under the game's buttons.** Their places, at 1920×1080: the top left, 390×280; the name, x 785–1135, y 10–90; the clock, x 1240–1430, y 10–150; the buttons, from x 1450, y 20–125; the convoy's plate, x 1690–1895, y 135–185; the button to the sector, x 1725–1910, y 920–1060.
6. **Fires and lights** sit over the painted ones: the messengers' hearth, the two lanterns of the stables, the hall's fire, lamps and candles, the inn's windows on the map.
7. **Flags and the inn's sign** in the wind: no double edge at their lower end.
8. **The outline of the road west** glows faintly, and nothing else on the plain does.
9. **Sounds**: in the hall the fire and, softly, the music heard from the yard.
10. On the sector's map, the hamlet's card shows the new hamlet.
11. **Two things the critic has not seen in their last form.** They were corrected after his last verdict, with the numbers he had tried himself: the saddled zimbrac's copies for the dusk and the night (6.4), and Tessa afraid (`Surse/Satuc/portrete/arcasa_speriat.png`; no talk shows her yet). Before and after: `nou/planse/47_ultimele_indreptari.jpg`.

Known, and to be left as they are: two strips of the map keep the model's own grass (x 0–460, y 600–700; the band y 800–900); two of the sleeping zimbraci are the same drawing; the dapple grey is the brightest thing in the stables' night; after the gift the bay stays painted at the trough; Odo at the table is seen from the front.

At the end: `unity command editor.playmode stop --project-path .`, `u JocView JocView.Pune '[0]'`, `u murdar Murdar.S` → clean.

## 7. The documents and the commit

1. **`jocul_nou.md`** (its working copy holds lines that are never committed; the commit script knows them): in the bullet „**Imagini pregătite, încă nu în joc**” take the hamlet out; under „## Sătucul cu cai, făcut”, after „- **Refăcut în stilul Actului 1**…”, add:

   ```
   - **Refăcut ca Baumul** (cerut de autor, 22 decembrie 2026; făcut, <data>; imaginile și așezarea, **propuse de Claude**): harta e o câmpie goală cu șase piese puse peste ea (hanul, casa mesagerilor, grajdurile, țarcul, conacul, fântâna de la răscruce), ziua și noaptea. Cele cinci locuri de aproape sunt refăcute, iar hanul are o sală în care se intră. Oamenii au treabă și ore: Berta mătură în curte până la 11, apoi e la tejghea; Tessa trage la țintă; Odo perie un cal; Frida aruncă grăunțe; Dobromir e în fața treptelor; seara, Odo și Tessa sunt în sală. Fiecare are portret în discuții. Cum s-a făcut fiecare imagine: `Surse/Satuc/nou/README.md`. Cele de dinainte: `Surse/Satuc/vechi2/`.
   ```
2. **`poveste_de_verificat.md`** (project root), at the end of „## Alte lucruri de poveste”:

   ```
   ### Sătucul refăcut ca Baumul (pasul <id>, <data>)

   - **Fântâna de la răscruce, cu semnul birului**: un stâlp gros cu belciug de fier, fâșii de pânză roșie și un răboj crestat „două câte două” · pe harta sătucului, la clic pe fântână · `Surse/Satuc/discutii.txt`, `discutie=fantana` · din planul sătucului (`_teste/revizie/date/satuc_plan.md`); se leagă de ce spune boierul mai târziu („Le dăm doi pe an”) · altă variantă: o fântână fără semn
   - **Seara, în sala hanului**: Odo mănâncă la masa cea lungă (19–21), Tessa își drege săgețile lângă vatră (19–22), cu alte prime replici · `Surse/Satuc/discutii.txt`, `grajdar_la_masa`, `arcasa_la_vatra`, `arcasa_ramas_la_vatra` · scrise de echipa imaginilor · altă variantă: aceleași vorbe ca ziua
   - **Cinci rânduri potrivite cu imaginile**: Berta „își șterge mâinile de șorț”; Frida „aruncă grăunțe în iarbă”, „cu găleata de grăunțe pe braț”; „Caii sunt liniștiți.”; Odo „dă din cap, mai mult pentru el” · în același fișier
   - **Haina boierului Dobromir e albastră, cu găitane aurii și rombul regatului pe piept** (în anexa poveștii era verde), iar basmaua Fridei e albastru-cenușie · în imagini · ales la revizia de stil
   ```

   (with `--fara-texte`, only the first and the last).
3. **`Surse/Satuc/nou/README.md`** (for the author, in Romanian): under „Pe scurt”, the bullet „Nimic de aici nu e încă în joc…” becomes „**E în joc din <data>.** Cum s-a pus și cum se scoate: `integrare.md`.”; under „Ce nu e perfect”, what step 6 found takes the place of the first bullet („Nimic nu e încercat în joc…”).
4. **`_teste/revizie/implementare/ALEGERI.md`**, under „Sătucul refăcut ca Baumul”: the first sentence („Imaginile sunt gata, dar nu sunt încă în joc.”) becomes „În joc din <data>.” **`_teste/revizie/runda2/CUPRINS.md`**: the hamlet's bullet says the same.
5. The step's report, `_teste/revizie/implementare/<step>.md`, with the sheets of 6.1.
6. `bash _teste/revizie/unelte/commit_pas.sh "<English summary>"`. In the commit: the text files of part B, `Baum.unity`, `Assets/Art/Satuc/*/asezare.txt`, the `.meta` of the new pictures (`Assets/Art/Satuc/`, `HanSala.meta`, `Assets/Art/Dialog/Portrete/`). No picture.

## 8. The way back

To the hamlet of before, from any point, committed or not:

1. ```bash
   "$PY" -I -X utf8 $N/satuc_aplica.py . --inapoi              # a trial
   "$PY" -I -X utf8 $N/satuc_aplica.py . --inapoi --scrie
   ```
   It brings back the old pictures, specs, rows and code from `_teste/satuc_inainte/` and from `vechi2/`, and moves what had come with the new hamlet into `_teste/satuc_inainte_<n>/scoase/`. Nothing is lost: `nou/` keeps its own. If another pack has changed a line of ours meanwhile, that line is named with `!!`: undo it by hand by part B and use `--fara="…"`, as at step 1.
2. Compile (step 3), refresh and rebuild (step 5). The pictures of the game come back by themselves, so step 4 is not run.
3. Look: `view satuc: 5 places`, 73 portraits, the old map. If the new hamlet had been committed, the way back is a commit too. No `git reset`, `checkout` or `stash`.

If only one thing is wrong, do not go back: undo that one by part B, and write down why.

## A. When something does not sit well

From here on the live files are the true ones: change `Surse/Satuc/<place>.txt`, not `nou/<place>_nou.txt`. After any change: `sat_imagini.py` for that place (step 4, a few seconds), then the builder (step 5). Step 8 still works afterwards. All places are parts of the screen (0..1) for people, shadows, outlines and foregrounds, and pixels at 1920×1080 for lights, fires, smoke and mist; the head of `Surse/Baum/taverna.txt` tells every field.

| What | Where it is written |
|---|---|
| somebody's place or size | `personaj=<id>\|<picture>\|<x>\|<y>\|<height>\|<from>\|<to>`: x is the middle of the picture, y its lower edge. Move the shadow (`umbra_om=`, the same id) by as much |
| who stands in front of whom | `primplan=`: the boards, the posts, the table's edge, cut to the pixel. The person and the `primplan=` rows in front go together |
| a shadow too dark or too weak | the last number of `umbra_om=` (0.42; 0.55–0.62 under the zimbraci); width 0 = none |
| somebody's hours | the sixth and seventh fields of `personaj=`, **and** the same hours in `Surse/Baum/program.txt`, which writes the card under the mouse |
| when a picture of the night comes | `varianta_fundal=`. At the stables and at the pen both rows (`noapte` and `zi`) keep the same hours, 21 and 5, which are also those of the talk „Gardul cailor” (`ora=21-5`) |
| a light, a fire, a lit window | `lumina=`, `foc=`, on the map `fereastra=`: the place, the size, the hours, the strength |
| smoke, mist, birds, leaves, clouds | `fum=`, `ceata=`, `pasari=`, `frunze=`, `nori=` |
| a piece of the map | `piesa=`: the page `"$PY" -I -X utf8 Tools/img/sat_piese.py Surse/Satuc/satuc.txt --pagina _teste/editor/satuc_piese.html` moves and resizes the pieces with the mouse and writes the rows. The piece's `temelie=` (where it touches the ground), `fereastra=`, `lumina=` and `fum=` are moved by hand, by as much |
| the walkers' paths, the hens | `Surse/Satuc/satuc.aranjare.txt` |
| the outline of the door, of the bench, of the board | `contur=` |
| the hall's music | the last number of the row `sound=han_sala\|…` in `Surse/Baum/sat.txt` |

- **Not to be moved or resized**, for they fit the picture to the pixel: the saddle on the bay (`murg_sa`), Odo at the table (`grajdar_masa`, `grajdar_masa_dupa`), Tessa's horse at the rail (`cal_arcasa`).
- **Never the picture of the night on a `zi` row**: at 21 the light would fall within a second. That row takes `…_sub_noapte.png`, our day with the animals already in their places of the night.
- **Whoever is still outside after 21:30 or before 5** needs a copy in the colours of the night: the game only darkens people, and a pale animal then shines. The saddled zimbrac has his; look at everybody at 23 and at 5 when you change hours.
- The hours of the light itself (when the evening comes, how warm it is) are the whole game's, not the hamlet's: `Surse/Baum/momente.txt`.

## B. Every changed line

The same as in the tables of `satuc_aplica.py` (this part was written from them), for doing or undoing one by hand. The words in bold type after the file are the change's name: a piece of them goes into `--fara="…"`. A piece of a line is given where only that piece changes.

### The specs

Each `Surse/Satuc/<place>.txt` is made of two parts: the head below, then everything from the row `fundal=` on of `Surse/Satuc/nou/<place>_nou.txt`, in which, on the rows that do not begin with `#`, `Surse/Satuc/nou/` becomes `Surse/Satuc/`. The old file is replaced whole. `Surse/Satuc/satuc.aranjare.txt` is `nou/satuc_nou.aranjare.txt`, without its sentence „La integrare, …”.

`Surse/Satuc/satuc.txt`, from `nou/satuc_nou.txt`:

```
# Rast, sătucul cu cai (Actul 2; jocul_nou.md, „Actul 2: drumul spre Altaris”): stația de cai a regelui de pe drumul mare,
# la vreo 10 zile de mers de Baum, la marginea de apus a Sectorului 7.
# Refăcut ca Baumul (cerut de autor, 22 decembrie 2026): harta goală și șase piese puse peste ea. Formatul e în capul lui
# Surse/Baum/harta.txt; cum s-a făcut fiecare imagine, în Surse/Satuc/nou/README.md; harta de dinainte, în
# Surse/Satuc/vechi2/. Viața ei (drumurile oamenilor, găinile) e în satuc.aranjare.txt.
# Locurile, oamenii, discuțiile și misiunile sunt PROVIZORII (propuse de Claude, de hotărât de autor).
# Se ajunge de pe harta sectorului (Sectorul 7, „Rast”); iconița cu harta zonei duce înapoi acolo.
```

`Surse/Satuc/han.txt`, from `nou/han_nou.txt`:

```
# Hanul de la drumul mare (sătucul cu cai; PROVIZORIU, propus de Claude). Berta vinde rații pentru drum, dă un pat pentru o
# noapte și știe veștile drumului (Surse/Satuc/discutii.txt); de la 11 e în sală (han_sala.txt).
# Imaginile, oamenii și orele: refăcute ca în Baum (cum s-a făcut fiecare: Surse/Satuc/nou/README.md; cele de dinainte, în
# Surse/Satuc/vechi2/). Formatul: Surse/Baum/taverna.txt.
```

`Surse/Satuc/posta.txt`, from `nou/posta_nou.txt`:

```
# Casa mesagerilor (sătucul cu cai; PROVIZORIU, propus de Claude): de aici pleacă mesagerii regelui spre Altaris. Lângă ușă,
# tabla cu numele lor. Arcașa (idee a autorului, încă de hotărât) trage cu arcul în ținte.
# Imaginile, oamenii și orele: refăcute ca în Baum (cum s-a făcut fiecare: Surse/Satuc/nou/README.md; cele de dinainte, în
# Surse/Satuc/vechi2/). Formatul: Surse/Baum/taverna.txt.
```

`Surse/Satuc/grajduri.txt`, from `nou/grajduri_nou.txt`:

```
# Grajdurile regelui (sătucul cu cai; PROVIZORIU, propus de Claude): caii mesagerilor. Grăjdarul; noaptea, la gardul din
# față, se poate pândi ce sperie caii (misiunea „Caii neliniștiți”, Surse/Satuc/misiuni.txt).
# Imaginile, oamenii și orele: refăcute ca în Baum (cum s-a făcut fiecare: Surse/Satuc/nou/README.md; cele de dinainte, în
# Surse/Satuc/vechi2/). Formatul: Surse/Baum/taverna.txt.
```

`Surse/Satuc/tarc.txt`, from `nou/tarc_nou.txt`:

```
# Țarcul zimbracilor (sătucul cu cai; PROVIZORIU, propus de Claude): zimbracii (decis de autor: animalul pe care merg doi)
# și șopronul cu șaua pentru doi. Crescătoarea de zimbraci.
# Imaginile, oamenii și orele: refăcute ca în Baum (cum s-a făcut fiecare: Surse/Satuc/nou/README.md; cele de dinainte, în
# Surse/Satuc/vechi2/). Formatul: Surse/Baum/taverna.txt.
```

`Surse/Satuc/conac.txt`, from `nou/conac_nou.txt`:

```
# Curtea boierului (sătucul cu cai; PROVIZORIU, propus de Claude): conacul, cu boierul. Kaia și Ember nu mai sunt aici
# (decis de autor, 19 decembrie 2026): au plecat la Străjeri din Baum.
# Imaginile, oamenii și orele: refăcute ca în Baum (cum s-a făcut fiecare: Surse/Satuc/nou/README.md; cele de dinainte, în
# Surse/Satuc/vechi2/). Formatul: Surse/Baum/taverna.txt.
```

`Surse/Satuc/han_sala.txt`, from `nou/han_sala_nou.txt`:

```
# Sala hanului (sătucul cu cai; vedere nouă, PROVIZORIE, propusă de Claude): se intră pe ușa din stânga a hanului, până la
# 23. Berta e la tejghea, iar seara vin Odo și Tessa. E luminată de vatră și de lumânări: noaptea rămâne cum e pictată, ca
# sala tavernei.
# Imaginile, oamenii și orele: refăcute ca în Baum (cum s-a făcut fiecare: Surse/Satuc/nou/README.md; cele de dinainte, în
# Surse/Satuc/vechi2/). Formatul: Surse/Baum/taverna.txt.
```

### The rows of the other files

1. **`Surse/Baum/sat.txt`**: the inn's hall, a view of its own.

   After

   ```
   view=conac|Curtea boierului|satuc|Surse/Satuc/conac.txt|Assets/Art/Satuc/Conac|0
   ```

   add

   ```
   view=han_sala|Sala hanului|han|Surse/Satuc/han_sala.txt|Assets/Art/Satuc/HanSala|1
   ```

2. **`Surse/Baum/sat.txt`**: the hall's sound: the fire, and the music one already hears from the yard, a little louder.

   After

   ```
   sound=han|Assets/Audio/Baum/ambianta/sat_zi.mp3|Assets/Audio/Baum/ambianta/sat_noapte.mp3|1|0.8|0|0|Assets/Audio/Baum/ambianta/taverna_muzica.mp3|0.35
   ```

   add

   ```
   sound=han_sala|Assets/Audio/Baum/ambianta/casa.mp3|Assets/Audio/Baum/ambianta/casa.mp3|1|1|0|0|Assets/Audio/Baum/ambianta/taverna_muzica.mp3|0.5
   ```

3. **`Surse/Baum/program.txt`**: who is at the inn, in the yard and in the hall.

   After

   ```
   p=han|06:00|23:00|Berta e la han: rații, un pat, vești.
   ```

   add

   ```
   p=han|19:00|21:00|Bătrânul Odo mănâncă în sală.|fara=dar_promis
   p=han|19:00|21:00|Bătrânul Odo mănâncă în sală.|semn=dar_promis,cal
   p=han|19:00|22:00|Tessa e în sală, lângă vatră.
   p=han_sala|11:00|23:00|Berta e la tejghea
   p=han_sala|19:00|21:00|Bătrânul Odo mănâncă la masa cea lungă|fara=dar_promis
   p=han_sala|19:00|21:00|Bătrânul Odo mănâncă la masa cea lungă|semn=dar_promis,cal
   p=han_sala|19:00|22:00|Tessa își drege săgețile lângă vatră
   p=han_sala|23:00|06:00|Hanul e închis
   ```

4. **`Surse/Baum/program.txt`**: Odo leaves the stables at 19 (at 21 while he waits to give the horse, pack c5).

   In place of

   ```
   p=grajduri|05:00|21:00|Bătrânul Odo e la grajduri.
   ```

   put

   ```
   p=grajduri|05:00|19:00|Bătrânul Odo e la grajduri.
   p=grajduri|19:00|21:00|Bătrânul Odo e la grajduri.|semn=dar_promis;fara=cal
   ```

5. **`Surse/Dialog/portrete.txt`**: the five people of the hamlet.

   After

   ```
   portret=orc|ranit|Orc normal/Orc normal lovit portret.png
   ```

   add

   ```
   # Oamenii sătucului (25 decembrie 2026): din desenele lor, cu Tools/img/om_la_loc.py; rețetele, în Surse/Satuc/nou/portrete
   portret=arcasa|normal|Surse/Satuc/portrete/arcasa_normal.png
   portret=arcasa|zambet|Surse/Satuc/portrete/arcasa_zambet.png
   portret=arcasa|trist|Surse/Satuc/portrete/arcasa_trist.png
   portret=arcasa|speriat|Surse/Satuc/portrete/arcasa_speriat.png
   portret=arcasa|suparat|Surse/Satuc/portrete/arcasa_suparat.png
   portret=boier|normal|Surse/Satuc/portrete/boier_normal.png
   portret=boier|trist|Surse/Satuc/portrete/boier_trist.png
   portret=boier|suparat|Surse/Satuc/portrete/boier_suparat.png
   portret=hangita|normal|Surse/Satuc/portrete/hangita_normal.png
   portret=hangita|trist|Surse/Satuc/portrete/hangita_trist.png
   portret=grajdar|normal|Surse/Satuc/portrete/grajdar_normal.png
   portret=grajdar|trist|Surse/Satuc/portrete/grajdar_trist.png
   portret=crescatoare|normal|Surse/Satuc/portrete/crescatoare_normal.png
   portret=crescatoare|trist|Surse/Satuc/portrete/crescatoare_trist.png
   ```

6. **`Surse/Satuc/discutii.txt`**: the well at the crossroads (its place on the new map opens this talk).

   Before

   ```
   # ---- Banca hanului: se așteaptă, fără bani (și noaptea, când hanul e închis) ----
   ```

   add

   ```
   # ---- Fântâna de la răscruce (harta sătucului, refăcută ca Baumul) ----
   discutie=fantana|fantana||Fântâna de la răscruce|Jgheabul e lung, făcut pentru zece cai deodată. Apa abia îi acoperă fundul. Lângă el stă un stâlp gros, cu un belciug de fier și cu fâșii de pânză roșie, decolorate de ploi. De el atârnă un răboj crestat, cu semnele puse două câte două.
   optiune=fantana|Pleacă||||
   ```

7. **`Surse/Revizie25dec/pregateste.py`**: the card's picture comes from the new map.

   In place of

   ```
   'satuc': ('proiect:Surse/Satuc/harta/harta.png', None, None),
   ```

   put

   ```
   'satuc': ('proiect:Surse/Satuc/harta/harta_intreaga.png', None, None),
   ```

8. **`Surse/Revizie25dec/locuri/README.md`**: the card's picture, in its table.

   In place of

   ```
   harta sătucului din joc (`Surse/Satuc/harta/harta.png`), micșorată
   ```

   put

   ```
   harta sătucului din joc, cu piesele pe ea (`Surse/Satuc/harta/harta_intreaga.png`), micșorată
   ```

9. **`Surse/Satuc/nou/oameni/cal_arcasa.txt`**: the recipe of Tessa's horse reads the old inn's picture from its new folder.

   In place of

   ```
   (Surse/Satuc/zone/han.png)
   ```

   put

   ```
   (Surse/Satuc/vechi2/zone/han.png)
   ```

### The talks

Small words that no longer fitted the pictures, and what Odo and Tessa say in the evening, in the hall. PROVIZORII, „propus de Claude”. Left out with `--fara-texte`; the well's talk, above, is not: its place on the map opens it.

1. **`Surse/Satuc/discutii.txt`**: Berta, in the yard and at the counter.

   In place of

   ```
   Berta, hangița, ne iese în prag cu o pâine caldă. „
   ```

   put

   ```
   Berta, hangița, își șterge mâinile de șorț. „
   ```

2. **`Surse/Satuc/discutii.txt`**: Frida throws grain from the bucket on her arm.

   In place of

   ```
   toarnă grăunțe în jgheab și ne măsoară din ochi, peste gard.
   ```

   put

   ```
   aruncă grăunțe în iarbă și ne măsoară din ochi, peste gard.
   ```

3. **`Surse/Satuc/discutii.txt`**: the bucket hangs from her arm.

   In place of

   ```
   peste gard, cu găleata de grăunțe în brațe.
   ```

   put

   ```
   peste gard, cu găleata de grăunțe pe braț.
   ```

4. **`Surse/Satuc/discutii.txt`**: the horses eat at the trough.

   In place of

   ```
   Caii pasc liniștiți. Pe lângă gard,
   ```

   put

   ```
   Caii sunt liniștiți. Pe lângă gard,
   ```

5. **`Surse/Satuc/discutii.txt`**: Odo, at the stables and at the table.

   In place of

   ```
   Bătrânul Odo ridică o copită și o curăță cu grijă. „
   ```

   put

   ```
   Bătrânul Odo dă din cap, mai mult pentru el. „
   ```

6. **`Surse/Satuc/discutii.txt`**: Odo at the table, in the evening.

   Before

   ```
   discutie=grajdar|grajdar|fara=misiune:caii|Bătrânul Odo|Bătrânul Odo, grăjdarul, perie un cal murg, fără grabă. „Caii regelui sunt cei mai buni de pe drumul mare. Dar de câteva nopți nu se mai liniștesc deloc.”
   ```

   add

   ```
   # (de la 19 la 21 mănâncă în sala hanului; cât ne așteaptă cu calul, rămâne la grajduri)
   discutie=grajdar_la_masa|grajdar|fara=misiune:caii,dar_promis;ora=19-21|Bătrânul Odo|Bătrânul Odo, grăjdarul, mănâncă încet, aplecat peste strachină. „Caii regelui sunt cei mai buni de pe drumul mare. Dar de câteva nopți nu se mai liniștesc deloc.”
   optiune=grajdar_la_masa|Ce îi sperie?|||misiune=caii|„Nu știu. Ceva vine noaptea pe la gardul cailor. Câinii latră, apoi tac de tot, și asta mă sperie mai tare. Dacă aveți ochi buni, veniți după ce se întunecă.”|
   optiune=grajdar_la_masa|La revedere.||||
   ```

7. **`Surse/Satuc/discutii.txt`**: Tessa by the hearth, in the evening.

   Before

   ```
   discutie=arcasa|arcasa|fara=misiune:mesagerul|Tessa|Tessa trage cu arcul în țintele de paie; săgețile se strâng toate în mijloc. Când ne vede, coboară arcul. „Mergeți spre Altaris? Fratele meu, Colm, a plecat într-acolo după seceriș, cu vestea despre orci. N-a mai venit.”
   ```

   add

   ```
   # (de la 19 la 22 stă în sala hanului, lângă vatră)
   discutie=arcasa_la_vatra|arcasa|fara=misiune:mesagerul;ora=19-22|Tessa|Tessa stă jos, lângă vatră, și își drege săgețile, pană cu pană. Când ne vede, lasă săgeata din mână. „Mergeți spre Altaris? Fratele meu, Colm, a plecat într-acolo după seceriș, cu vestea despre orci. N-a mai venit.”
   optiune=arcasa_la_vatra|Ce s-a întâmplat cu el?|||misiune=mesagerul|„Asta vreau să aflu. Berta, hangița, știe când a plecat, iar pe tabla mesagerilor e scris tot drumul lui.”|
   optiune=arcasa_la_vatra|La revedere.||||
   ```

8. **`Surse/Satuc/discutii.txt`**: Tessa by the hearth, if she stays behind.

   Before

   ```
   discutie=arcasa_ramas|arcasa|semn=arcasa_ramane|Tessa|Trage mai departe în ținte, fără să se oprească. Toate săgețile, în mijloc.
   ```

   add

   ```
   discutie=arcasa_ramas_la_vatra|arcasa|semn=arcasa_ramane;ora=19-22|Tessa|Își vede mai departe de săgeți, fără să ridice ochii.
   optiune=arcasa_ramas_la_vatra|La revedere.||||
   ```

### The code

Three files. The shadow was asked for by the critic: nobody of the hamlet goes into the game without one. Baum's people have no `umbra_om=` rows, so nothing changes for them. The change in `ZiNoapte.cs` holds for the whole game: one night fades into another without the day showing through.

1. **`Tools/unity/SatBuilder.cs`**: umbra_om=, in the list of what a spec may hold.

   After

   ```csharp
       //   personaj=<id>|<picture>|<x>|<y>|<scale>|<from>|<to>         someone there by the hours of their day (PersonajSat)
   ```

   add

   ```csharp
       //   umbra_om=<personaj id>|<x>|<y>|<width>|<opacity>            the shadow under their feet: its middle and its width, parts of
       //                                                               the screen, and how dark (as in Photoshop); width 0 = none
   ```

2. **`Tools/unity/SatBuilder.cs`**: the shadow under people's feet.

   In place of

   ```csharp
               ps.cere = cere;
               // a room with no night picture stays as lit as it is painted (the taproom, the shop): so do its people
   ```

   put

   ```csharp
               ps.cere = cere;
               var ub = All(spec, "umbra_om").Select(F).FirstOrDefault(x => x[0] == f[0]);
               if (ub != null && P(ub[3]) > 0f)
               {
                   var um = new GameObject("Umbra");
                   um.transform.SetParent(picioare.transform, false);
                   um.transform.position = Lume(P(ub[1]), P(ub[2]));
                   var us = um.AddComponent<SpriteRenderer>();
                   us.sprite = Efect("umbra", new Vector2(0.5f, 0.5f));
                   us.sortingOrder = 19;   // under all the people (20)
                   float latUmbra = P(ub[3]) * 2f * LatimeJumatate;
                   var mu = us.sprite.bounds.size;
                   um.transform.localScale = new Vector3(latUmbra / Mathf.Max(0.001f, mu.x), latUmbra * 0.2f / Mathf.Max(0.001f, mu.y), 1f);
                   ps.umbra = us;
                   ps.umbraTarie = P(ub[4]);
               }
               // a room with no night picture stays as lit as it is painted (the taproom, the shop): so do its people
   ```

3. **`Assets/Scripts/Sat/PersonajSat.cs`**: the shadow is not one of the pictures.

   In place of

   ```csharp
           void Awake()
           {
               m_S = GetComponentsInChildren<SpriteRenderer>(true);
           }
   ```

   put

   ```csharp
           [Tooltip("Umbra de sub tălpi (umbra_om= în fișierul locului); gol = fără.")]
           public SpriteRenderer umbra;
           [Tooltip("Cât de neagră e umbra ziua (0..1), cum s-ar vedea în Photoshop; noaptea, cu o treime mai slabă.")]
           public float umbraTarie = 0.42f;

           void Awake()
           {
               m_S = System.Array.FindAll(GetComponentsInChildren<SpriteRenderer>(true), s => s != umbra);
           }
   ```

4. **`Assets/Scripts/Sat/PersonajSat.cs`**: the shadow comes and goes with them, black.

   In place of

   ```csharp
                   s.color = c;
                   s.enabled = m_A > 0.002f;
               }
           }
   ```

   put

   ```csharp
                   s.color = c;
                   s.enabled = m_A > 0.002f;
               }
               if (umbra == null) return;
               // weaker in the dark; in a room that has no night picture (noaptea = white), the same all day
               float tarie = umbraTarie * (noaptea == Color.white ? 1f : 1f - 0.35f * TimpSat.Noapte);
               umbra.color = new Color(0f, 0f, 0f, FangsHonor.Interfata.FonturiActul1.Voal(tarie) * m_A);
               umbra.enabled = m_A > 0.002f;
           }
   ```

5. **`Assets/Scripts/Sat/ZiNoapte.cs`**: one night takes the place of another without the day showing through.

   In place of

   ```csharp
               Alfa(noapte, n * m_Pondere[0] * vad);
               for (int i = 0; i < variante.Count; i++)
                   Alfa(variante[i].imagine, n * m_Pondere[i + 1]);
   ```

   put

   ```csharp
               // the variants lie over the night's picture, the later ones on top; while one fades into another, each gets what the ones
               // over it leave, so that together they cover the day as much as the night has come (it used to flash through them)
               float deasupra = 0f;
               for (int i = variante.Count - 1; i >= 0; i--)
               {
                   float a = n * m_Pondere[i + 1];
                   Alfa(variante[i].imagine, a / Mathf.Max(0.001f, 1f - deasupra));
                   deasupra += a;
               }
               Alfa(noapte, n * m_Pondere[0] / Mathf.Max(0.001f, 1f - deasupra) * vad);
   ```

### The hamlet's README

1. **`Surse/Satuc/README.md`**: the hamlet made like Baum is in the game.

   In place of

   ```
   **Sătucul refăcut „ca Baumul”** (imagini noi, 24 decembrie 2026; propus de Claude) se pregătește în `nou/` și **nu e încă în joc**: jocul folosește imaginile descrise aici. Cum intră: `nou/integrare.md`.
   ```

   put

   ```
   **Sătucul e refăcut „ca Baumul”** (cerut de autor, 22 decembrie 2026; imaginile, alese de Claude): o hartă goală cu șase piese, cinci locuri de aproape, sala hanului, oamenii la treabă și portretele lor. Cum s-a făcut fiecare imagine: `nou/README.md`. Cum a intrat în joc și cum se scoate: `nou/integrare.md`. Imaginile de dinainte sunt în `vechi2/`.
   ```

2. **`Surse/Satuc/README.md`**: the table: Berta in the yard.

   In place of

   ```
   | Hanul de la drumul mare | `han.txt` | Berta, hangița, 6–23 |
   ```

   put

   ```
   | Hanul de la drumul mare | `han.txt` | Berta, hangița, 6–11 (apoi în sală) |
   ```

3. **`Surse/Satuc/README.md`**: the table: the hall, and Tessa.

   In place of

   ```
   | Casa mesagerilor | `posta.txt` | Tessa, arcașa, 7–19 |
   ```

   put

   ```
   | Sala hanului | `han_sala.txt` | Berta, 11–23, la tejghea; Odo, 19–21, la masă; Tessa, 19–22, lângă vatră | ca la han; se intră pe ușa din stânga a hanului, iar de la 23 la 6 e încuiată |
   | Casa mesagerilor | `posta.txt` | Tessa, arcașa, 7–19 (apoi în sală) |
   ```

4. **`Surse/Satuc/README.md`**: the table: Odo.

   In place of

   ```
   | Bătrânul Odo, grăjdarul, 5–21 | misiunea cailor; noaptea (21–5), la gardul țarcului, se pândesc urmele |
   ```

   put

   ```
   | Bătrânul Odo, grăjdarul, 5–19 (apoi la masă, în sală) | misiunea cailor; noaptea (21–5), la gardul cailor, se pândesc urmele |
   ```

5. **`Surse/Satuc/README.md`**: the table: the well and the road west.

   After

   ```
   | Curtea boierului | `conac.txt` | Boierul Dobromir, 8–20 | calul, zimbracul și scrisoarea |
   ```

   add

   ```
   | Fântâna de la răscruce | pe hartă | nimeni | jgheabul și stâlpul birului, la clic |
   | Drumul mare, spre apus | pe hartă | nimeni | încă nimic: de aici se va pleca spre Altaris |
   ```

6. **`Surse/Satuc/README.md`**: which pictures the old part is about.

   In place of

   ```
   ## Arta

   - **Harta**: `harta/harta.png`
   ```

   put

   ```
   ## Arta

   **În joc sunt imaginile refăcute ca în Baum** (`nou/README.md`, cu rețetele și creditele lor). Ce urmează, până la „Fără Kaia”, e istoria celor de dinainte, care sunt acum în `vechi2/`.

   - **Harta**: `harta/harta.png`
   ```

7. **`Surse/Satuc/README.md`**: the bench's outline.

   In place of

   ```
   are conturul tras pe imaginea de acum a hanului. La hanul nou, din `nou/`, conturul se trage din nou.
   ```

   put

   ```
   are conturul tras pe hanul nou.
   ```

## C. Optional

None of these is needed for the step.

1. **The music of the closed inn.** The inn's yard plays the tavern's music at every hour, also after 23; it did so before, too. Like Baum's tavern, in `Surse/Baum/sat.txt`, in place of the row `sound=han|…`:

   ```
   sound=han|Assets/Audio/Baum/ambianta/taverna_muzica.mp3||0.5|0.5|2|2||
   sound_hour=han|Assets/Audio/Baum/ambianta/sat_noapte.mp3|23:00|05:00|0.8|0
   sound_hour=han|Assets/Audio/Baum/ambianta/sat_zi.mp3|05:00|11:00|0.9|0
   ```

   After step 2, not before; and put the old row back before step 8, because the script looks for it.
2. **The saddle's shed at the pen** (halters on pegs, one long saddle for two on a trestle). In `tarc.txt` its three rows (`loc=`, `contur=`, `vorbeste=sopron`) are ready behind a `#`. They need a talk, `discutie=sopron|sopron||Șopronul cu șei|…`; without one, a click says „Acum nu are nimic de spus.”
3. **Two things painted and never told**: in the hall, three places are laid at the messengers' table and nobody sits there; on the messengers' board nothing is written beside the last three names.
4. **Berta has the same first words** in the yard and at the counter (they now fit both). To give her others in the hall: a talk of its own, and its name as the third field of `vorbeste=hangita_tejghea|Berta|…` in `han_sala.txt`. The shop and the bed hang on the talk `hangita`.
5. **Moving the pieces in the village's editor** (`Tools/img/sat_editor.py`), as one moves people. Today the editor pastes them into the background. The page of `sat_piese.py` (part A) does it already. To have everything in one editor: in `sat_editor.py` send the pieces to the page as a list, like the people; in `sat_editor.html` draw them and give them the people's gestures, and at „Salvează” write `piesa_loc=<id>|<x>|<y>|<height>`; in `sat_imagini.py` (`cu_aranjare`) and in `SatBuilder.cs` (`CuAranjare`) put `piesa_loc` over the fields 3–5 of `piesa=`, as `personaj_loc` is put over `personaj=`.
6. **The preview tool mixes day and night a little otherwise than the game** (`Tools/img/previzualizare_loc.py`): evenly and in screen values, where the game does it softly at both ends (`MomentulZilei.Lin`) and in linear light. It shows only between 18:30 and 22 and between 4:30 and 7:30. `nou/planse/fa_momente.py` has it right, with the warm light of morning and evening too (`--ore 20:15 --imagini <folder>`). To mend the tool itself, copy from there `noapte`, `liniar`, `ecran` and `peste` in place of its own `noapte`, and in `fundal` put `f = peste(f, deschide(nt).resize((W, H), Image.LANCZOS), k)` in place of the `Image.blend` line.
7. **The nine portraits with an emotion** (Tessa 4, Dobromir 2, Berta, Odo and Frida 1 each) go into the game with the calm ones, but nobody shows them yet: a talk in the old format, `discutie=` and `optiune=`, always has `normal` (`DialogSat.Arata`). They will be seen when the hamlet's talks are written as branches, like Baum's (`=== <branch>`, then `boier suparat: …`; the format is at the head of `Surse/Baum/dialoguri.txt`). That is a rewriting of the talks, not a part of this step.

## D. What two packs need after this

### C5, the boyar's gift (`_teste/revizie/runda2/c5_zimbracul_si_calul.md`)

C5 was written over the old hamlet. The rows for its states are already in the new one, so of its part 4.4:

- **Item 4 (the saddled zimbrac): do not add its rows and do not copy the drawing again.** Its place, `0.40|0.98|0.50`, was for the old picture. In `tarc.txt` take the `#` off all eight `vorbeste=` rows (`zimbrac_legat…`, `damb…`): there are four copies of each, for the day, the dusk, the night and the dawn, and all eight need it.
- **Item 5 (the hours until 21): only the numbers.** In `conac.txt`, `boier`, 20 → 21; in `tarc.txt`, `crescatoare`, 19 → 21; in `Surse/Baum/program.txt`, `p=conac` and `p=tarc` the same. Keep the pictures, the places and the names of now. Odo already stays till 21 by himself while `dar_promis` holds and `cal` does not (`grajdar_seara`), the saddle is on the bay (`murg_sa`), and he is in the hall again after the gift (`grajdar_masa_dupa`).
- **Its cut-outs of the bay** (`runda2/c5_imagini/`) come from the old picture of the stables, now `Surse/Satuc/vechi2/zone/grajduri.png`. In the new one there is no „first stall, second stall”: the bay and the dapple grey both eat at the trough.
- **Words to fit**: where Frida has a crook, in the picture she has a bucket on her arm; the zimbrac is not „legat de gard”, he stands behind the gate; the manor's well is at the right of the yard; its note about horned zimbraci no longer holds (none has horns).
- After the gift the bay stays painted at the trough, though the group has left with one. It holds if the stables have two bays; otherwise it asks for a day of the stables without him (`Tools/img/curata_piesa.py`, then its night again).
- Odo's evening words (`grajdar_la_masa`) hold only before the gift; a second one, with `semn=dar_promis,cal`, may be wanted.
- The number of people in its log („5 more people”) will be another.

### C4, the evening at the inn (`_teste/revizie/runda2/c4_grupul.md`, 2.8, 3.8 and step G)

C4 plays it in the inn's yard, with the innkeeper's name only, because there was no hall and no portrait. Now there are both.

- **The scene can stand in the hall**: `view=han_sala`. Its row in the innkeeper's talk is reached in the yard (6–11) and at the counter (11–23), the same talk `hangita`.
- **Berta has portraits**: `hangita`, `normal` and `trist`, in `Surse/Dialog/portrete.txt`.
- **What already fits the picture**: herbs hang from the beam over the counter; the long table stands by the hearth, with bowls on it; stairs go up at the back.
- **What does not**: „Sala hanului e mai mare decât taverna doamnei Agnes.” It is a low room, nearly empty, with the stools turned up on the table at the back: „mai goală” would be true. „În colț, grăjdarii joacă zaruri”: only Odo (19–21, at the long table) and Tessa (19–22, by the hearth) are there. Roderick, who goes to „bătrânul de la grajduri”, finds him at the table.

## E. When a picture has to be made again

Everything that made the present ones is in `nou/README.md`: for each picture the model, the references, the whole prompt, the commands, and beside each picture its recipe (`.txt`). Generating costs credits: the rules are the guide's.

The tools, all in `Tools/img/`, each with a paragraph in `Tools/README.md`, „Satul (Baum)”:

| For | Tools |
|---|---|
| is it like Baum? | `masoara_baum.py` (the numbers of a map, a piece, a place, a person), `desen_din_zi.py --proba` (is it soft?), `plansa_baum.py` (a sheet beside its pair) |
| a piece of the map | `taie_piesa.py`, `margine_curata.py`, `curata_piesa.py`; its night `noapte_din_model.py`, or `noapte_ca_baum.py` and then `noapte_culori.py`; lit `piesa_luminata.py` |
| the empty plain | `pajiste_din_baum.py`, `tusa_din_baum.py`, `stele_din_baum.py` |
| a place, by day | `termina_zona.py`, `potoleste_zona.py`, `toamna.py` |
| a place, by night | `noapte_zona.py`, `umbra_zilei.py`, `desen_din_zi.py`; lit `noapte_luminata.py`; the day seen under the night `zi_sub_noapte.py` |
| people, animals, faces | `om_la_loc.py`, `om_din_bucati.py`, `margine_curata.py` |
| looking at it without Unity | `sat_piese.py`, `previzualizare_loc.py`; `nou/planse/fa_momente.py` (all places at four hours; `--vii` reads the live files), `fa_comparatie.py` (beside Baum) |

What the four stages learned, and what costs most when forgotten:

- **If a day changes, everything made from it is made again**: its night, the lit one, then „devreme”, then „sub_noapte”, in this order; and the saddle on the bay, if the stables' day has moved. For the inn's night, leave out the step with `--peste`: it keeps the night of now outside the right gable.
- **A night must sit exactly over its day** (under a quarter of a pixel): in the game one fades into the other.
- **The sun's shadows do not leave by themselves** from a night made out of a day. Measure the light of each wall, roof and patch of ground on both sides of where the shadow was: at most 1.35 between them, as on the roof of Baum's tavern.
- **A model keeps the face of the picture it edits.** With Agnes's portrait as the base, the innkeeper came out as Agnes with grey hair, though the prompt said otherwise and every number was good. The base is our own person; Act 1's portrait is given only for the frame and the light.
- **Do not show the model a picture of Baum „as an example” when the building must be kept**: it painted the tavern's ground floor under the inn's porch. Nights and lit windows are made with the tools.
- **No building of Baum may appear as such in the hamlet, and no zimbrac has horns.** They are the author's rules.
- An emotion of a portrait: only the brows, the lids and the mouth move; the eyes stay the painted ones.
- Seedream leaves a pale line on the edge of a piece's patch of ground: `margine_curata.py --strange 1`. GPT Image keeps a building's design well, but comes out lighter, more coloured and more „drawn”.
- Numbers alone are not enough: a face, a doubled animal, a shadow that points the wrong way pass them all. Look at each picture at its true size, beside its pair.

A picture made again goes into `nou/`, then over the one with the same name in `Surse/Satuc/`; then steps 4 and 5.

## Where the old numbers went

Other files still name parts of the notes that were here before:

| Before | Now |
|---|---|
| 1, 4 (tools, recipe) | E |
| 2.1 (moving pieces in the editor) | C.5, A |
| 2.2 (the shadow under people) | B, „The code” |
| 2.4, 7.5 (portraits) | step 4 and B |
| 3, 5.1, 6.1, 7.1 (pictures to copy) | step 2 |
| 5.2, 6.3 (the specs) | B, „The specs” |
| 5.3, 6.6, 7.6 (the well's talk, words to fit) | B, „The talks”; C |
| 5.5, 6.7, 7.7 (what to look at) | step 6 |
| 6.2, 7.2 (hours) | 6.2, A |
| 6.4, 6.5, 7.3 (the hall's door, what is locked, the cards) | B, „The rows of the other files”; 6.3 |
| 6.8 (one night over another) | B, „The code” |
| 7.4 (the gift) | 6.4, D |
