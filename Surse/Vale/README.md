# Vale: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă, cu sabie și scut

**Sursa:** `vale_sabie_scut_idle_mare.png` (878×1600), refăcut pe 13 decembrie 2026, pentru că desenul vechi (491×854, cu 256 de culori) se pixela pe un ecran mare. Autorul a lăsat la Claude să hotărască dacă îl reface.
- `vale_sabie_scut_idle.png` (491×854): desenul vechi, copiat din Actul 1 (`Actul 1/Personaje/Vale Lightfinder/Sabie scut/vale_sabie_scut_idle.png.png`), adus la RGBA. Rămâne ca referință.
- `vale_idle_act1.png`: același desen, trimis la Higgsfield ca imagine 1.
- `vale_idle_gen.png` (1664×2496): același desen, regenerat mare cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite), ca la ceilalți luptători. Promptul:

  > Redraw image 1 exactly, at much higher resolution and with crisp fine detail. Keep everything identical: the same young man, the same face and messy brown hair, the same cream linen shirt, dark brown leather vest, belt with pouch, layered brown tunic skirt, brown trousers and tall boots, the same sword in his right hand at the same angle, the same round wooden shield with iron rim on his left arm, the same pose of the arms, legs and feet, the same proportions and the same three-quarter view facing right. Do not change the pose, the design or the colors. Framing: the whole body from the top of the head down to the feet, the whole sword and the whole shield inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of image 1, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

- `vale_sabie_scut_idle_mare.png`: cel regenerat, tăiat la ce se vede și adus la 1600 px înălțime (`python Tools/img/crop_alpha.py Surse/Vale/vale_idle_gen.png Surse/Vale/vale_sabie_scut_idle_mare.png --height 1600 --margin 12 --threshold 30`).

**Ales de Claude:** oasele, bucățile și animația au rămas cele aprobate de autor. Fiecare punct din specificații a fost mutat pe desenul mare:
- desenul nou se potrivește peste cel vechi la scara 1,8726, deplasat cu (1,32; −2,64) px, iar siluetele se suprapun în proporție de 97%;
- razele și pașii rețelei sunt înmulțiți cu 1,8726;
- PPU e tot de atâtea ori mai mare (175 → 327,7), deci Vale are aceeași mărime în lume, iar armele și `Vale.prefab` rămân cum erau.

Desenul și PSB-ul vechi sunt pe PC, în `_teste/vale_lupta_vechi/`.

**Specificațiile:**
- `vale_lupta.rig.json`: oasele, bucățile și completările de sub lamă, scut, pumn și pulpane;
- `vale_lupta_idle.txt`: animația.

**Ce iese în Unity:**
- `Assets/Art/Personaje/Vale/Vale_Lupta.psb`, cu prefab-ul `Vale_Lupta.prefab` (Animator și `ArmaInMana`);
- `Vale_Lupta.controller` și `Vale_Lupta_Stat.anim`;
- armele `Assets/Art/Arme/Sabie_Fier.png` și `Sabia_Tatalui.png`, imaginile obiectelor din Actul 1 (`Interfata/iteme/sabie.png` și `quest items/sabia_tata.png`, copiate în `Surse/Arme`). Se aleg din Inspector, la `Arma In Mana`, și în Play;
- scena `Assets/Scenes/Test_ValeLupta.unity`.

**Refacerea** (Git Bash, din rădăcina proiectului, cu Editorul deschis):

