# Vale: sursele

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar specificațiile, adică fișierele text de aici.

## Statul în luptă, cu sabie și scut

**Sursa:** `vale_sabie_scut_idle.png`, copiată din Actul 1 (`Actul 1/Personaje/Vale Lightfinder/Sabie scut/vale_sabie_scut_idle.png.png`), adusă la RGBA.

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
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Configure --args '["Assets/Art/Personaje/Vale/Vale_Lupta.psb", 175]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Rig --args '["Assets/Art/Personaje/Vale/Vale_Lupta.psb", "_teste/vale_lupta/vale_lupta.rig.txt"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Weapon --args '["Assets/Art/Arme/Sabie_Fier.png", "_teste/vale_lupta/Sabie_Fier.json", 175]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Weapon --args '["Assets/Art/Arme/Sabia_Tatalui.png", "_teste/vale_lupta/Sabia_Tatalui.json", 175]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Idle --args '["Surse/Vale/vale_lupta_idle.txt"]'
$U --file Tools/unity/AnimBuilder.cs --entry AnimBuilder.Controller --args '["Assets/Art/Personaje/Vale/Vale_Lupta.controller", "Assets/Art/Personaje/Vale/Vale_Lupta_Stat.anim", "", ""]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.Variant --args '["Assets/Art/Personaje/Vale/Vale_Lupta.psb", "Assets/Art/Personaje/Vale/Vale_Lupta.prefab", "Assets/Art/Personaje/Vale/Vale_Lupta.controller"]'
$U --file Tools/unity/RigBuilder.cs --entry RigBuilder.WeaponSlot --args '["Assets/Art/Personaje/Vale/Vale_Lupta.prefab", "_teste/vale_lupta/vale_lupta.rig.txt", "mana", "sabie", 131.58, 340.76, 24.64, 175, ["Sabia de fier|Assets/Art/Arme/Sabie_Fier.png", "Sabia tatălui|Assets/Art/Arme/Sabia_Tatalui.png"], "ArmaInMana"]'
```

**Mâna care ține sabia:**
- prinderea e la (131.58, 340.76) pe desen, la 60% din mâner, de la măciulie spre gardă;
- unghiul e 24.64°;
- mânerul (de la măciulie la gardă) are 96.96 px, măsurat pe sabia din desen; orice sabie nouă se pregătește cu `--hilt-px 96.96`.

**Piciorul din spate** e aproape întins, așa că atunci când corpul coboară se duce și în față (`sway` în `vale_lupta_idle.txt`), ca genunchiul să nu se îndoaie mult. Pulpana din stânga stă pe coapsa din spate și se mișcă odată cu ea (bucată moale pe `bazin` și `coapsa_inapoi`).

**Mărimea:** PPU 175, adică ~4.9 unități, cam 40% din înălțimea ecranului cu camera la `orthographicSize` 6.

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

**Viteza de mers:** 1.89 unități/s, un pas pe secundă. E viteza la care talpa de pe sol nu alunecă, și tot ea e în `TestMers` din scenă.
