# Tools

Unelte pentru personajele animate din oase (2D Animation, PSD Importer). Stau în afara `Assets/`, deci Unity nu le compilează în joc.

## rig/: de la un desen la un PSB cu bucăți (Python)

Instalare: `pip install -r Tools/rig/requirements.txt` (numpy, Pillow, OpenCV).

1. `rig_grid.py desen.png grila.jpg [pas]` pune o grilă cu coordonate peste desen, ca să alegi oasele și contururile.
2. Scrii specificația desenului, `X.rig.json`: oasele, bucățile (rigide pe un os sau moi pe un lanț de oase), umplerile pentru părțile ascunse și ordinea de desenare. Formatul e descris la începutul lui `rig_cut.py`.
3. `rig_cut.py X.rig.json bucati/` taie desenul. Fiecare pixel vizibil ajunge într-o singură bucată. Unealta umple ce rămâne ascuns sub alte bucăți și verifică dacă bucățile puse la loc refac desenul.
4. `rig_pose.py bucati/ poza.png 0.5 os=grade ...` face o previzualizare rapidă, rigidă, pe magenta, ca să se vadă găurile.
5. `rig_mesh.py bucati/ X.rig.txt` face rețelele și greutățile pentru îndoirea moale. Scrie un singur fișier text pentru Unity, cu pânza, oasele, bucățile și rețelele.
6. `rig_psb.py bucati/ X.psb` scrie PSB-ul cu straturi și îl citește înapoi, ca verificare.

`rig_overlay.py X.rig.json bucati/ contur.png [scară] [x0,y0,x1,y1]` desenează conturul fiecărei bucăți și oasele peste desen. Ce s-a completat sub alte bucăți apare hașurat. Cu el verifici și corectezi contururile.

`img_align.py original.png editat.png aliniat.png` aliniază o editare a desenului, de exemplu din AI, peste original, înainte să iei din ea părți ascunse.

`weapon_prep.py arma.png Arma.png --pommel x,y --guard x,y --tip x,y [--hilt-px N] [--offset x,y]` pregătește o armă pentru mână:
- lama culcată spre dreapta;
- pivotul unde o ține mâna;
- mărimea după mâner (de la măciulie la gardă), ca orice armă pregătită pentru aceeași mână să se potrivească la fel.

Scrie și un `.json` cu pivotul.

## unity/: în Editorul deschis

Rulezi cu `unity command script run --file Tools/unity/<fișier>.cs --entry <Clasă.Metodă> --args '[...]'`:

- `RigBuilder.cs`
  - `Configure`: setările de import ale PSB-ului (mozaic, personaj, PPU, mipmaps, sprite-uri refăcute din straturi).
  - `Rig`: oasele și rețelele din `.rig.txt`.
  - `Hierarchy`: lista prefab-ului generat.
  - `Weapon`: importă o armă pregătită cu `weapon_prep.py` (pivotul din `.json`, același PPU ca personajul).
  - `Variant`: varianta de prefab a personajului, cu Animator și Sorting Group.
  - `WeaponSlot`: obiectul „Arma” de pe osul mâinii, desenat în locul stratului cu arma din PSB, plus componenta `ArmaInMana`.
- `AnimBuilder.cs`
  - `Idle` și `Walk`: animațiile de stat pe loc și de mers, din fișiere text. Formatul e la începutul fișierului.
  - `Idle` cu `root`, `bob` și `plant` face statul în luptă: corpul coboară și urcă, iar tălpile rămân pe loc.
  - `Controller`: Animator-ul cu stările „Stat” și „Mers”.
  - `Render`: cadre PNG ale unei animații, în edit mode, pe fundal magenta.
  - `CapturePlay`: cadre PNG din Play.

Exemplele din capul fișierelor sunt pentru Git Bash. În Windows PowerShell 5.1, ghilimelele din `--args` se scriu `\"`.