```bash
python Tools/rig/rig_cut.py Surse/Vale/vale_lupta.rig.json _teste/vale_lupta/bucati
python Tools/rig/rig_mesh.py _teste/vale_lupta/bucati _teste/vale_lupta/vale_lupta.rig.txt
python Tools/rig/rig_psb.py _teste/vale_lupta/bucati Assets/Art/Personaje/Vale/Vale_Lupta.psb
# armele: imaginile obiectelor, cu mânerul la fel de lung ca sabia din desen (96.96 px)
python Tools/rig/weapon_prep.py Surse/Arme/sabie_fier.png Assets/Art/Arme/Sabie_Fier.png \
  --pommel 45,485 --guard 157.5,368.1 --tip 505,7 --hilt-px 96.96 --json _teste/vale_lupta/Sabie_Fier.json
python Tools/rig/weapon_prep.py Surse/Arme/sabia_tata.png Assets/Art/Arme/Sabia_Tatalui.png \
  --pommel 53.3,483.3 --guard 162.4,371 --tip 507,18 --hilt-px 96.96 --json _teste/vale_lupta/Sabia_Tatalui.json
U="unity command script run --project-path ."
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args '["Assets/Art/Personaje/Vale/Vale_Lupta.psb", 327.7]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args '["Assets/Art/Personaje/Vale/Vale_Lupta.psb", "_teste/vale_lupta/vale_lupta.rig.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Weapon --args '["Assets/Art/Arme/Sabie_Fier.png", "_teste/vale_lupta/Sabie_Fier.json", 175]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Weapon --args '["Assets/Art/Arme/Sabia_Tatalui.png", "_teste/vale_lupta/Sabia_Tatalui.json", 175]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Vale/vale_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Controller --args '["Assets/Art/Personaje/Vale/Vale_Lupta.controller", "Assets/Art/Personaje/Vale/Vale_Lupta_Stat.anim", "", ""]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args '["Assets/Art/Personaje/Vale/Vale_Lupta.psb", "Assets/Art/Personaje/Vale/Vale_Lupta.prefab", "Assets/Art/Personaje/Vale/Vale_Lupta.controller"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.WeaponSlot --args '["Assets/Art/Personaje/Vale/Vale_Lupta.prefab", "_teste/vale_lupta/vale_lupta.rig.txt", "mana", "sabie", 247.71, 635.46, 24.64, 327.7, ["Sabia de fier|Assets/Art/Arme/Sabie_Fier.png", "Sabia tatălui|Assets/Art/Arme/Sabia_Tatalui.png"], "ArmaInMana"]'
```

**Mâna care ține sabia:**
- prinderea e la (247.71, 635.46) pe desenul mare (pe cel vechi: 131.58, 340.76), la 60% din mâner, de la măciulie spre gardă;
- unghiul e 24.64°;
- mânerul (de la măciulie la gardă) are 96.96 px pe desenul vechi (181.6 pe cel mare); armele au PPU 175, deci orice sabie nouă se pregătește tot cu `--hilt-px 96.96`, ca să fie cât mâna.

**Piciorul din spate** e aproape întins, așa că atunci când corpul coboară se duce și în față (`sway` în `vale_lupta_idle.txt`), ca genunchiul să nu se îndoaie mult. Pulpana din stânga stă pe coapsa din spate și se mișcă odată cu ea (bucată moale pe `bazin` și `coapsa_inapoi`).

**Mărimea:** PPU 327,7 (175 pe desenul vechi), adică ~4.9 unități, cam 40% din înălțimea ecranului cu camera la `orthographicSize` 6. În `Vale.prefab`, desenul e mărit de 1,36 ori (al cincilea câmp din `Combined`), ca fața, de la ochi la bărbie, să fie cât în mers: acolo are ~6.6 unități. `Vale_Lupta.prefab` și scena lui rămân la mărimea de aici.

## Mersul, fără arme

**Sursa:** `vale_mers.png` (1024×1536, făcut în ChatGPT). Desenul e poza de contact: piciorul din față pune călcâiul, cel din spate împinge.

**Specificațiile:**
- `vale_mers.rig.json`: oasele, bucățile, coapsa din spate completată cu pânza coapsei din față (cu forma ei întreagă), mânecile tăiate pe marginea vestei, și cele trei pulpane ale hainei, fiecare pe osul ei, atârnate de centură;
- `vale_mers_walk.txt`: mersul. Pulpanele se leagănă cu coapsele (`follow`), cu un sfert până la o treime din mișcarea lor și cu o mică întârziere.

