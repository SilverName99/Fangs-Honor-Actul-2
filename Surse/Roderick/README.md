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

## Pe drum

Cerut de autor (23 decembrie 2026): Roderick merge și el, pe drumul văzut de aproape, când e în grup. Făcut în tura de noapte (24 → 25 decembrie 2026), întâi fără Unity; **în joc din 25 decembrie 2026** (importul, codul și scenele: `Surse/Revizie25dec/mers/UNITY.md`). Cum arată: `Surse/Revizie25dec/mers/planse/` (`roderick_mers.gif`, `cinci_in_mers.jpg`, `grup_pe_drum.jpg`).

**Desenele** (cum s-au generat: `Surse/Revizie25dec/mers/README.md`), curățate de `curata_desene.py`, de acolo, pe aceeași pânză:
- `roderick_mers.png` (866×1600): mersul, în poza de contact, din lateral, spre dreapta. Fără marginea albăstruie, fără pata de pe limba curelei și fără dâra de sub călcâi.
- `roderick_odihna.png` (588×1600): statul pe loc, din trei sferturi. În plus, fără a doua lamă, pe care generarea o desenase în stânga (sabia lui e una singură, la șold), și cu vârful lamei, rupt lângă degete, tras din nou (alese de Claude).

**Specificațiile** (oasele și contururile, trasate de Claude):
- `roderick_mers.rig.json`: 21 de oase, 9 bucăți: capul, cele două brațe, sabia, poala hainei (în față și în spate, fiecare pe osul ei), cele două picioare și trunchiul.
  - **Vârful cizmei are osul lui** (`degete_picior_fata`, `degete_picior_spate`), spre deosebire de ceilalți trei: cizma se rulează pe pământ când împinge, în loc să se ridice toată pe vârf.
  - **Ce e ascuns** e pictat în `roderick_mers_ascuns_*.png`, cu `ascunse.py`: coapsele continuă sub haină până la șold, cu pânza lor (cea din spate, copiată din cea din față, mai închisă), iar haina, sub brațul apropiat și sub poala din față.
  - **Sabia, sub haină și sub curea, e exact cât lama:** partea ascunsă merge între marginile ei, cu aceeași linie luminoasă, și se oprește acolo (`feather`). La fel, mâneca din spate se oprește pe marginea ei. Verificat pe magenta, în tot mersul: `roderick_mers_mijloc.jpg`, iar înainte și acum, `roderick_mers_sabia_inainte_acum.jpg`. Pe gri, o bucată pictată prea lat nu se vede. Editorul de contururi păstrează `feather`, dar nu-l arată: dacă muți conturul sabiei sau al mânecii, mută-l și pe el, în fișier.
- `roderick_odihna.rig.json`: 17 oase, 8 bucăți: poala hainei e una singură, iar sabia stă pe șold. Haina de sub brațul apropiat: `roderick_odihna_ascuns.png`. Și aici, ce e ascuns se oprește pe marginea lui (`feather`): haina, sub mâna din față, și brațul din spate, în spatele lamei. Verificat pe magenta: `roderick_odihna_cadre.jpg`.

**Animațiile** (alese de Claude):
- `roderick_mers_walk.txt`: merge ca un soldat bătrân al Străjii, drept și măsurat, cu pas lung (500 px, 2,03 unități; Finn 1,90, Elian 2,27) și rar (1,1 pași pe secundă; bucla, 1,80 s). Capul stă, sabia abia se clatină (0,6°), poala din față merge cu coapsa de sub ea. Corpul urcă și coboară 14 px, genunchiul stă îndoit 17–28° cât ține corpul, iar talpa de pe pământ se abate cel mult 2,6 px de la locul ei (Finn: 3,5).
- `roderick_odihna_idle.txt`: statul pe loc (2,8 s). Corpul coboară doar 0,7 px, ca genunchii să nu se îndoaie mai mult decât ai lui Finn (~4°); pieptul respiră, brațele și poala vin puțin după.
- `roderick_drum_stari.txt`: Animator-ul de drum, cu Odihna și Mers, ca la Finn. Și în luptă, pe drum, stă în Odihna.

**Mărimea:** PPU 246 la amândouă, ca la Finn: fața iese cât a lui, iar Roderick are 6,44 unități.

**Ce iese în Unity:** `Assets/Art/Personaje/Roderick/`: `Roderick_Mers.psb`, `Roderick_Odihna.psb`, clipurile lor și `Roderick_Drum.prefab`, cu `Roderick_Drum.controller`. `Roderick.prefab` din luptă rămâne neatins.

**Refacerea** (Git Bash, din rădăcina proiectului), apoi pașii 1 și 2 din `UNITY.md`:

```bash
M=Surse/Revizie25dec/mers
python $M/curata_desene.py                      # doar dacă se schimbă desenele; le face și pe ale lui Bram
for n in mers odihna; do
  python $M/ascunse.py roderick_$n
  python Tools/rig/rig_cut.py Surse/Roderick/roderick_$n.rig.json $M/unity/bucati/roderick_$n
  python Tools/rig/rig_mesh.py $M/unity/bucati/roderick_$n $M/unity/roderick_$n.rig.txt
done
python Tools/rig/rig_psb.py $M/unity/bucati/roderick_mers $M/unity/Roderick_Mers.psb
python Tools/rig/rig_psb.py $M/unity/bucati/roderick_odihna $M/unity/Roderick_Odihna.psb
python $M/planse.py roderick grup               # planșele și GIF-urile, fără Unity
```

Contururile se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Roderick/roderick_<mers|odihna>.rig.json _teste/roderick_<mers|odihna>/editor_contururi.html`.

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
