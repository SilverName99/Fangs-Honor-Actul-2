# Roderick: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă (varianta obișnuită, fără steag)

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `roderick_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Roderick Lightfinder/Roderick idle.png`, 601×879), adusă la RGBA. E referința.
- `roderick_idle_gen.png` (1664×2496): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same man, the same face, hair and beard, the same dark navy quilted tunic with gold trim, the same leather belts, bracers, trousers and boots, the same long steel sword in the same hand at the same angle, the same fighting stance with the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing right. Do not change the pose, the design or the colors. Framing: his whole body from the top of his head down to his boots, the whole sword with its tip inside the frame, nothing cut off, with a little empty space around him. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `roderick_idle.png` (1025×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Roderick/roderick_idle_gen.png Surse/Roderick/roderick_idle.png --height 1600 --margin 12 --threshold 8
```

**Specificațiile:**
- `roderick_lupta.rig.json`: 15 oase și 8 bucăți, trasate de Claude:
  - capul;
  - brațul cu sabia (cel din față, spre noi), cu mâna și sabia pe osul mâinii;
  - brațul întins (cel din spate, desenat în spatele trunchiului);
  - cele două picioare, care urcă sub haină;
  - trunchiul cu haina.
  - Completările acoperă ce e ascuns: gâtul sub cap, haina sub sabie și sub mână, umerii sub brațe, coapsele sub haină.
- `roderick_lupta_idle.txt`: animația (1,6 s). Corpul coboară 9 px și își mută puțin greutatea în față, tălpile rămân pe loc, pieptul respiră, capul și brațele urmează cu mică întârziere. Mâna din față, cea deschisă, urcă și coboară puțin (12 px), puțin după corp: cotul o urmează, iar palma își păstrează unghiul (`reach=`; cerut de autor, 13 decembrie 2026, în locul rotirii de la umăr și din încheietură). Conturul brațului cuprinde toată marginea de jos a mânecii, până la golul de sub ea, ca să nu rămână nimic pe loc.
- `roderick_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 226, ca fața (de la ochi la bărbie, ~95 px pe desen) să fie cât a lui Vale în luptă (0,42 unități). Roderick are ~7,1 unități, puțin mai înalt decât Vale (6,6).

**Ce iese în Unity:** `Assets/Art/Personaje/Roderick/`: `Roderick.psb`, `Roderick_Stat.anim`, `Roderick.controller` și `Roderick.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Roderick/roderick_lupta.rig.json _teste/roderick/bucati
python Tools/rig/rig_mesh.py _teste/roderick/bucati _teste/roderick/roderick_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/roderick/bucati Assets/Art/Personaje/Roderick/Roderick.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Roderick
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Roderick.psb\", 226]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Roderick.psb\", \"_teste/roderick/roderick_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Roderick/roderick_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Roderick/roderick_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Roderick.psb\", \"$R/Roderick.prefab\", \"$R/Roderick.controller\"]"
```

**Contururile și oasele** le-a trasat Claude, apoi autorul le-a mutat în editor (13 decembrie 2026). A pus din nou tot scheletul (trunchiul, șoldurile și genunchii mai sus, umerii, coatele, încheieturile) și a tras strâns capul, mâna cu sabia, sabia, brațele și picioarele. Editorul: `python Tools/rig/rig_editor.py Surse/Roderick/roderick_lupta.rig.json _teste/roderick/editor_contururi.html`; „Salvează” descarcă fișierul, care se pune în locul celui de aici.

## În luptă

- Fișa și cele 4 abilități (Lovitura, Străpungerea, Riposta, Strigătul Străjii, alese de autor): `Surse/luptatori.txt`. Cifrele sunt **de hotărât**.
- Fața și portretul: din `Roderick Lightfinder normal.png` (`Tools/img/pregateste_interfata.py`).

### Imaginile autorului (13 decembrie 2026)

Autorul le-a făcut în ChatGPT; originalele stau în `Fangs&Honor Visual Novel/Actul 2/Personaje/Roderick` și n-au fost atinse. Aici sunt copiate cu nume după regulă:

| Aici | Originalul |
|---|---|
| `roderick_lovitura.png` | `Lovitura.png` |
| `roderick_strapungerea.png` | `Străpungerea.png` |
| `roderick_riposta.png` | `Riposta.png` |
| `roderick_strigatul_strajii.png` | `Strigătul Străjii.png` |
| `roderick_lovit.png` | `Lovit.png` |
| `roderick_ferit.png` | `Ferit.png` |
| `roderick_iconita_lovitura.png` | `Iconița Lovitura.png` |
| `roderick_iconita_strapungerea.png` | `iconita Străpungerea.png` |
| `roderick_iconita_riposta.png` | `iconita Riposta.png` |
| `roderick_iconita_strigatul_strajii.png` | `iconita Strigătul Străjii.png` |

**În joc, prin `Tools/img/curata_desen.py`, la fel ca la Vale** (scoate praful de pe margine, face opac trupul, netezește granulația paletei, taie cu 4 px margine):

```bash
python Tools/img/curata_desen.py Surse/Roderick/roderick_lovitura.png Assets/Art/Lovituri/Roderick_Lovitura.png --margin 4 --denoise 5
python Tools/img/curata_desen.py Surse/Roderick/roderick_strapungerea.png Assets/Art/Lovituri/Roderick_Strapungere.png --margin 4 --denoise 5
python Tools/img/curata_desen.py Surse/Roderick/roderick_riposta.png Assets/Art/Lovituri/Roderick_Riposta.png --margin 4 --denoise 5
python Tools/img/curata_desen.py Surse/Roderick/roderick_strigatul_strajii.png Assets/Art/Lovituri/Roderick_Strigat.png --margin 4 --denoise 5
python Tools/img/curata_desen.py Surse/Roderick/roderick_lovit.png Assets/Art/Lovituri/Roderick_Lovit.png --margin 4 --denoise 5
python Tools/img/curata_desen.py Surse/Roderick/roderick_ferit.png Assets/Art/Lovituri/Roderick_Ferit.png --margin 4 --denoise 5
python Tools/img/pregateste_interfata.py "<folderul Fangs&Honor Visual Novel>" iconite   # iconițele, în Assets/Art/Interfata/Abilitati/Roderick_*.png
```

**Mărimea** fiecăreia față de el pe câmp (`Surse/luptatori.txt`, ultimul număr la abilități; `Surse/lovituri.txt` la lovit și ferit), potrivită după cap cu desenul de pe câmp (`Roderick_Stat.png`). Fața s-a potrivit automat (OpenCV, SIFT, cu RANSAC); la „Lovit”, unde capul e dat pe spate, după ochi. Ies: Lovitura 0,93, Străpungerea 0,73 (fandare joasă), Riposta 0,96, Strigătul 1,19 (cu sabia sus), Lovit 0,97, Ferit 0,945.

**Urmele** (cerut de autor):
- Lovitura: un arc pe direcția tăieturii, de deasupra gărzii până la vârf (vârful la 0,993/0,785, garda la 0,56/0,47);
- Străpungerea (sabia ținută cu două mâini): dâra dreaptă pe linia lamei (vârful la 0,996/0,285, garda la x 0,667);
- Riposta și Strigătul: niciuna.

**Riposta** (cerut de autor): cât ține, cine îl lovește de aproape și îl lasă în picioare primește înapoi Lovitura, cu imaginea și arcul ei, **în aceeași scenă a loviturii**. Cei doi nu se mai retrag la locurile lor: după lovitură, Roderick își întoarce Lovitura asupra celui care l-a lovit, care apare la rândul lui lovit (sau ferindu-se). Abia apoi se retrag amândoi.

**Strigătul Străjii:** pe fiecare aliat care primește atacul în plus, un efect mic și cald, o strălucire portocalie cu jar care urcă (`vizual=Strigat`, desenat în cod).

**Căzut:** imaginea autorului (ChatGPT, 14 decembrie 2026; originalul `Actul 2/Personaje/Roderick/Cazut.png`, aici `roderick_cazut.png`), culcat, cu sabia lângă el: `python Tools/img/curata_desen.py Surse/Roderick/roderick_cazut.png Assets/Art/Lovituri/Roderick_Cazut.png --margin 4 --denoise 5`. Mărimea, ca la Elian: lungimea imaginii cam cât el în picioare, deci 0,30. În locul celei provizorii (desenul de pe câmp, culcat pe spate).