**Mărimea:** PPU 230, ca să aibă capul cât Vale din luptă. În picioare iese ~6.5 unități.

**Ce iese în Unity:**
- `Assets/Art/Personaje/Vale/Vale_Mers.psb` și `Vale_Mers.anim`;
- `Vale.prefab`, Vale cu cele două desene: copilul `Lupta` (statul în luptă, cu armele) și copilul `Mers`;
- `Vale.controller`, cu „Stat” și „Mers” pe parametrul `Viteza`, plus clipurile `Vale_Stat.anim` și `Vale_Merge.anim`;
- scena `Assets/Scenes/Test_ValeMers.unity`.

**Refacerea** (după statul în luptă, de mai sus):

```bash
python Tools/rig/rig_cut.py Surse/Vale/vale_mers.rig.json _teste/vale_mers/bucati
python Tools/rig/rig_mesh.py _teste/vale_mers/bucati _teste/vale_mers/vale_mers.rig.txt
python Tools/rig/rig_psb.py _teste/vale_mers/bucati Assets/Art/Personaje/Vale/Vale_Mers.psb
U="unity command script run --project-path ."
V=Assets/Art/Personaje/Vale
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$V/Vale_Mers.psb\", 230]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$V/Vale_Mers.psb\", \"_teste/vale_mers/vale_mers.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.WalkContact --args '["Surse/Vale/vale_mers_walk.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Combined --args "[\"$V/Vale.prefab\", \"$V/Vale.controller\", [\"Lupta|$V/Vale_Lupta.prefab|bazin\", \"Mers|$V/Vale_Mers.psb|bazin\"]]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$V/Vale_Lupta_Stat.anim\", \"$V/Vale_Stat.anim\", \"Lupta\", [\"Lupta\", \"Mers\"]]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$V/Vale_Mers.anim\", \"$V/Vale_Merge.anim\", \"Mers\", [\"Lupta\", \"Mers\"]]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Controller --args "[\"$V/Vale.controller\", \"$V/Vale_Stat.anim\", \"$V/Vale_Merge.anim\", \"Viteza\"]"
```

**Contururile și oasele** le-a trasat autorul în editor.
- Pagina se face cu `python Tools/rig/rig_editor.py Surse/Vale/vale_mers.rig.json _teste/vale_mers/editor_contururi.html` și se deschide cu dublu-clic.
- După „Salvează”, fișierul din Descărcări se pune peste `Surse/Vale/vale_mers.rig.json` și se reface tot, de la `rig_cut` în jos, plus `RigBuilder.Combined` (repune desenele în `Vale.prefab`).
- Dacă se schimbă viteza din `_teste/vale_mers/viteza.txt`, se pune aceeași valoare în `TestMers` din scenă.

**Viteza de mers:** 2.254 unități/s, 1,2 pași pe secundă (`seconds=1.6667`), cu 20% mai repede decât la început, cerut de autor. E viteza la care talpa de pe sol nu alunecă, și tot ea e în `TestMers` din scene.

## Statul pe loc, fără luptă (Odihna)

**Sursa:** `vale_odihna.png` (1664×2496, Seedream 5.5, din primul test: `_teste/vale_idle/seedream-5-5_trei-sferturi.png`) și varianta lui fără pulpane și fără pungă, `vale_odihna_fara_pulpane.png`, din care se iau coapsele ascunse.

