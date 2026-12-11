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

`img_align.py original.png editat.png aliniat.png` aliniază o editare a desenului, de exemplu din AI, peste original, înainte să iei din ea părți ascunse.

## unity/: în Editorul deschis

Rulezi cu `unity command script run --file Tools/unity/<fișier>.cs --entry <Clasă.Metodă> --args '[...]'`:

- `RigBuilder.cs`
  - `Configure`: setările de import ale PSB-ului (mozaic, personaj, PPU, mipmaps, sprite-uri refăcute din straturi).
  - `Rig`: oasele și rețelele din `.rig.txt`.
  - `Hierarchy`: lista prefab-ului generat.
- `AnimBuilder.cs`
  - `Idle` și `Walk`: animațiile de stat pe loc și de mers, din fișiere text. Formatul e la începutul fișierului.
  - `Controller`: Animator-ul cu stările „Stat” și „Mers”.
  - `Render`: cadre PNG ale unei animații, în edit mode, pe fundal magenta.
  - `CapturePlay`: cadre PNG din Play.

Exemplele din capul fișierelor sunt pentru Git Bash. În Windows PowerShell 5.1, ghilimelele din `--args` se scriu `\"`.
