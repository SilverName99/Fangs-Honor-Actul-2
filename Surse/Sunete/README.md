# Sunetele

Cerut de autor (14 decembrie 2026): sunete pentru efecte, cu un panou în joc (F3) în care le ascultă pe toate, spune ce îi place și ce nu și alege câte una pentru fiecare fel. Alegerile se scriu în `alegeri.txt`, de unde Claude le pune în joc.

## Licența

Sunetele din Higgsfield vin din catalogul Epidemic Sound, iar licența lor e pentru videoclipuri („o descărcare acoperă o piesă într-un video”), nu pentru un joc. Așa că sunetele de aici sunt din pachete **CC0** (domeniu public): se pot folosi și vinde în joc fără să fie trecuți autorii. Le trecem totuși mai jos, din politețe.

## Pachetele (toate de pe opengameart.org, CC0)

| Fișierul | Pachetul | Autorul | Pagina |
|---|---|---|---|
| `RPGsounds_Kenney.zip` | 50 RPG sound effects | Kenney | https://opengameart.org/content/50-rpg-sound-effects |
| `rpg_sound_pack.zip` | RPG Sound Pack | artisticdude | https://opengameart.org/content/rpg-sound-pack |
| `sword_-_starninjas_1.zip`, `sword_clash_-_starninjas_0.zip` | 20 Sword Sound Effects (Attacks and Clashes) | StarNinjas | https://opengameart.org/node/122900 |
| `swishes.zip` | Swishes Sound Pack | artisticdude | https://opengameart.org/content/swishes-sound-pack |
| `magical_1.ogg` … `magical_7.ogg` | Magic Spell SFX | (vezi pagina) | https://opengameart.org/content/magic-spell-sfx |
| `100-CC0-wood-metal-SFX.zip` | 100 CC0 metal and wood SFX | rubberduck | https://opengameart.org/content/100-cc0-metal-and-wood-sfx |

Sunetele stau doar pe PC, ca imaginile (`.gitignore`): în git intră doar `.meta`-urile lor, catalogul (`Surse/sunete.txt`) și alegerile autorului.

## Ce a intrat (14 decembrie 2026)

Din cele șase pachete (347 de sunete), Claude a ales după nume câte 4–7 variante pentru fiecare din cele 15 feluri de sunet: 81 de variante, 72 de fișiere. Unele vrăji apar la mai multe feluri. Fișierele stau în `Assets/Audio/Efecte/<pachet>/` (Kenney, ArtisticDude, StarNinjas, Rubberduck, MagicSpell), cu numele lor din pachet. Catalogul e în `Surse/sunete.txt`.

Felurile: lovitură de sabie, lovitură de topor, ratare (vâjâit), lovitură cu scutul, mușcătură, lovitură critică, scutul de lumină (apare), scutul de lumină (se sparge), Razele arzătoare, Vindecarea, Lumina orbitoare, Mâna de fierar (ciocanul), cade un luptător, pași, clic în interfață.

Nu s-a găsit un sunet CC0 de lumină „sfântă”: pachetele de acest fel sunt plătite. Pentru raze, scut, vindecare și orbire sunt vrăjile din *Magic Spell SFX* și *RPG Sound Pack*.

`Tools/unity/SuneteBuilder.cs` face din catalog `Assets/Resources/Sunete.asset` (`BancaSunete`). Importă sunetele pentru efecte scurte: decomprimate la încărcare, Vorbis.

## Panoul F3

`Assets/Scripts/Sunete/PanouSunete.cs` e un panou peste joc, în toate scenele, cu toate felurile de sunet și variantele lor. Pentru fiecare variantă:
- ▶ o pornește, iar ■ o oprește;
- „Îmi place” și „Nu-mi place”;
- „Aleg” o face pe cea care intră în joc, una pe fiecare fel.

Pentru fiecare fel mai e o notă. Totul se scrie singur, la fiecare schimbare, în `Surse/Sunete/alegeri.txt`:
- `sunet|<fel>|<fișier>|ales place`;
- `nota|<fel>|<text>`.

Esc sau „Închide” îl închide. Scenele de luptă n-au încă un AudioListener, așa că panoul își pune unul, doar cât nu e altul în scenă.