**Specificațiile:**
- `vale_odihna.rig.json`: cele 19 oase și contururile din primul test (`_teste/rig/scripturi_vechi/rig_data.py`). Brațele și picioarele sunt bucăți moi, pe lanțul lor de oase; pulpanele sunt pixelii care diferă de varianta fără pulpane, sub centură; coapsele de sub pulpane vin din varianta fără pulpane;
- `vale_odihna_idle.txt`: animația din primul test (2,4 s): pieptul respiră, iar trunchiul, capul, brațele și pulpanele se leagănă, fiecare cu mică întârziere;
- `vale_stari.txt`: stările lui Vale. Când se oprește din mers, trece în Odihna, sau în statul în luptă dacă e în luptă. Din Odihna trece în luptă doar când începe o luptă, iar când lupta se termină, înapoi în Odihna. Toate trecerile țin 0,15 s. Parametrul `Faza` (0..1) spune de unde pornesc buclele, ca într-un grup fiecare Vale să pășească și să respire altfel.

**Mărimea:** PPU 380, ca fața (de la ochi la bărbie) să fie cât în mers. În picioare iese ~6.3 unități.

**Ce iese în Unity:**
- `Assets/Art/Personaje/Vale/Vale_Odihna.psb` și `Vale_Odihna.anim`;
- în `Vale.prefab`, al treilea copil, `Odihna`, plus componenta `Desene`, care arată desenul stării și face trecerea dintre desene;
- `Vale.controller` cu „Odihna” (prima), „Mers” și „Stat”, pe parametrii `Viteza` și `Lupta`, plus clipul `Vale_Odihneste.anim`;
- în scena `Test_ValeMers`, cu panoul F2 deschis: Space = pornește sau se oprește; L = începe lupta (încă o dată: o termină).

**Refacerea** (după celelalte două):

```bash
python Tools/rig/rig_cut.py Surse/Vale/vale_odihna.rig.json _teste/vale_odihna/bucati
python Tools/rig/rig_mesh.py _teste/vale_odihna/bucati _teste/vale_odihna/vale_odihna.rig.txt
python Tools/rig/rig_psb.py _teste/vale_odihna/bucati Assets/Art/Personaje/Vale/Vale_Odihna.psb
U="unity command script run --project-path ."
V=Assets/Art/Personaje/Vale
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args "[\"$V/Vale_Odihna.psb\", 380]"
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args "[\"$V/Vale_Odihna.psb\", \"_teste/vale_odihna/vale_odihna.rig.txt\"]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Vale/vale_odihna_idle.txt"]'
# Vale cu cele trei desene, fiecare cu starea lui; clipurile doar mișcă oasele, desenele le arată Desene
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Combined --args "[\"$V/Vale.prefab\", \"$V/Vale.controller\", [\"Odihna|$V/Vale_Odihna.psb|bazin|Odihna\", \"Mers|$V/Vale_Mers.psb|bazin|Mers\", \"Lupta|$V/Vale_Lupta.prefab|bazin|Stat|1.36\"]]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$V/Vale_Odihna.anim\", \"$V/Vale_Odihneste.anim\", \"Odihna\", []]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$V/Vale_Mers.anim\", \"$V/Vale_Merge.anim\", \"Mers\", []]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.ForChild --args "[\"$V/Vale_Lupta_Stat.anim\", \"$V/Vale_Stat.anim\", \"Lupta\", []]"
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.States --args '["Surse/Vale/vale_stari.txt"]'
```

Cu cele trei desene, ultimele șase comenzi țin locul lui `Combined`, `ForChild` și `Controller` de la mers. `|1.36` după desenul de luptă îl mărește ca fața să fie cât în mers.

**Contururile și oasele** se pot muta în editor: `python Tools/rig/rig_editor.py Surse/Vale/vale_odihna.rig.json _teste/vale_odihna/editor_contururi.html`.

## Loviturile (imagini mari, ca în DD)

Când Vale lovește sau e lovit, pe ecran apare mare o imagine cu el (decis de autor: imaginile loviturilor se generează din nou, la rezoluție mare, tăiate). Generate cu Seedream 5.5 (2K, fundal transparent, 2:3, 1,5 credite fiecare), la cererea autorului (12 decembrie 2026):

