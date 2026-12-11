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
