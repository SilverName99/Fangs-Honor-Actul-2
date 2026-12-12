# Interfața de luptă: referințele și imaginile

Pasul 1 din interfața de luptă (12 decembrie 2026). Imaginile stau doar pe PC (`.gitignore`); în git intră `.meta`-urile, tema (`Assets/Art/Interfata/Tema.asset`) și rețetele de aici.

## Ce am luat din Actul 1 și de ce

Din `Fangs&Honor Visual Novel/Actul 1/Interfata` (autorul a dat voie să le folosim direct), copiate ca atare în `Assets/Art/Interfata` de `Tools/img/pregateste_interfata.py`:

- **Panoul de jos**: `Lupta/ui_lupta_actiuni.png`. E chiar bara de acțiuni a luptei din Actul 1 (albastru-închis în ramă de lemn) și are aproape proporția panoului ales (1440×280).
- **Ramele și butoanele**: `ui_lupta_rama` (fața celui la rând), `ui_lupta_rama_inamic` (roșie, pentru inamici), `ui_lupta_buton` și `_hover` (butoanele abilităților), `ui_lupta_eticheta`.
- **Inelele de pe pământ**: `ui_lupta_inel` (auriu, cel la rând) și `ui_lupta_inel_tinta` (roșu, ținta).
- **Explicația abilității**: `pe harta/ui_hud_panou` (pergament în ramă), cu text închis la culoare.
- **Viața în panou**: `pe harta/ui_bara_viata` în `ui_bara_rama`.
- **Plăcuțe**: `pe harta/ui_hud_placuta` (runda), `Dialog/ui_nume` (numele), `Dialog/ui_dialog_ornament`.
- **Obiectele grupului**: `Inventar/ui_slot` și `_hover`, cu obiectele din `iteme/` (poțiunea de viață, pansamentul, poțiunea de vigoare, leacul de otravă, pâinea); arma, `iteme/sabie.png`; setul, silueta `Inventar/ui_slot_haina` (Vale n-are încă un set).
- **Iconițele de acțiune**: `Lupta/ui_icon_atac` (Lovitura), `ui_icon_strapungere` (Împunsătura), `aparare`, `schimba`, `fugi`, `obiect`.
- **Panoul grupului**: cartea deschisă, `Cartea/Cartea.png`, cu săgețile `stanga.png` și `Dreapta.png`.
- **Fețele**: tăiate din `Personaje/Vale Lightfinder/Vale Lightfinder normal.png` (portretul lui) și `Personaje/Lup/Lup idle.png`.

N-am luat: meniul principal, harta, dialogul (în afară de plăcuța de nume) și portretele în creion din `Cartea` (sunt pentru Codex, nu pentru luptă).

## Ce am generat și de ce

Tot ce lipsea, în stilul pieselor de mai sus: **GPT Image 2.6** (high, fundal transparent), pentru că interfața Actului 1 e făcută în ChatGPT și iese la fel; iconițele, cu `ui_icon_atac`, `ui_icon_strapungere`, `aparare` și `ui_icon_vindecare` ca referințe. Loviturile noi ale lui Vale, cu **Seedream 5.5**, ca primele (rețeta în `Surse/Vale/README.md`). Fișierele generate stau în `Surse/Interfata/generate/`.

- **Abilitățile provizorii ale lui Vale** (1,25 credite fiecare): lovitura cu scutul, tăietura largă, garda, strigătul de luptă, contraatacul, ochiul dragonului. Lovitura și împunsătura folosesc iconițele din Actul 1.
- **Vremea**: senin, ceață, ploaie, torențială.
- **Stările**: sângerarea (picătura roșie) și amețeala (stelele). Garda, semnul și încurajarea refolosesc iconițele abilităților.
- **Cristalul**: diamantul gol, auriu, de pe steagul lui Roderick (`soldat_steag_idle`, `Steagul satului pe bat`), făcut bijuterie, cu un cristal de lumină înăuntru (referințe: steagul și `ui_icon_incredere`). Am ales varianta simplă (`cristal_a`), nu cea pe scut albastru (`cristal_b`), ca să nu încarce.
- **Ceasul**: discul zi/noapte (`disc_b`: ziua sus, cu soarele; noaptea jos, cu luna și stele; zorii și amurgul între ele; referință: `Meniu/ui_icon_joc_nou`) și rama în semicerc (`rama_ceas_a`: lemn și bronz, cu nituri, ca `ui_lupta_rama`; referințe: rama, panoul de luptă, `ui_hud_buton`). Golul ramei se taie automat într-o mască (`Ceas/Fereastra.png`).
- **Rama rotundă a fețelor** (`medalion`), **lacătul** (abilitățile neînvățate).
- **Lovitura**: sângele, urma sabiei (arcul de lumină) și „Crit!” (2 credite la 2K, 1,25 „Crit!”).
- **Loviturile noi ale lui Vale** (Seedream, 1,5 credite fiecare, din împunsătură ca imagine 1, poza de atac din Actul 1, sabia și scutul): lovitura cu scutul, strigătul de luptă, tăietura largă, garda. Sunt și ilustrațiile abilităților din panoul grupului.

**Credite**: 36,25 (237,5 → 201,25): 20 de imagini GPT la 1,25, 2 la 2K (sângele, urma) la 2, plus 4 lovituri Seedream la 1,5.