- `vale_lovitura_sabie_mare.png` (1664×2496): tăietura cu sabia în diagonală spre dreapta, aplecat în lovitură, cu scutul pe celălalt braț; de la cap până la genunchi. Prima încercare a eșuat la Higgsfield (fără cost), a doua a mers.
- `vale_lovit_mare.png` (1664×2496): se trage înapoi, cu scutul ridicat prea târziu și fața îndurerată.
- `vale_impunsatura_sabie_mare.png` (1664×2496): împunge cu sabia drept înainte, spre dreapta, cu brațul întins și lama orizontală. Autorul a vrut-o în locul tăieturii, unde sabia era îndreptată în sus și înapoi, peste umăr. Generată din tăietură (imaginea 1, ca să rămână fața, hainele și încadrarea), cu poza de atac din Actul 1 (care e tot o împunsătură), sabia și scutul (imaginile 2–4); 1,5 credite.

Referințele, din Actul 1 („Fangs&Honor Visual Novel/Actul 1/”): `Personaje/Vale Lightfinder/Sabie scut/vale_sabie_scut_idle.png.png` (fața și hainele), `..._atac.png.png` la lovitură, `..._lovit.png.png` la lovit, plus `Interfata/iteme/sabie.png` și `scut_lemn.png`, în ordinea asta (imaginile 1–4 din prompt).

Promptul la lovitură (la lovit diferă doar acțiunea):

> The same young man as in image 1 and image 2: same face, messy brown hair, cream linen shirt with rolled-up sleeves, dark brown leather vest with laces, leather belt with a pouch, layered brown tunic skirt, brown trousers, exactly the same clothes. In his right hand he holds exactly the sword from image 3; on his left arm exactly the round wooden shield with iron rim, rivets and iron boss from image 4. Action: a powerful diagonal sword swing toward the right, the blade sweeping down from high left to low right, his whole body leaning into the swing, weight on the front leg, the shield held on the other arm close to his chest, face fierce and focused. Three-quarter view, facing right. Framing: from the top of his head down to his knees, cropped at the knees, he fills the frame. Painterly semi-realistic illustration in exactly the style of the references, warm dramatic lighting with deep shadows, rich browns. Transparent background, nothing else in the image: no ground, no effects, no text.

Acțiunea la împunsătură, cu tăietura ca imagine 1: *Change only his action: he thrusts the sword straight forward to the right, a powerful stab toward an enemy on the right, his sword arm fully extended forward, the blade held level and pointing to the right with the tip toward the right edge of the frame, his body lunging forward into the thrust like in image 2, weight on the front leg, face fierce and focused.*

Loviturile abilităților provizorii (12 decembrie 2026, pentru interfața de luptă; sunt și ilustrațiile din panoul grupului): aceleași referințe, dar cu împunsătura ca imagine 1 (`vale_impunsatura_sabie_mare.png`, ca să rămână fața, hainele și încadrarea), apoi poza de atac din Actul 1, sabia și scutul; promptul începe cu *The same young man as in image 1: …* și continuă cu *Change only his action:*

- `vale_lovitura_scut_mare.png`: *he slams his round wooden shield forward to the right into an enemy, the shield driven forward at shoulder height with his shoulder behind it, his body lunging forward, weight on the front leg, the sword held low and back in his right hand pointing down, face fierce, teeth clenched.*
- `vale_strigat_mare.png`: *he raises his sword high above his head, the blade pointing straight up to the sky, and shouts a battle cry with his mouth wide open to rally his companions, chest out, the shield held at his side, eyes blazing* (încadrat de la vârful sabiei ridicate).
- `vale_taietura_larga_mare.png`: *he finishes a wide horizontal sweeping slash toward the right at waist height, his sword arm extended out in front of him to the right, the blade level and pointing forward to the right, in front of his body (never behind him, never over his shoulder), his body twisting into the swing, the shield pulled in close to his chest.*
- `vale_garda_mare.png`: *he steps forward and raises his round wooden shield high in front of him toward the right, crouching a little behind it to protect a companion behind him, braced for a blow, the sword held ready low at his side, determined face looking over the shield's rim.*

