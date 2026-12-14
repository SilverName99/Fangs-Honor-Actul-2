# Fratele Elian: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă

Cerut de autor (13 decembrie 2026): statul în luptă din poza de luptă din Actul 1, pe oase, ca la Vale și la lup.

**Sursa:**
- `elian_idle_act1.png`: poza din Actul 1 (`Actul 1/Personaje/Fratele Elian/Fratele Elian idle.png`, 601×897), adusă la RGBA. E referința.
- `elian_idle_gen.png` (1664×2496): aceeași poză, regenerată mare cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite), cu poza din Actul 1 ca imagine 1. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same young monk, the same face, the same hood, the same patched sandy-beige robe over the blue tabard with the gold diamond emblem, the same rope belt with tassels, the same glowing light in both open hands, the same boots, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing right. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `elian_idle.png` (896×1600): cea regenerată, tăiată la ce se vede și adusă la 1600 px înălțime; din ea se fac oasele.

```bash
python Tools/img/crop_alpha.py Surse/Elian/elian_idle_gen.png Surse/Elian/elian_idle.png --height 1600 --margin 12 --threshold 30
```

**Specificațiile:**
- `elian_lupta.rig.json`: 21 de oase și 10 bucăți: capul cu gluga, cele două mâneci largi de la cot în jos, mâinile (fiecare o bucată pe osul ei, cu contur strâns), cele două sfori cu ciucuri de la brâu, cizmele și rasa, cu brațele de sus. Picioarele au oase, dar sub rasă se văd doar cizmele. Brațul din dreapta (cel din spate) e desenat în spatele rasei. Completările: gâtul sub glugă, rasa sub mâneca dinspre noi și sub mână, mâneca din spate sub rasă, cizmele sub tivul rasei, tabardul sub sfori.
  - Partea care atârnă din fiecare mânecă are osul ei (`maneca_s`, `maneca_f`, din antebraț), iar mânecile sunt tăiate prin golul dintre ele și rasă, ca rasa să rămână pe trunchi.
  - Fiecare sfoară are două oase (`snur_a1`, `snur_a2` pentru cea scurtă; `snur_b1`, `snur_b2` pentru cea lungă), din nod. Contururile lor sunt trase după culoare (sfoara e deschisă și caldă, tabardul albastru închis, dunga aurie mai saturată).
  - Fiecare sfoară își ia cu ea și umbra de pe tabard: marginea închisă de până la 6 px din jur și, sub ciucuri, umbra aruncată, până la 14 px. Altfel umbra ar rămâne pe loc când sfoara pleacă. Ce e dincolo de sfoara propriu-zisă (`feather.core`) se estompează pe 10 px. Așa, peste dunga aurie, umbra o întunecă puțin, fără să lase un petic de tabard.
  - Sub sfori, rasa își ia partea ascunsă (`hidden_from`) din `elian_idle_fara_sfori.png`: desenul fără sfori, refăcut cu `Tools/img/umple_textura.py`, din petice de țesătură de alături. Zonele sunt în `elian_umplere.json`: dunga aurie se umple doar din dungă, rasa din rasă, iar tabardul din tabard. Brâul nu e luat ca model. Dunga e copiată întreagă, de cu 180 px mai jos, după marginea ei măsurată (e puțin curbă), cu tot cu cusătura (cerut de autor, 13 decembrie 2026: în spatele sforilor să fie curat).
- `elian_lupta_idle.txt`: animația (1,8 s). Corpul coboară 6 px din genunchi, fără să-și mute greutatea, ca rasa să nu alunece peste cizme; cizmele rămân pe loc. Pieptul respiră, capul se mișcă puțin, iar mânecile și mâinile se leagănă încet, ca și cum ar ține lumina. Partea care atârnă din mâneci și sforile se clatină după antebraț și după corp, puțin mai târziu, cu o a doua legănare mică de două ori pe buclă (cerut de autor, 13 decembrie 2026).
- `elian_stari.txt`: Animator-ul, cu o singură stare, „Stat”. Parametrul `Faza` spune de unde pornește bucla.

**Mărimea:** PPU 221, ca fața (de la ochi la bărbie, ~93 px pe desen) să fie cât a lui Vale în luptă (0,42 unități). Elian are ~7,2 unități, cât Roderick.