### Prompturile

Iconițele (abilități, vreme, lacăt), cu subiectul schimbat:

> Game UI icon in exactly the same style as the reference icons: hand-painted carved bronze and copper relief, warm golden-orange highlights, dark brown outline, worn metal texture, soft painterly shading, a single centered object, no text, no frame, no background, isolated on a transparent background. Subject: …

Subiectele: *a round wooden shield with an iron boss thrusting forward to the right, short motion lines behind it and a small impact burst* · *a sword swinging in a wide horizontal arc, a broad crescent-shaped motion trail sweeping across two small impact sparks* · *a large kite shield standing in front of a small kneeling human silhouette, protecting it* · *a curved war horn with three curved sound waves* · *a sword parrying a blow, with a curved arrow bending back toward the attacker* · *the eye of an ancient dragon of death, a slit reptilian pupil inside a bony ridged eyelid, faint pale glow* · *a radiant sun with alternating straight and wavy rays* · *a pale sun half hidden behind three horizontal wavy bands of fog* · *a soft rain cloud with a few slanted raindrops* · *a heavy dark storm cloud with dense slanted streaks of pouring rain* · *a closed old padlock with a keyhole*. Sângerarea: aceleași cuvinte, dar *in deep blood-red enamel with bronze edges*, cu *a single falling blood drop with two tiny droplets*; amețeala: *three small stars circling on a tilted orbit ring*.

Cristalul (referințe: steagul, `ui_icon_incredere`):

> Game UI emblem in the same hand-painted style as the references: the hollow golden diamond (rhombus) from the navy blue village banner in image 1, made into a jewel: a polished gold rhombus frame with a thin dark outline, and inside it a softly glowing light crystal of pale warm gold, faceted, shining from within with a gentle glow and a few faint rays, a little navy blue enamel visible between the crystal and the frame. Front view, centered, no text, no banner, no pole, isolated on a transparent background.

Discul ceasului (referință: `ui_icon_joc_nou`):

> A perfectly circular hand-painted disc like the rotating moon-phase dial of an old wall clock, front view, filling the frame, warm painterly style like the reference. Top half: a sunny blue daytime sky with a few fluffy clouds and a realistic golden sun at the top centre. Bottom half: a dark midnight-blue night sky full of tiny stars with a silver crescent moon at the bottom centre. Left and right sides: soft gradients of sunrise and sunset, orange and pink fading into the blues. Only the disc, no frame, no numbers, no hands, no text, isolated on a transparent background.

Rama ceasului (16:9; referințe: `ui_lupta_rama`, `ui_lupta_actiuni`, `ui_hud_buton`):

> Game UI element in exactly the same hand-painted style as the reference UI frames: an ornate semicircular window frame, an arch shaped like the top half of a circle with a straight bottom edge, made of carved dark wood with a polished bronze inner rim, small rivets and a little gold filigree at the top; the inside of the arch is completely empty (transparent), as is everything outside the frame. Front view, symmetrical, centered, no text, no numbers, isolated on a transparent background.

Rama fețelor (referințe: `ui_lupta_rama`, `ui_slot`): *a round medallion frame, a thick circular ring of polished bronze with a fine engraved inner edge and four small rivets…; the whole inside of the ring is completely empty and transparent.*

Efectele (fără referințe): *a burst of blood splatter for a painted dark-fantasy game hit effect: a dense splash of deep crimson in the middle with thick droplets and streaks flying outward…* · *a luminous sword slash trail…: one long curved crescent stroke of pale blue-white light…, thick and bright in the middle and thinning to sharp points at both ends…* · *the word "Crit!" in bold hand-painted fantasy lettering…: thick slightly jagged letters, fiery orange to gold gradient fill, a dark brown outline…*

## În joc

```
python Tools/img/pregateste_interfata.py "<folderul Fangs&Honor Visual Novel>"
unity command script run --file Tools/unity/InterfataBuilder.cs --entry InterfataBuilder.Build --args '["Surse/interfata.txt"]' --project-path .
```

Scriptul curăță aburul alb pe care GPT Image îl lasă uneori pe fundalul „transparent” (`Tools/img/clean_haze.py` face același lucru pe o singură imagine), taie fiecare imagine la partea ei vizibilă și scrie unde cade golul ramei ceasului (orizontul și raza discului, puse în `Surse/interfata.txt`).

**Textul** (12 decembrie 2026, descărcate cu acordul autorului din Google Fonts, licență liberă SIL OFL, cu `OFL.txt` lângă fiecare): **Alegreya** pentru text și **Cinzel** pentru titluri, nume, butoane, rundă și cifrele din lovitură (`Assets/Fonts/`). Fonturile TextMeshPro sunt statice, cu diacriticele românești:

```
unity command script run --file Tools/unity/FontBuilder.cs --entry FontBuilder.Create --args '["Assets/Fonts/Cinzel/Cinzel.ttf", "Assets/Fonts/Cinzel/Cinzel SDF.asset", 72, ""]' --project-path .
unity command script run --file Tools/unity/FontBuilder.cs --entry FontBuilder.Create --args '["Assets/Fonts/Alegreya/Alegreya.ttf", "Assets/Fonts/Alegreya/Alegreya SDF.asset", 72, ""]' --project-path .
```

Tema le ia din `font=` și `fontTitlu=` (`Surse/interfata.txt`).