Acțiunea la lovit: *he has just been struck and recoils backward, staggering back to the left, upper body thrown back, the shield raised too late, the sword arm flung down and out, his face twisted in pain, eyes squeezed, mouth open.*

**În joc:** tăiate la alfa, fără margine (ca tăietura să rămână pe chenar), în `Assets/Art/Lovituri/`, apoi fișa `Vale.asset` (`Surse/lovituri.txt`, `Tools/unity/LovituraBuilder.cs`):

```bash
python Tools/img/crop_alpha.py Surse/Vale/vale_impunsatura_sabie_mare.png Assets/Art/Lovituri/Vale_Impunsatura.png --height 2048 --margin 0 --threshold 30
python Tools/img/crop_alpha.py Surse/Vale/vale_lovit_mare.png Assets/Art/Lovituri/Vale_Lovit.png --height 2048 --margin 0 --threshold 30
python Tools/img/crop_alpha.py Surse/Vale/vale_lovitura_scut_mare.png Assets/Art/Lovituri/Vale_LovituraScut.png --height 2048 --margin 0 --threshold 30
python Tools/img/crop_alpha.py Surse/Vale/vale_strigat_mare.png Assets/Art/Lovituri/Vale_Strigat.png --height 2048 --margin 0 --threshold 30
python Tools/img/crop_alpha.py Surse/Vale/vale_taietura_larga_mare.png Assets/Art/Lovituri/Vale_TaieturaLarga.png --height 2048 --margin 0 --threshold 30
python Tools/img/crop_alpha.py Surse/Vale/vale_garda_mare.png Assets/Art/Lovituri/Vale_Garda.png --height 2048 --margin 0 --threshold 30
```

**Întregi** (cerut de autor, 13 decembrie 2026: imaginile din lovitură nu se mai taie, ca personajele să poată veni din locurile lor în mijloc, ca în DD). Întâi doar Vale împungând și Vale lovit; restul (cu scutul, strigătul, tăietura largă, garda, plus o eschivă și „întărit”, pentru cel ajutat) după ce autorul le aprobă pe astea. Seedream 5.5, 2K, fundal transparent, 1,5 credite fiecare, la proporția în care încape tot (autorul: nu neapărat portret, ca să nu iasă sabia mică): împunsătura 1:1, lovit 2:3. Referințele: imaginea tăiată de până acum (fața, hainele), poza întreagă din Actul 1 (`vale_sabie_scut_atac.png.png`, `vale_sabie_scut_lovit.png.png`), sabia și scutul.

- `vale_impunsatura_intreg.png` (2048×2048): *The same young man as in image 1 and image 2: same face, messy brown hair, cream linen shirt with rolled-up sleeves, dark brown leather vest with laces, leather belt with a pouch, layered brown tunic skirt, brown trousers, tall brown leather boots, exactly the same clothes. In his right hand he holds exactly the sword from image 3; on his left arm exactly the round wooden shield with iron rim, rivets and iron boss from image 4. Action: he thrusts the sword straight forward to the right, a powerful stab toward an enemy on the right, his sword arm fully extended forward, the blade held level and pointing to the right, his whole body lunging forward into the thrust exactly like the pose in image 2, front leg bent forward, back leg stretched behind, weight on the front leg, the shield held on his left arm in front of his chest, face fierce and focused. Three-quarter view, facing right. Framing: his whole body from the top of his head down to his boots, nothing cut off: the whole sword with its tip, both feet and the whole shield are inside the frame, with a little empty space around him. Painterly semi-realistic illustration in exactly the style of image 1, warm dramatic lighting with deep shadows, rich browns. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.*
- `vale_lovit_intreg.png` (1664×2496): *The same young man as in image 1 and image 2: same face, messy brown hair, cream linen shirt with rolled-up sleeves, dark brown leather vest with laces, leather belt with a pouch, layered brown tunic skirt, brown trousers, tall brown leather boots, exactly the same clothes. In his right hand he holds exactly the sword from image 3; on his left arm exactly the round wooden shield with iron rim, rivets and iron boss from image 4. Action: he has just been struck and recoils backward, staggering back to the left exactly like the pose in image 2, upper body thrown back, the shield raised too late, the sword arm flung down and out, his face twisted in pain, eyes squeezed, mouth open, his feet stumbling. Three-quarter view, his body turned toward the right where the blow came from. Framing: his whole body from the top of his head down to his boots, nothing cut off: the whole sword, both feet and the whole shield are inside the frame, with a little empty space around him. Painterly semi-realistic illustration in exactly the style of image 1, warm dramatic lighting with deep shadows, rich browns. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no blood, no text.*