**Ce iese în Unity:** `Assets/Art/Personaje/Elian/`: `Elian.psb`, `Elian_Stat.anim`, `Elian.controller` și `Elian.prefab` (varianta PSB-ului, cu Animator și Sorting Group).

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/img/umple_textura.py Surse/Elian/elian_lupta.rig.json snur_a,snur_b Surse/Elian/elian_idle_fara_sfori.png --regions Surse/Elian/elian_umplere.json --near 0.01
python Tools/rig/rig_cut.py Surse/Elian/elian_lupta.rig.json _teste/elian/bucati
python Tools/rig/rig_mesh.py _teste/elian/bucati _teste/elian/elian_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/elian/bucati Assets/Art/Personaje/Elian/Elian.psb
U="unity command script run --project-path ."
R=Assets/Art/Personaje/Elian
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$R/Elian.psb\", 221]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$R/Elian.psb\", \"_teste/elian/elian_lupta.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Elian/elian_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Elian/elian_stari.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args "[\"$R/Elian.psb\", \"$R/Elian.prefab\", \"$R/Elian.controller\"]"
```

**Contururile și oasele** le-a trasat Claude, apoi autorul le-a mutat în editor (13 decembrie 2026). A pus din nou tot scheletul (trunchiul, șoldurile și genunchii mai sus, umerii și coatele), a tras mâinile strâns, fără rasa din spatele lor, și a lăsat brațele de sus cu trunchiul: bucata fiecărui braț începe de la cot. Editorul: `python Tools/rig/rig_editor.py Surse/Elian/elian_lupta.rig.json _teste/elian/editor_contururi.html`; „Salvează” descarcă fișierul, care se pune în locul celui de aici.

## În luptă

- Fișa și cele 4 abilități (Vindecarea, Lumina orbitoare, Scutul de lumină, Razele arzătoare, alese de autor): `Surse/luptatori.txt`. Cifrele sunt **de hotărât**.
- Fața și portretul: din `Fratele Elian normal.png` (`Tools/img/pregateste_interfata.py`).

### Imaginile autorului (13 decembrie 2026)

Autorul le-a făcut în ChatGPT; originalele stau în `Fangs&Honor Visual Novel/Actul 2/Personaje/Elian` și n-au fost atinse. Aici sunt copiate cu nume după regulă:

| Aici | Originalul |
|---|---|
| `elian_vindecarea.png` | `Vindecarea.png` |
| `elian_lumina_orbitoare.png` | `Lumina orbitoare.png` |
| `elian_scutul_de_lumina.png` | `Scutul de lumină.png` |
| `elian_razele_arzatoare.png` | `Razele arzătoare.png` |
| `elian_lovit.png` | `Lovit.png` |
| `elian_ferit.png` | `Ferit.png` |
| `elian_cazut.png` | `Cazut.png` |
| `elian_iconita_vindecarea.png` | `Iconița Vindecarea.png` |
| `elian_iconita_lumina_orbitoare.png` | `Iconița Lumina orbitoare.png` |
| `elian_iconita_scutul_de_lumina.png` | `Iconița Scutul de lumină.png` |
| `elian_iconita_razele_arzatoare.png` | `Iconița Razele arzătoare.png` |

**În joc**, ca la Vale și Roderick: `python Tools/img/curata_desen.py Surse/Elian/elian_<nume>.png Assets/Art/Lovituri/Elian_<Nume>.png --margin 4 --denoise 5` (Vindecarea, LuminaOrbitoare, ScutulDeLumina, RazeleArzatoare, Lovit, Ferit, Cazut), iar iconițele cu `pregateste_interfata.py ... iconite` (în `Assets/Art/Interfata/Abilitati/Elian_*.png`).

La **Razele arzătoare**, lumina din mâna dreaptă e desenată ca un fum de lumină. După curățare, părțile ei subțiri rămân străvezii, iar pe fundalul întunecat arată ca o bucată tăiată din lumină. Lumina din stânga o tăia marginea de sus a desenului. **Cerut de autor** (14 decembrie 2026): să nu mai pară tăiată. Imaginea din joc trece și prin `Tools/img/lumina_rotunda.py`, care pune sub fiecare mână o strălucire rotundă în culoarea luminii:

`python Tools/img/lumina_rotunda.py Assets/Art/Lovituri/Elian_RazeleArzatoare.png Assets/Art/Lovituri/Elian_RazeleArzatoare.png --margine 100,80 --lumina 0.866,0.101,0.085 --lumina 0.19,0.06,0.07 --puncte "0.151,0.045;0.864,0.108"`

Pânza crește cu 100 px sus și câte 80 px în lături (1002×1526 → 1162×1626), ca strălucirile să se stingă înainte de margine. Mărimea abilității crește la fel, de la 1,15 la 1,225, așa că figura rămâne cât era. Palmele ajung la 0,199/0,104 și 0,814/0,163.

**Mărimea**, potrivită după cap cu `Elian_Stat.png`: Vindecarea 1,03, Lumina orbitoare 1,10, Scutul 1,036, Razele 1,15, Lovit 1,04, Ferit 1,05. Căzut: înălțimea imaginii e 0,35 din el în picioare, iar lungimea ei cam cât el în picioare.

**Palmele** din care pleacă lumina, în fiecare imagine (`palme=` în `Surse/luptatori.txt`): Vindecarea 0,661/0,213 și 0,925/0,18; Lumina orbitoare 0,864/0,09; Scutul, ovalul din mână, 0,843/0,153; Razele, ambele mâini ridicate, 0,199/0,104 și 0,814/0,163 (pe imaginea lărgită; pe cea curățată erau 0,151/0,045 și 0,864/0,108).

**Efectele** se mișcă în joc și sunt alese de Claude (cu mână liberă de la autor); vezi `Surse/Efecte/lumina/README.md`:
- **Vindecarea:** lumina curge din palmă spre aliat, care se luminează cald, cu scântei care urcă și viața primită (verde). Un căzut e ridicat: o rază cade pe el și se ridică.
- **Lumina orbitoare:** o rază scurtă din palmă și un fulger alb pe fața inamicului, cu „Orbit”; apoi, pe câmp, semnul mic de orbit deasupra lui, cât își pierde tura. Poate rata (precizia lui contra eschivei).
- **Scutul de lumină:** lumina curge spre aliat, iar scutul apare în fața lui și rămâne pe câmp, pâlpâind, până oprește o lovitură. Atunci se sparge în cioburi de lumină, cu „Oprit”.
  - **Scutul e al autorului** (cerut de autor, 14 decembrie 2026), în locul celui generat (`Surse/Efecte/lumina/scut.png`). Vine din Actul 1, `Personaje/Fratele Elian/Fratele Elian scutul.png`, copiat aici ca `elian_scutul.png`; originalul n-a fost atins.
  - E desenat cu transparență. `python Tools/img/efecte_lumina.py` îl face lumină pe negru (culoarea înmulțită cu opacitatea), ca celelalte lumini ale lui Elian, în `Assets/Art/Efecte/Lumina/Scut.png`.
  - E cât personajul de înalt (cerut de autor), așezat pe mijlocul lui. E desenat cu marginea luminoasă spre dreapta, așa că se întoarce spre inamici. E puțin mai cald la culoare, dar nu portocaliu, fiindcă e auriu deja.
- **Razele arzătoare:** pe fiecare inamic de pe linia aleasă cade o rază, una după alta. Razele vin oblic, din stânga sus, mai groase cu cât e dauna mai mare, și se opresc pe inamic, cu scântei acolo unde îl ating (cerut de autor). Cad pe pieptul lui, măsurat în imaginea lui de `LovituraBuilder`; înainte, la o imagine cu loc gol deasupra capului (orcul lovit), se opreau deasupra lui (cerut de autor, 14 decembrie 2026). Una care ratează cade în spatele lui (cerut de autor): trece pe după el, desenată în spatele imaginii lui, și intră în pământ dincolo de spatele lui, unde se vede, deasupra panoului. Pe câmp, urma arsă rămâne tot în spatele lui (peste drum, sub luptători; înainte stătea sub drum și nu se vedea); una care nimerește lasă la picioarele lui doar o urmă mică, din scânteile care cad.

**Căzut:** imaginea autorului, culcat, pe câmp până la sfârșitul luptei, respirând ușor din cod (`SemnePeCamp`).