```
python Tools/img/crop_alpha.py Surse/Vale/vale_impunsatura_intreg.png Assets/Art/Lovituri/Vale_Impunsatura.png --height 2048 --margin 0 --threshold 30
python Tools/img/crop_alpha.py Surse/Vale/vale_lovit_intreg.png Assets/Art/Lovituri/Vale_Lovit.png --height 2048 --margin 0 --threshold 30
```

Vârful sabiei în împunsătura întreagă: 0,99 / 0,234, garda la 0,65 din lățime (`Surse/luptatori.txt`, la Lovitura, Împunsătura și Contraatacul).

## Loviturile abilităților, făcute de autor (13 decembrie 2026)

Autorul a făcut în ChatGPT imaginile din lovitură pentru cele 4 abilități alese de el, plus „Ferit”: personajul întreg, de la cap la picioare, nu tăiat. Originalele stau în folderul lui (`Fangs&Honor Visual Novel/Actul 2`); aici sunt copiate cu nume după regulă, iar originalele n-au fost atinse:

| Aici | Originalul |
|---|---|
| `vale_impunsatura.png` | `Împunsătura.png` |
| `vale_lovitura_scut.png` | `Lovitura cu scutul.png` |
| `vale_garda.png` | `Garda.png` |
| `vale_taietura_larga.png` | `Tăietura largă.png` |
| `vale_ferit.png` | `Ferit.png` |

Fundalul e transparent cu adevărat. Fișierele sunt însă salvate cu paletă, cu doar ~220 de culori, iar la mărime mare se vede o granulație fină: punctele paletei. În joc ajung prin `Tools/img/curata_desen.py`, care:
- scoate pixelii aproape invizibili de pe margine (opacitate 1) și firimiturile;
- face opac trupul, salvat la 252–253;
- netezește blând granulația (`--denoise 5`);
- le decupează cu 4 px de margine, ca tălpile să nu atingă marginea și lovitura să nu le ia drept tăiate.

```bash
python Tools/img/curata_desen.py Surse/Vale/vale_impunsatura.png Assets/Art/Lovituri/Vale_Impunsatura.png --margin 4 --denoise 5
python Tools/img/curata_desen.py Surse/Vale/vale_lovitura_scut.png Assets/Art/Lovituri/Vale_LovituraScut.png --margin 4 --denoise 5
python Tools/img/curata_desen.py Surse/Vale/vale_garda.png Assets/Art/Lovituri/Vale_Garda.png --margin 4 --denoise 5
python Tools/img/curata_desen.py Surse/Vale/vale_taietura_larga.png Assets/Art/Lovituri/Vale_TaieturaLarga.png --margin 4 --denoise 5
python Tools/img/curata_desen.py Surse/Vale/vale_ferit.png Assets/Art/Lovituri/Vale_Ferit.png --margin 4 --denoise 5
python Tools/img/curata_desen.py Surse/Vale/vale_sabie_scut_idle_mare.png Assets/Art/Lovituri/Vale_Stat.png --margin 4
```

**Mărimea în lovitură:** fiecare imagine are mărimea ei față de Vale pe câmp, ultimul câmp din `Surse/luptatori.txt`; pentru „Ferit”, cel din `Surse/lovituri.txt`.
- Potrivirea s-a făcut după cap. În toate cele cinci, capul are ~200 px lățime, iar în imaginea veche a împunsăturii, deja potrivită (2048 px, factor 0,95), ~350 px.
- Așa ies: Împunsătura 0,82 (fandare joasă), Lovitura cu scutul 1,06, Garda 1,06, Tăietura largă 1,11, Ferit 1,09.

**Urmele:**
- Împunsătura: dâra dreaptă pe lamă (vârful la 0,996/0,166, garda la x 0,650).
- Tăietura largă: un arc care pornește de deasupra gărzii și coboară în față, la vârf (vârful la 0,992/0,608, garda la 0,541/0,439).
- Scutul și Garda: niciuna.

**Celelalte:** `Vale_Stat.png` e desenul lui de pe câmp, pentru când e apărat el. Imaginile vechi (`*_mare.png`, `*_intreg.png`) au rămas aici; în joc, doar `Vale_Lovit.png` mai e folosită.

## Căzut, făcut de autor (14 decembrie 2026)

Imaginea autorului (ChatGPT; originalul `Actul 2/Personaje/Vale/Sabie fier si scut lemn/Cazut.png`, aici `vale_cazut.png`): Vale culcat, cu scutul și sabia lângă el. În joc: `python Tools/img/curata_desen.py Surse/Vale/vale_cazut.png Assets/Art/Lovituri/Vale_Cazut.png --margin 4 --denoise 5`. Mărimea, ca la Elian: lungimea imaginii cam cât el în picioare, deci 0,36 (`Surse/lovituri.txt`). În locul celei provizorii (desenul de pe câmp, culcat pe spate). Pe câmp respiră ușor din cod (`SemnePeCamp`).

## Torța în pumn, pe drum, noaptea

Cerut de autor (17 decembrie 2026): torța părea că plutește lângă palma deschisă. Acum Vale o ține în pumn, în ambele desene de drum: mersul (`vale_mers_pumn_gri.png`, varianta 1) și statul pe loc (`vale_odihna_pumn_gri.png`, varianta 1).

- Pumnii sunt făcuți cu Nano Banana 3 (2K, cu mască doar pe mână; câte 2 variante, 0,75 credite imaginea), din brațul din desen (bucata din `rig_cut`, pe gri), cu mânerul torței pus prin mână cum îl pune jocul: la 55% din osul mâinii, aplecat 40° în față (la 18°, cât era, mânerul trecea peste antebraț). Răspunsurile, pe gri, sunt `vale_*_pumn_gri.png`; pumnii tăiați stau în `Assets/Art/Personaje/Vale/Vale_*_Pumn.png`, cu locul lor în `vale_*_pumn.json`.
- `vale_torta.txt` pune pe prefab mâna și pumnul fiecărui desen (`TortaInMana`). Cât arde torța, mâna deschisă se ascunde, pumnul se desenează peste băț, iar torța se întoarce cu mâna; ziua, mâna rămâne deschisă.

```bash
python Tools/img/pumn_torta.py pregateste Surse/Vale/vale_mers.rig.json _teste/vale_mers/bucati <osul mâinii> _teste/pumn/vale_mers --grip 0.55 --angle -40 --length <2,4 unități în px>
python Tools/img/pumn_torta.py extrage _teste/pumn/vale_mers Surse/Vale/vale_mers_pumn_gri.png _teste/pumn/vale_mers_pumn.png --wrist <raza încheieturii>
unity command script run --project-path . --file Tools/unity/PumnBuilder.cs --entry PumnBuilder.Build --args '["Surse/Vale/vale_torta.txt"]'
```

(la fel pentru `odihna`; osul, lungimea și raza sunt în `vale_torta.txt` și în `Tools/README.md`). După `RigBuilder.Combined` pe prefab, se rulează din nou `PumnBuilder`.
