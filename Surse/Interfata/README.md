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

## A doua tură (13 decembrie 2026, cerută de autor)

Generate tot cu GPT Image (1,25 credite fiecare, 5 în total): **panoul de jos** (`panou_a`, ales; `panou_b` nefolosit), **plăcuța** butoanelor, numelui și rundei (`buton`) și **țesătura albastră regală** din spatele fețelor (`tesatura`). Panoul și plăcuța se întind ca 9-slice (marginile în `Surse/interfata.txt`). Prompturile:

> Game UI panel in the same hand-painted style as the reference pieces (warm carved wood, polished bronze, navy blue): a clean rectangular panel frame for the bottom of a battle screen. A slim border of carved dark walnut wood with a thin polished bronze inner rim and small bronze corner caps, each with one rivet, exactly the same thickness on all four sides, perfectly straight edges so it can be stretched. The whole inner field is deep royal navy blue woven fabric with a subtle linen texture and a soft darker vignette near the border. Front view, flat, symmetrical, no text, no icons, no compartments, nothing hanging off it, transparent outside the frame.

> Game UI button in the same hand-painted style as the reference pieces: a slim rectangular button plaque with slightly rounded corners, a thin polished bronze rim with a tiny rivet at each corner, and a deep royal navy blue fabric center with a subtle weave, the same rim width on all sides, perfectly straight edges so it can be stretched. Front view, flat, symmetrical, no text, no icon, transparent outside.

> A seamless tileable texture of deep royal blue woven fabric, like fine velvet linen with a subtle weave and a soft sheen, evenly lit from the front, the same tone everywhere, no seams, no pattern, no folds, filling the whole square.

Referințele panoului și plăcuței: `ui_lupta_actiuni`, `ui_lupta_rama`, `ui_hud_buton`. Bara de acțiuni din Actul 1 (`Panou/Panou.png`) a rămas în proiect, dar panoul de jos folosește acum `Panou/PanouJos.png`.

## A treia tură: stilul machetei autorului (13 decembrie 2026)

Autorul a dat o machetă cu cum vrea să arate lupta (făcută în ChatGPT). Din ea am tăiat bucățile folosite ca referință (panoul, abilitățile, butoanele, explicația, rândul de sus, cartea lupului). Am generat 24 de imagini cu GPT Image 2.6, la 1k, high, câte 1,25 credite: 30 de credite (196,25 → 166,25), din cele 50 date de autor pentru tura asta. Abilitățile lui Vale sunt cele din `Abilitati/` (pictate); `Iconite/` cu cele vechi au rămas pentru alte personaje. Nu s-au schimbat: Vale, lupii, iconițele obiectelor, fonturile, ceasul (doar întors). Marginile de întindere (9-slice) sunt în `Surse/interfata.txt`.

Prompturile (referința din machetă în paranteză):

- **panoul (`m_panou` → `Panou/PanouLupta.png`, plus `Panou/Diamant.png` tăiat din el)** (panoul): *Game UI frame in exactly the style of the reference bottom panel: a wide rectangular frame of dark bevelled gunmetal and weathered stone-grey metal, with thin dark-gold edging, a small gold diamond stud at the middle of the top edge and of the bottom edge, and ornate gold-capped corners; exactly the same border thickness on all four sides, perfectly straight edges so it can be stretched. The inner field is a dark charcoal slate surface with a fine texture. Front view, flat, symmetrical, no text, no icons, no compartments, no banners, transparent outside the frame.*
- **secțiunea (`m_sectiune` → `Panou/Sectiune.png`)** (panoul): *Game UI inset section in exactly the style of the sections of the reference panel: a recessed dark charcoal field with a fine stone texture, framed by a thin bevelled dark-gold edge and a slim dark metal border, with tiny gold accents at the corners; the same border thickness on all four sides, perfectly straight edges so it can be stretched. Front view, flat, no text, no icons, transparent outside the frame.*
- **steagul (`m_steag` → `Panou/Steag.png`)** (panoul, steagul din Actul 1): *A hanging cloth banner for the end of a game UI panel, exactly like the navy banners at the two ends of the reference panel: deep navy blue fabric with an embroidered gold border, a gold diamond (rhombus) emblem in the middle like on the village banner in image 2, the top wrapped over a short dark iron rod, the bottom cut into a V-shaped point, hanging straight with soft folds, painted in the same style. Front view, only the banner, isolated on a transparent background.*
- **rama abilității (`m_rama_abilitate` → `Panou/RamaAbilitate.png`)** (abilitățile): *A square game UI frame for an ability icon, exactly like the frames around the ability icons in the reference: a thin bevelled polished gold frame with a darker inner gold line and small corner accents, slightly rounded corners; the whole inside is completely empty and transparent. Front view, flat, centered, no text, isolated on a transparent background.*
- **abilitatea Lovitura (`ab_*` → `Abilitati/`)** (abilitățile): *A square game ability icon painted in exactly the style of the reference ability icons: a dramatic painterly close-up on a dark warm background with fiery orange and golden light and glowing embers. Subject: a sword cutting through the air in a bright golden arc of light, a dark silhouette of a swordsman in a lunge behind it (a basic sword strike). Full-bleed square painting, strong contrast, no frame, no border, no text.*
- **abilitatea Împunsătura (`ab_*` → `Abilitati/`)** (abilitățile): *A square game ability icon painted in exactly the style of the reference ability icons: a dramatic painterly close-up on a dark warm background with fiery orange and golden light and glowing embers. Subject: a sword thrusting straight forward to the right, its point striking with a burst of light and red sparks, three blood-red streaks of motion along the blade (a deep piercing thrust that makes a wound bleed). Full-bleed square painting, strong contrast, no frame, no border, no text.*
- **abilitatea Lovitura cu scutul (`ab_*` → `Abilitati/`)** (abilitățile): *A square game ability icon painted in exactly the style of the reference ability icons: a dramatic painterly close-up on a dark warm background with fiery orange and golden light and glowing embers. Subject: a round wooden shield with an iron boss slamming forward into a dark foe, a shockwave and stars of impact bursting from it (a stunning shield bash). Full-bleed square painting, strong contrast, no frame, no border, no text.*
- **abilitatea Tăietura largă (`ab_*` → `Abilitati/`)** (abilitățile): *A square game ability icon painted in exactly the style of the reference ability icons: a dramatic painterly close-up on a dark warm background with fiery orange and golden light and glowing embers. Subject: a sword sweeping in a wide flat horizontal arc of fire across two dark silhouettes of wolves (a wide sweeping slash hitting two foes). Full-bleed square painting, strong contrast, no frame, no border, no text.*
- **abilitatea Garda (`ab_*` → `Abilitati/`)** (abilitățile): *A square game ability icon painted in exactly the style of the reference ability icons: a dramatic painterly close-up on a dark warm background with fiery orange and golden light and glowing embers. Subject: a warrior's dark silhouette raising a round shield high in front of a kneeling companion, a golden burst of protective light behind the shield (guarding an ally). Full-bleed square painting, strong contrast, no frame, no border, no text.*
- **abilitatea Strigătul de luptă (`ab_*` → `Abilitati/`)** (abilitățile): *A square game ability icon painted in exactly the style of the reference ability icons: a dramatic painterly close-up on a dark warm background with fiery orange and golden light and glowing embers. Subject: a warrior's dark silhouette raising a sword high to the sky and shouting a battle cry, golden rays bursting around him, the silhouettes of companions rallying behind (a battle cry that emboldens the group). Full-bleed square painting, strong contrast, no frame, no border, no text.*
- **abilitatea Contraatacul (`ab_*` → `Abilitati/`)** (abilitățile): *A square game ability icon painted in exactly the style of the reference ability icons: a dramatic painterly close-up on a dark warm background with fiery orange and golden light and glowing embers. Subject: two blades clashing, one parrying the other aside in a shower of sparks, a curved streak of light turning back toward the attacker (a counterattack, a riposte). Full-bleed square painting, strong contrast, no frame, no border, no text.*
- **abilitatea Ochiul dragonului (`ab_*` → `Abilitati/`)** (abilitățile): *A square game ability icon painted in exactly the style of the reference ability icons: a dramatic painterly close-up on a very dark background with cold pale gold and faint violet light. Subject: the huge eye of an ancient dragon of death opening in the darkness, a slit pupil, bone-like scales around it, a thin beam of pale light falling from it onto a small distant figure (the dragon's gaze marking a foe). Full-bleed square painting, strong contrast, no frame, no border, no text.*
- **butonul de acțiune (`m_buton` → `Panou/ButonActiune.png`)** (butoanele): *A game UI button exactly like the three buttons in the reference: a horizontal plaque of deep navy blue with a soft vertical gradient and a faint texture, an ornate bevelled polished gold border with small cut corners, the same border width all around, perfectly straight edges so it can be stretched. Front view, flat, symmetrical, no text, no icon, transparent outside.*
- **iconițele Apără, Schimbă locul, Fugi (o foaie, `m_actiuni`, tăiată în `Iconite/Apara`, `SchimbaLocul`, `FugiOm`)** (butoanele): *Three game UI icons in a row, evenly spaced with clear empty space between them, on a transparent background, in exactly the style of the gold icons on the reference buttons: polished embossed gold with a dark outline and soft painterly shading. From left to right: a heater-shaped shield (defend), two curved arrows chasing each other in a circle (swap places), a running man silhouette in mid-stride (flee). No text, no buttons, no frames.*
- **iconițele mici ale panoului (o foaie, `m_mici`, tăiată în `Mici/Inima`, `Scut`, `Viteza`, `Precizie`, `Daune`, `Critic`, `Eschiva`, `Clepsidra`)** (panoul): *Eight small game UI icons arranged in two rows of four, evenly spaced with clear empty space between them, on a transparent background, in exactly the style of the small icons beside the numbers in the reference panel (polished metal, dark outline, soft shading). Top row: a glossy red heart (health), a silver-grey heater shield (armour), a golden winged streak (speed), a golden crosshair target (precision). Bottom row: a golden sword pointing up (damage), a golden eight-pointed star burst (critical hit), a golden feather (dodge), a golden hourglass. No text, no frames.*
- **bara rândului (`m_bara_rand` → `Panou/BaraRand.png`)** (rândul de sus): *A thin horizontal ornamental bar for a game UI, exactly like the bar that links the portrait rings at the top left of the reference: a slim dark gunmetal rod with a fine gold line along it, ending at each side in a small polished gold diamond cap, perfectly straight and the same thickness along its length so it can be stretched. Front view, only the bar, transparent background, no text.*
- **fereastra explicației (`m_fereastra` → `Panou/Fereastra.png`)** (explicația): *A game UI tooltip window exactly like the ability explanation window in the reference: a dark navy-blue to near-black panel with a faint texture, an ornate thin polished gold border with small decorative gold corner pieces, the same border width on all four sides, perfectly straight edges so it can be stretched. Front view, flat, no text, no icons, no divider, transparent outside.*
- **fereastra roșie a inamicului (`m_fereastra_rosie` → `Panou/FereastraRosie.png`)** (cartea lupului): *A game UI window for an enemy's details exactly like the wolf's card in the reference: a very dark charcoal-red panel with a faint texture and an ornate thin border of deep red enamel and dark gold, small decorative corner pieces, the same border width on all four sides, perfectly straight edges so it can be stretched. Front view, flat, no text, no portrait, no icons, transparent outside.*
- **inelul auriu al celui la rând (`m_inel_aur` → `Panou/InelAur.png`)** (rândul de sus): *A round ornate game UI ring for the portrait of the character whose turn it is, exactly like the large glowing gold ring at the top left of the reference: a thick polished gold ring with fine engraved ornaments, small gold points at the top, bottom, left and right, a soft warm magical glow around its outer edge; the whole inside of the ring is completely empty and transparent. Front view, centered, no portrait, no text, transparent background.*
- **inelul roșu al inamicilor (`m_inel_rosu` → `Panou/InelRosu.png`)** (rândul de sus): *A round game UI ring for an enemy's portrait, exactly like the red rings around the wolves at the top of the reference: a ring of deep red enamel inside a thin dark-gold rim, with fine engraving; the whole inside of the ring is completely empty and transparent. Front view, centered, no portrait, no text, transparent background.*
- **cerul senin (`cer_senin` → `Cer/Senin.png`)** (`ui_icon_joc_nou` din Actul 1): *A small square painted sky to sit behind a character's portrait, in the warm painterly style of the reference illustration: a clear bright blue daytime sky, deeper blue at the top and paler near the bottom, with a few soft wisps of white cloud. Only sky, no sun, no land, no text.*
- **cerul semi-înnorat (`Cer/Innorat.png`)** (`ui_icon_joc_nou` din Actul 1): *A small square painted sky to sit behind a character's portrait, in the warm painterly style of the reference illustration: a partly cloudy daytime sky, patches of soft blue between drifting white and light grey clouds, slightly hazy. Only sky, no sun, no land, no text.*
- **cerul înnorat tare (`Cer/Furtuna.png`)** (`ui_icon_joc_nou` din Actul 1): *A small square painted sky to sit behind a character's portrait, in the warm painterly style of the reference illustration: a heavily overcast stormy sky, thick dark grey rain clouds filling everything, a faint lighter band in the middle, moody. Only sky, no land, no lightning, no text.*
- **cerul de noapte, semi-întunecat (`Cer/Noapte.png`)** (`ui_icon_joc_nou` din Actul 1): *A small square painted sky to sit behind a character's portrait, in the warm painterly style of the reference illustration: a dusky semi-dark night sky, deep blue fading to indigo, a few small stars and thin moonlit clouds, still light enough that a face in front of it stands out. Only sky, no moon disc, no land, no text.*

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

## Iconițele abilităților lui Vale, făcute de autor (13 decembrie 2026)

Stilul ales de autor: desen în cerneală, ca o gravură în lemn, pe o bucată pătrată de pergament vechi cu marginile rupte, fără ramă trasată și fără ornamente. Le-a făcut în ChatGPT. Aici, în `generate/`, sunt copiate cu nume după regulă; originalele, din `Fangs&Honor Visual Novel/Actul 2`, n-au fost atinse:

| Aici | Originalul |
|---|---|
| `iconita_impunsatura.png` | `Iconița Împunsătura.png` |
| `iconita_lovitura_scut.png` | `iconita Lovitura cu scutul.png` |
| `iconita_garda.png` | `iconita Garda.png` |
| `iconita_taietura_larga.png` | `iconita Tăietura largă.png` |

`pregateste_interfata.py` le pune în `Abilitati/`, în locul celor pictate (`ab_*.png`, rămase în folder):
- face opac pergamentul și scoate pixelii aproape invizibili de pe margine (fișierele sunt cu paletă);
- le taie la ce se vede;
- le aduce la 512 px.

Stau pe butoanele abilităților și în cartea grupului, în aceleași rame aurii, pe tot interiorul ramei, cu marginile rupte ale pergamentului pe fondul întunecat.

## „Așteaptă” în locul „Apărării” (13 decembrie 2026, decis de autor)

Fără „Apărare”, la toți, iar în locul ei un buton „Așteaptă”, care sare tura, ca în DD.
- **Clepsidra** butonului, `Iconite/Asteapta.png`, e desenată în cod: `python Tools/img/iconita_clepsidra.py Assets/Art/Interfata/Iconite/Asteapta.png`. E aurie, în relief, cu contur maro-închis, ca scutul, săgețile și omul care fuge. E provizorie și s-a făcut fără credite, până hotărăște autorul dacă generăm una.
- **Scutul** (`Iconite/Apara.png`) nu mai e în temă. Fișierul a rămas pe disc.
- `Iconite/Aparare.png` rămâne iconița stării „În gardă” (Garda lui Vale).
- **Stările noi**, cu iconițe provizorii: Riposta (`Iconite/Contraatac.png`) și Atacul în plus (`Abilitati/Strigat.png`).

## Panoul de jos: decoruri, raftul obiectelor, butoanele și steagul (14 decembrie 2026, cerut de autor)

**Decorurile**, din lumea noastră, gravate în auriu pe ardezia panoului ca un basorelief, discrete (alese de Claude, cu mână liberă de la autor):
- **turnul magilor de pe Zidul II**, între panoul celui la rând și acțiuni;
- **un Stâlp al Jurământului de pe Zidul III**, între acțiuni și obiecte;
- **Biblioteca Sol**, schițată (domul cu rombul), în stânga;
- **un ochi de dragon**, în dreapta, **sculptat chiar în ardezia panoului** (cerut de autor), fără nicio urmă caldă și fără să licărească.

Biblioteca și ochiul sunt **mari, fără chenar** (cerut de autor): fiecare stă în mijlocul pătratului gol de la capătul panoului, între rama de piatră și prima (sau ultima) parte, cât îl lasă pătratul, atingându-i marginile. Pătratul e mai lat pe un ecran mai lat, așa că `CapatPanou` le măsoară din nou când se schimbă lățimea. Ca să le fac loc, panoul celui la rând s-a strâns de la 680 la 570, cu barele mai scurte, iar golurile dintre părți au 50 px. **Biblioteca, din 25 decembrie 2026** (cerut de autor: „trebuie centrat puțin mai bine”): stă pe mijlocul pătratului ei, cu 4 px liberi de fiecare parte, întreagă sub vârful steagului; pe un ecran mai lat stă lângă steag, mai mare. Până atunci era lipită de stânga, iar steagul îi acoperea cupola. Cifrele sunt în `InterfataLupta` (`k_Steag…`, `biblioteca`).

Referințele autorului nu erau în `Actul 2/Referinte/` (folderul nu există). Am folosit pozele din `Codexul Aldariei/Harta si locatii Aldenor/Altaris/` (`Turnul magiilor zidul II.png`, `Cele 7 turnuri de protectie de pe zidul III.png`, `Libraria.png`) și ochiul trimis de autor în conversație. Toate sunt copiate în `referinte/` (doar pe PC), iar originalele n-au fost atinse.

S-au făcut cu **GPT Image 2.6** (high, fundal transparent), câte o imagine din fiecare, cu referința ei, 1,25 credite fiecare. Toate au ieșit bine din prima. În `generate/`:

| Fișier | Promptul, pe scurt |
|---|---|
| `decor_turnul_magilor.png` (9:16) | *the mage tower from the reference image … rendered only as polished gold line engraving with a little soft gold relief shading, like a gold-inlaid bas-relief carved into dark slate; straight front view* |
| `decor_stalpul_juramantului.png` (9:16) | refăcut cu un zidișor cu creneluri la bază, ca la turn, pentru continuitate (cerut de autor): *the same pillar of image 1, unchanged, but standing on a short crenellated wall at its foot, exactly like the low wall at the base of the tower in image 2*, cu stâlpul și turnul ca referințe; 2 variante (aleasă `variante/stalp_zid_a.png`; cel fără zid e `variante/stalp_fara_zid.png`) |
| `decor_biblioteca_sol.png` (3:2) | *a minimal sketch of the library: the outline of its great ribbed dome with the diamond-shaped finial, the columns and arched windows, the steps, a few fine polished gold engraved lines* |
| `decor_ochi_dragon.png` (3:2) | *the dragon's eye as a gold engraving, a vertical slit pupil, iris lines, brow plates and scales …; no flowers, no petals* |

`python Tools/img/pregateste_interfata.py "<folderul Fangs&Honor Visual Novel>" decor` le curăță de abur, le taie și le aduce la 512 px (în `Decor/`). Pe panou stau la 40% tărie, cu o margine întunecată dedesubt, ca tăiate în piatră. Turnul și stâlpul stau în golurile dintre cele trei părți, la aceeași înălțime, ca zidurile lor să fie la un nivel; zidul cu creneluri de la bază intră sub ramele părților, deci pare același zid care trece pe sub panou.

**Obiectele:** un singur raft, chiar partea a treia cu rama ei. Are două rânduri de câte patru căsuțe, cât cele ale abilităților (98 px) și la aceeași distanță (10 px), în aceeași ramă aurie. Obiectul ocupă cam ¾ din căsuță, iar numărul stă într-o bulină mică în colț, închisă la culoare, cu margine aurie. Căsuțele goale sunt adâncite: mai întunecate, cu umbră pe margini, mai ales sus, și cu rama mai stinsă. Bulina și adâncitura sunt desenate în cod.

**Butoanele acțiunilor** (Așteaptă, Schimbă locul, Fugi) sunt cele făcute de autor (`Actul 2/Personaje/3 butoane.png`, copiat aici ca `butoane_actiuni.png`): placa albastră, rama aurie cu romburi la capete și iconița pe ele. Imaginea era opacă, pe fond alb-gri. `python Tools/img/butoane_actiuni.py Surse/Interfata/generate/butoane_actiuni.png Assets/Art/Interfata/Panou` scoate fondul (din umbra de sub butoane rămâne o umbră slabă) și le desparte în `ButonAsteapta.png`, `ButonSchimba.png` și `ButonFugi.png`. Numele stă pe albastru, lângă iconiță. Nu ating chenarul (cerut de autor): sunt aliniate cu căsuțele abilităților de deasupra, câte 135 px, cu loc între ele și ramă pe toate părțile.

**Steagul:** a rămas unul singur, în stânga (cerut de autor). E același steag, cu același romb și același chenar, dar așezat altfel: pus peste marginea de sus a panoului, cu un fald, curge în falduri și are vârful puțin într-o parte. GPT Image 2.6, cu steagul vechi ca referință: 2 variante, plus 2 dintr-o primă încercare cu emblema schimbată, pe care autorul n-a vrut-o. Toate sunt în `generate/variante/`; aleasă e `steag_drapat.png`, iar cel vechi e `m_steag.png`.

**Ochiul sculptat în piatră** (cerut de autor, să pară parte din panou): GPT Image 2.6, cu ochiul autorului și o bucată din ardezia panoului ca referințe (`referinte/ref_ardezie_panou.png`, din `Panou/PanouLupta.png`); 2 variante, în `generate/variante/ochi_piatra_a.png` și `_b.png`. Autorul a ales-o pe prima, fără urma caldă din pupilă (`decor_ochi_piatra.png`). `python Tools/img/gravura_piatra.py Surse/Interfata/generate/decor_ochi_piatra.png Assets/Art/Interfata/Decor/OchiPiatra.png --gri` o face din aceeași piatră ca panoul: îi ia doar luminozitatea, în culoarea ardeziei, cu reliefului puțin mai blând, și îi estompează marginea într-un oval, ca să se topească în panou. În temă e `decorOchiPiatra`; fără el, revine ochiul auriu (`Decor/OchiDragon.png`, cu o lumină caldă, nemișcată, pe pupilă). Licărirea pupilei e scoasă (autorul n-o vrea).

**Credite:** 5 pe decoruri și 5 pe steaguri, în total **10**, cât a dat autorul (75,25 → 65,25); apoi 2,5 pe stâlpul cu zid (→ 62,75) și 2,5 pe ochiul în piatră (→ 60,25), cerute de autor.

## Cursorul mouse-ului (14 decembrie 2026, cerut de autor)

Imaginile autorului, din `Fangs&Honor Visual Novel/Actul 2/Mouse/` (`ui_cursor.png`, `ui_cursor_click.png`, 100×100), copiate aici ca `cursor.png` și `cursor_clic.png`: o mănușă de piele care arată, iar la clic aceeași mănușă cu vârful degetului aprins.
- În joc: aduse la 48 px (Lanczos, **propus de Claude**: mărimea obișnuită a unui cursor pe 1080p), în `Assets/Resources/Cursor/Cursor.png` și `CursorClic.png`, importate ca cursoare (rândurile `cursor=` din `Surse/interfata.txt`, `Tools/unity/InterfataBuilder.cs`).
- `Assets/Scripts/Interfata/CursorJoc.cs` îl pune la pornire și îl păstrează în toate scenele: cursorul obișnuit, iar peste ce se poate apăsa și cât e apăsat un buton al mouse-ului, cel de clic. Vârful degetului e punctul clicului.

## Bara de viață și armură de deasupra luptătorilor (14 decembrie 2026, cerut de autor)

Imaginile autorului, din `Fangs&Honor Visual Novel/Actul 2/Personaje/`: `Weathered Bronze Health Bar.png` (bara plină: roșu pentru viață, gri la capăt pentru armură) și `Empty Ornate Bronze Bar Frame.png` (bara goală). Sunt copiate aici ca `bara_plina.png` și `bara_goala.png`; originalele n-au fost atinse.

`python Tools/img/bara_viata.py` le taie în patru piese, în `Assets/Art/Interfata/Bara/` (rândurile `baruta…` din `Surse/interfata.txt`, câmpurile `baruta…` din temă, ca să nu se încurce cu bara din panoul de jos):
- `BaraGoala.png`: bara goală, în spate;
- `BaraRama.png`: aceeași ramă, cu deschizătura străvezie, pusă peste umpluturi: capetele teșite le taie colțurile, iar umbra ei interioară cade peste ele;
- `BaraViata.png`: roșul din bara plină;
- `BaraArmura.png`: griul de la capătul ei, oglindit pe toată lungimea.

În joc (`InterfataLupta`), bara are 150 px lățime și proporția desenului (9,156). Roșul și griul se văd cât merg (umplere orizontală), nu se strâng. Ce s-a pierdut rămâne întunecat, ca în bara goală. O linie închisă de 1,5 px desparte roșul de ce urmează, ca în desen. Unealta măsoară unde e deschizătura (x 0,0268–0,9717; y 0,2406–0,7594 de jos) și o scrie; dacă se schimbă desenul, cifrele se pun în `k_BaraDeschisMin/Max`.

**Două bare de pe aceeași linie nu se calcă** (făcut, 25 decembrie 2026; propus de Claude): `InterfataLupta.Bare.cs`. Când cifrele uneia ar ajunge sub bara vecinului (un luptător lat: Vânătorul, Stegarul), se dau la o parte amândouă, câte jumătate, lin. Cât doi își schimbă locurile, barele lor trec una peste alta. Ce stă la capătul unei bare (vârful auriu, medalionul, fâșia „Ochit”) merge cu ea: `Alaturi(l)`.

**Stările** stau acum în pătrățele deasupra barei, la toți (cerut de autor: sub bară, cele de pe linia de jos intrau sub panoul de jos). Cu mouse-ul pe un pătrățel apare căsuța mică a interfeței, cu numele stării, ce face (cu cifrele ei) și cât mai ține (cerut de autor). Textele sunt propuse de Claude (`ExplicaStare`).

## Interfața Actului 2, afară din luptă: piesele comune (18 decembrie 2026, `interfata_actul2.md`)

- **Trei schițe de așezare** trimise autorului (satul și drumul, făcute din piesele jocului: `_teste/interfata2/schita_*`):
  - A, totul sus;
  - B, o bară jos, ca în luptă;
  - C, colțuri.
  Până alege el, sunt făcute piesele comune.
- **Iconițele noi** sunt 19, generate cu Seedream 5.5 după iconițele luptei, ca referință de stil (bronz și aur în relief, fundal transparent).
  - Pentru zimbrac am pornit de la desenul autorului (fără coarne, cu botul de bou): primele două încercări aveau coarne sau semănau cu un leu.
  - `Tools/img/iconite_actul2.py` le taie din foile din `Surse/Interfata/Actul2/` în `Assets/Art/Interfata/Iconite/`: Rucsac, Meniu, EcranComplet, Inapoi, Ratii, Monede, Convoi, Cal, Zimbrac, PeJos, Obosit, Foc, Lemne, Vanatoare, Pansament, Povesti, Harta, Cort, Desagi. În temă se numesc `icon<Nume>`.
- **Plăcile noi**, cerute de autor fiindcă placa cu patru nituri în colțuri nu i-a plăcut:
  - cartușul albastru cu romburi aurii sus și jos (`PlacaOra`), pentru ora și data de sub cadran;
  - banda albastră lungă, cu vârfuri și romburi (`Banda`, 9-slice pe lățime), pentru numele locului și „Înapoi”.
  - Din trei variante (Seedream 5.5, după piesele subțiri ale luptei, `Nume`, `Fereastra`, steagul), au rămas acestea două.
- **Data**:
  - pe cartușul de sub cadran sunt ora și ziua săptămânii, ziua, luna și anul;
  - zilele trec odată cu ora, la miezul nopții (`MomentulZilei.Ziua`);
  - lunile au numele vechi românești (Gerar … Undrea; a treia e „Marț”: autorul, 27 decembrie 2026), câte 30 de zile; începutul pe 15 Brumărel 1112, într-o luni, e PROVIZORIU (`Assets/Scripts/Lumina/Calendar.cs`).
- **În sat, ca în Actul 1 și în toate cele trei schițe**:
  - numele locului sus la mijloc, pe bandă, cu rombul deasupra;
  - butoanele pătrate dreapta-sus, doar cu iconițe (Inventar, Cartea, Meniu, Ecran complet), cu numele lor la mouse;
  - „Înapoi” jos în dreapta.
  - Ferestrele inventarului, ale cărții și ale meniului veneau mai târziu; între timp au venit toate (meniul din joc, în tura de noapte, decembrie 2026). Tastele I și C fac același lucru.
  - Esc duce înapoi; nu deschide meniul.
  - Cadranul cu ora stă deocamdată sus în stânga, ca în schițele B și C.
- **Credite**: 8,5 (iconițele, 3 foi: 4; plăcile, 3 variante: 4,5), 1106,75 → 1098,25.

## Satul, în așezarea A (18 decembrie 2026, aleasă de autor)

Autorul a ales schița A, cu cadranul, vremea și ora mutate între titlu și cele 4 butoane.

- **Sus în stânga, panoul grupului** (`BaraGrupului`):
  - fețele celor 6, fiecare în medalionul din luptă, cu inelul roșu de viață, armura gri și stările dedesubt;
  - la mouse, numele, viața și armura; un clic îl va deschide în carte (deocamdată „Cartea vine curând”).
- **Sub fețe, proviziile**: rațiile, cu câte sunt și pentru câte zile ajung (o rație pe personaj pe zi; când ajung pentru 2 zile sau mai puțin, numărul pulsează roșu), și monedele.
- **Sus la mijloc**: numele locului, pe bandă.
- **Între nume și butoane** (`SemneleZilei`): vremea, cu ce face la mouse ca în luptă, și cadranul zi/noapte cu ora și data.
- **Sus în dreapta**: cele 4 butoane, iar sub ele zilele până la convoi (iconița cu steagul orcilor).
- **Jos în dreapta**: „Înapoi”.
- **Starea grupului** (`Grupul`) e PROVIZORIE: la început e doar Vale, odihnit, cu 12 monede, două brațe de lemne și nicio rație (Fratele Elian și Finn intră la sfârșitul discuțiilor lor, vezi `Surse/Baum/README.md`), iar convoiul e la vreo 60 de zile în ziua 1.

## Harta sectorului (18 decembrie 2026)

(Din 25 decembrie 2026, cardul locurilor, numele, panoul întâmplărilor și sosirea arată altfel: „Interfața drumului”, în `Surse/Sector7/README.md`.)

Detaliile sunt în `Surse/Sector7/README.md`. Pe scurt:
- **Harta Sectorului 7** (al Baumului; atunci, Sectorul 6) e o ilustrație nouă, ziua și noaptea, deasupra hărții satului: „Înapoi” de pe harta satului duce la ea.
- **Interfața e aceeași ca în sat**, așezarea A: grupul și proviziile sus în stânga, numele sus la mijloc, cadranul cu ora și data, butoanele.
- **Locurile** au numele pe benzi mici, sub ele, și strălucesc puțin.
- **Indicatorul** e fața lui Vale în rama de bronz, cu iconița mersului lângă el.
- **Cardul unui loc** e o fereastră de ardezie, ca în luptă. Arată cât ține drumul, când ajung, câte nopți în tabără și câte rații trebuie. Butoanele „Pornește” și „Închide” sunt pe banda albastră.
- **Pe drum**:
  - drumul punctat, cu un cort la fiecare noapte și rombul auriu deasupra țintei;
  - rațiile mâncate urcă cu roșu;
  - replicile apar jos în stânga, cu fața celui care vorbește.
- **Credite**: 7,5 (1098,25 → 1090,75). Interfața are acum 16 din cele 100 date de autor.

## Drumul văzut de aproape și evenimentele (18 decembrie 2026)

Detaliile sunt în `Surse/Sector7/README.md`. Pe scurt:
- **Drumul de aproape** are interfața din sat (așezarea A), cu „Spre <loc>” sus și „Înapoi” spre hartă.
- **Harta mică** e într-o fereastră de ardezie, sub plăcuța convoiului. Arată drumul punctat, corturile, ținta și fața lui Vale.
- **Replicile** apar jos în stânga, ca pe hartă.
- **Panoul unui eveniment** e la mijloc, peste lumea întunecată. Are titlul cu rombul auriu, textul și opțiunile pe banda albastră. Opțiunile care nu se pot alege sunt stinse, cu motivul.
- **După alegere**, panoul arată ce urmează și ce s-a câștigat (verde) sau pierdut (roșu), cu „Mai departe” sau „La luptă”.
- **În luptă**, la sfârșit, „Mai departe” duce înapoi pe drum, în loc de „Încă o luptă”.

## Tabăra de noapte (18 decembrie 2026)

Detaliile sunt în `Surse/Tabara/README.md`. Pe scurt:
- La apus, peste hartă sau peste drum, apare tabăra pictată (în pădure sau în câmp), cu focul aprins sau stins, și sunetul ei.
- Jos e panoul taberei, o fereastră de ardezie. Fiecare din grup are fața, viața și patru butoane pătrate cu iconițe: odihnă, lemne, vânat, oblojit. Cel ales are marginea aurie.
- În dreapta: focul, cina și poveștile.
- „Dormiți” arată cum a trecut noaptea, cu verde ce s-a câștigat și cu roșu ce s-a pierdut, plus vorbele de la foc. Apoi „La drum, în zori”.
- Credite: 10,5 (1090,75 → 1080,25). Interfața are acum 26,5 din cele 100.

## Cartea (18 decembrie 2026)

Cum e acum: „Cartea lui Vale”, mai jos.

Se deschide din butonul cărții (dreapta sus), cu tasta C sau cu un clic pe o față din grup. Se închide cu „Închide”, cu Esc, cu clic dreapta, cu C sau cu un clic lângă ea. Cât e deschisă, mersul așteaptă.

Cartea deschisă e cea din Actul 1, ca panoul grupului din luptă. Peste ea, patru semne de carte: Grupul, Abilitățile, Misiunile, Jurnalul (`Assets/Scripts/Sat/CarteaJocului.cs`).
- **Grupul**:
  - în stânga, fețele celor din grup, portretul celui ales în ramă și cifrele lui (viața de acum, armura, viteza, precizia, eschiva, daunele, criticul);
  - în dreapta, cine e și de ce merge, după ce a hotărât autorul în `jocul_nou.md`;
  - încrederea în Vale, PROVIZORIE, până vine încrederea din Actul 1.
- **Abilitățile**:
  - cele 4 active (se aleg înainte de luptă, nu aici);
  - abilitatea de sub mouse, explicată, cu imaginea ei și grilele;
  - în dreapta, toate, iar cele neînvățate stinse, cu lacăt și locul unde se învață.
- **Misiunile**, PROVIZORII, după ce a hotărât autorul:
  - „Drumul spre Altaris”, cu pașii ei: plecarea din Baum, sătucul cu cai unde așteaptă Kaia, Altarisul înaintea convoiului (cu zilele rămase);
  - „Rămas-bun”, cele două zile din sat.
- **Jurnalul drumului**, zi cu zi, scris singur pe drum: plecările și sosirile, fiecare noapte în tabără (unde, cu foc sau fără, vânatul, cei flămânzi), ce s-a întâmplat pe drum și ce s-a ales, luptele. Pagini câte două, cu „înapoi” și „înainte”; se deschide la cele mai noi.

## Inventarul (18 decembrie 2026)

(Fereastra de atunci și „Echipamentul” de mai jos nu mai sunt: din 25 decembrie sunt un singur ecran, „Inventarul, un singur ecran”, la sfârșitul fișierului.)

Se deschide din butonul rucsacului (dreapta sus) sau cu tasta I. Se închide cu „Închide”, cu Esc, cu clic dreapta, cu I sau cu un clic lângă el. Cât e deschis, mersul așteaptă (`Assets/Scripts/Sat/InventarulGrupului.cs`).

Arată ca interfața de luptă, nu ca piesele Actului 1, care rămân doar referință: fereastra de ardezie, numele pe banda albastră și căsuțele aurii ale abilităților și obiectelor din luptă, cu numărul într-o bulină.
- **Echipamentul fiecăruia** din grup, nu doar al lui Vale:
  - arma;
  - setul (cap, haină, pantaloni; cu tot setul, personajul arată altfel). Deocamdată niciunul nu are un set;
  - armura, cu numele ei și nivelul (1–3) în romburi aurii, ca la fierar.
  - La mouse, ce face fiecare.
- **Rucsacul grupului**:
  - rațiile, lemnele și obiectele de luptă (poțiunile, pansamentele, pâinea) la vedere, cu câte sunt; monedele lângă titlu;
  - pe jos are 12 locuri. Șaua zimbracului (după sătucul cu cai) și a calului dau încă câte 6 (decis de autor: șaua dă loc în inventar), arătate deocamdată închise, cu lacăt. Câte locuri sunt e PROVIZORIU (propus de Claude).
- Obiectele vin din aceeași listă ca în luptă (`Assets/Date/ObiecteGrup.asset`, `items=` în `Surse/Baum/sat.txt`).

## A doua trecere, după ce a văzut autorul (18 decembrie 2026)

- **Fețele grupului** sunt mai distanțate, în bară și în carte. Monedele stau sub rații.
- **Rama vieții și armurii**: generată (Seedream 5.5; `generate`: `v2/inel_b.png`). E un cerc de bronz și aur, cu un canal întunecat în care curg viața (roșu) și armura (gri), și romburi sus și jos. Gaura și canalul sunt măsurate (`inelGaura`, `inelCanalDe`, `inelCanalPana` în `Surse/interfata.txt`). Toate fețele cu viață o folosesc, și în luptă.
- **Semnele de carte**: catifea albastră cu chenar auriu fin și un romb (`SemnCarte.png`, 9-slice), în locul plăcuței cu patru nituri. „Închide” din carte stă pe banda albastră.
- **Ramele cu imagini** (portretul, imaginea abilității): imaginea stă acum sub rama aurie subțire a portretelor din luptă, tăiată exact la deschizătura ei. Dedesubt e un fundal nou, generat: catifea albastră cu o lumină caldă și filigran auriu în colțuri (`FundalPortret.png`).
- **Pătrățelele grilelor** („de unde”, „pe cine”, „pe ai noștri”) au fiecare un chenar auriu fin (`Celula.png`, generat).
- **Titlurile** (numele locului, „Inventarul” și celelalte) sunt cu 15% mai mici.
- **Fișa de la mouse** stă acum deasupra inventarului și a cărții.
- **Iconițele rucsacului și ale echipamentului** sunt în stilul obiectelor din Actul 1 (cerut de autor): pictate realist, fără contur. Sunt generate cu patru obiecte din Actul 1 ca referință (`scut_lemn`, `vesta_piele`, `gluga`, `jambiere_piele`), în două foi de câte 8: scutul, vesta, roba, tunica, trei perechi de pantaloni, mantia, căciula, gambesonul, coiful, pumnalul, rațiile, lemnele, plosca, ceaunul. O primă foaie, cu contur, a rămas nefolosită.
- **Echipamentul fiecăruia**, într-o fereastră a lui (cerut de autor: ca la Vale în Actul 1, cu drag&drop, personajul în A-pose; nu în carte). Se deschide din „Echipamentul lui ›” (în carte, sub „Abilitățile lui”) sau cu un clic pe setul din inventar (`EchipamentulGrupului.cs`):
  - **Personajul** stă în mijloc, în A-pose, pe catifea, în rama aurie. Vale și Elian au A-pose-ul din Actul 1, Finn pe cel nou al autorului (cerut de autor).
  - **Cele cinci locuri** (capul, haina, arma, pantalonii, mâna stângă) sunt în jurul lui, legate printr-o linie aurie de unde stau pe el.
  - **În dreapta, rucsacul grupului**: o piesă se trage pe locul ei, și locurile potrivite se aprind; ce era acolo trece în rucsac. O piesă trasă înapoi intră în rucsac, iar pe un loc greșit apare un mesaj. Un clic face același lucru.
  - **Sub rucsac, setul de vânător**: căciula, mantia și pantalonii de piele, bifate când le poartă. Toate trei dau +1 armură.
  - **PROVIZORIU** (propus de Claude): piesele, armura lor și setul. Armura din echipament intră și în luptă (din 25 decembrie 2026), iar înfățișarea cu tot setul vine când se desenează.
- `python Tools/img/interfata_v2.py` taie și pregătește toate piesele noi.
- **Credite**: 20 (1080,25 → 1060,25). Interfața are acum 46,5 din cele 100.

## A treia trecere (18 decembrie 2026)

- **Interfața încape toată pe orice ecran**: pânza se lărgește (Expand), deci tot dreptunghiul de 1920×1080 se vede. În fereastra Game din Editor, mai lată, semnele cărții ieșeau tăiate sus.
- **Semnele de carte sunt butoane întregi** (cerut de autor: „butoane, nu jumătăți de butoane”): aceeași catifea, cu șnurul auriu și jos (`SemnButon.png`, făcut din semnul vechi în `interfata_v2.py`). Stau întregi pe marginea de sus a cărții, iar cel deschis e ridicat și luminat.
- **În spatele ferestrelor** (cartea, inventarul, echipamentul), ecranul e estompat (cerut de autor). Se copiază la deschidere și se estompează de câteva ori, pe o copie mică (`FundalEstompat.cs`, `Resources/Interfata/EstompareEcran.shader`).
- **Echipamentul are „‹ Înapoi”** când e deschis din carte sau din inventar, și te întoarce acolo. Deschis altfel, are „Închide”. Esc și un clic pe lângă fac la fel.
- **Haina** are locul în dreapta personajului, lângă mâna stângă (cerut de autor).
- **Înălțimile**: Elian e cel mai înalt, Vale e cu foarte puțin mai scund, iar Finn e aproape cât Vale (cerut de autor). Toți trei sunt la aceeași măsură, în aceeași ramă (puțin mai mare).
- **Personajele stau pe pământ**: în imaginile abilităților din carte și în A-pose, tălpile stau pe o pată de lumină caldă, cu o umbră scurtă sub ele, ca pe pământul din luptă (cerut de autor: nu ca un abțibild). Tălpile se găsesc singure, din imaginea fiecăruia.
- **Inventarul, partea stângă** (cerut de autor: altceva decât arma și setul). Pentru fiecare: fața, cu numele centrat sub ea, bara vieții și a armurii (cu ce adaugă echipamentul) și nivelul armurii. Apoi cele patru abilități active (un clic le deschide în carte) și butonul „Echipamentul”.
- **Rațiile și monedele**: plăcuțele sunt cât textul, iar iconițele sunt mai mici și nu mai ating vârful din stânga.
- **Cadranul zilei e la jumătate** (cerut de autor). Ora și data stau pe cartușul lor, mai lat decât cadranul, ca să se citească.
- **Titlurile**: literele sunt cu 15% mai mici, iar benzile au mărimea de dinainte (cerut de autor). Titlurile aurii au o umbră moale.
- **La mouse**: butoanele (cele pătrate de sus, „Înapoi”, „Închide”, semnele, căsuțele cu obiecte, abilitățile, fețele) cresc puțin și se apasă la clic.
- **Sătenii de pe harta satului**, jos, unde harta e estompată, sunt și ei estompați, cu atât mai tare cu cât sunt mai jos (`Mers.shader`, `TrecatoriSat.estompare`).
- **Hărțile**: în locul lui „Înapoi” e acum o iconiță cu o hartă (cerut de autor). În sat, harta zonei duce pe harta sectorului; acolo, harta mare duce pe harta Aldenorului. Pe harta Aldenorului, harta zonei duce înapoi în sector. Iconițele sunt generate în stilul iconiței hărții din Actul 1 (`v3/iconite_harta.png`). Detaliile: `Surse/Sector7/README.md` și `Surse/Aldenor/README.md`.
- **Pe harta Aldenorului, fișa unui sector** nu mai stă lângă mouse, ci în stânga, sub monede (cerut de autor). La fel și mesajul „Încă nu se poate intra”. Fișele fețelor, ale plăcilor și ale butoanelor rămân lângă mouse.
- **Trecerea prin tot scrisul** (cerută de autor):
  - textul nu mai intră sub vârfurile benzilor (numele locurilor de pe hartă, „Înapoi”, butonul „Echipamentul”);
  - opțiunile evenimentelor se micșorează singure dacă sunt prea lungi;
  - umbre moi sub titlurile aurii ale fișei de drum, ale evenimentelor și ale taberei;
  - efecte la mouse pe „Pornește”, pe opțiunile evenimentelor, pe treburile din tabără, pe harta mică și pe indicatorul cu Vale;
  - pe un drum de multe zile desenat scurt, nopțile apropiate se adună într-un singur cort, cu numărul lor;
  - iconița hărții se ascunde cât e deschisă tabăra de noapte.


## A patra trecere: ca în Actul 1 (20 decembrie 2026, cerută de autor)

Piesele Actului 1 sunt în `Assets/Resources/Actul1` (`Tools/img/interfata_actul1.py`), iar mărimile sunt cele din Actul 1, pe scena de 1920×1080. Fonturile și piesele le dă `Assets/Scripts/Interfata/FonturiActul1.cs`:
- **Georgia**, fontul Actului 1, e a Microsoft, deci nu intră în repo. Jocul o ia din Windows cât rulează; unde nu e, rămâne fontul temei.
- **Caveat și Dancing Script** (OFL) sunt în `Assets/Fonts`.
- **Semnele ✓ și ▸** vin din Segoe UI Symbol, tot din Windows, pentru că scrisul de mână nu le are.

Ce s-a schimbat:
- **Dialogul** (`DialogSat.cs`):
  - fundalul casetei are colțuri rotunjite și ajunge la 6 px de marginea ramei (`Forme.rotunjit`);
  - textul e Georgia 32, iar gândurile, Georgia italic;
  - numele e pe placa Actului 1, iar ochiul stă jos în stânga;
  - alegerile își schimbă imaginea sub mouse;
  - săgeata pulsează;
  - cât se vorbește, se ascunde toată interfața (`InterfataSat.AscundeHud`).
- **Butoanele pătrate și „Înapoi”** sunt ale casei din Actul 1: 102×102, iar sub mouse e imaginea luminată, la 116.
- **Panoul mic** (`PanouMic.cs`) e tabla cu banda albastră și butoanele de pergament, câte două pe rând. Îl folosesc „Dormi” (patul: `vorbeste=pat|Patul|@dormi`), „Arunci...?” și întrebarea de la „De luat”.
- **Cufărul și rucsacul** (`CufarulSat.cs`, `Rucsacul.cs`):
  - ecranul e al Actului 1;
  - un clic pe un obiect îl arată în căsuța de jos, cu ce se poate face cu el;
  - obiectele se trag între foi;
  - ce nu încape așteaptă pe foaia lui, „De luat” (mai jos, la inventar);
  - ce primește grupul dintr-un dialog sau eveniment intră cât încape (`Rucsacul.Primeste`);
  - căsuța obiectului ales e cea din Actul 1 (`.detalii-inv`): fundal abia mai deschis, chenar subțire rotunjit, iconița în stânga, numele în Georgia îngroșată, descrierea, apoi butoanele de pergament, cât cuvântul lor;
  - echipamentul nepurtat nu ocupă loc (decis de autor): stă pe un rând al lui, sub locuri, și la cufăr, și în inventar (din 25 decembrie 2026).
- **Cartea, la misiuni** (`CarteaJocului.cs`) e pagina Actului 1. Cartea e puțin mai mică și mai sus, iar „Închide” e dedesubt, pe pergament.
- **Strălucirea locurilor** are un material al ei (`Assets/Shaders/Stralucire.shader`, `Assets/Art/Baum/Efecte/Stralucire.mat`).

**De ce ieșeau mai tari decât în Actul 1.** Browserul amestecă culorile în sRGB, iar proiectul, în spațiu liniar. Așa, aceeași transparență iese altfel:
- **Lumina** iese mai tare. Strălucirea de 0,3 se vedea aproape ca una de 0,5, de aceea părea groasă. Shaderul ridică transparența la puterea 1,4 (`_Gama`); așa iese aproape ca în Actul 1 pe fundalurile din Baum.
- **Umbra** iese mai slabă. Voalul negru de 0,45 de sub dialog lăsa scena la 77% din lumină, nu la 55%. `FonturiActul1.Voal` dă transparența care întunecă la fel ca în Actul 1: 1 − (1 − a)^2,2. Peste negru, potrivirea e exactă.

## Tastele, Esc și fețele grupului (făcut, 25 decembrie 2026, în tura de noapte)

Direcțiile sunt ale autorului (răspunsurile din 23 decembrie). Forma și cifrele sunt **propuse de Claude**, PROVIZORII.

- **Tastele de probă** sunt ale panoului F2 (`PanouTest.TasteDeProba`) și merg doar cât e el deschis:
  - 1–4 momentul zilei, V vremea, S stelele;
  - Space și L: lovitura de probă din luptă sau, în scenele de probă, mersul și garda personajelor;
  - într-un dialog nu merg nici atunci.
  - `MomentulZilei` și `TestMers` nu mai ascultă nicio tastă. Oricând merg F2, F3 (sunetele) și F (ecran complet).
- **Harta sectorului** cere harta Kaiei într-un singur loc, `SatNavigare.Schimba`. Pe acolo trec iconița, Esc, clicul dreapta și clicul pe „Sectorul 7” de pe harta Aldenorului, cu același mesaj. Iconița rămâne stinsă (0,45) până o dă Kaia.
- **Dialogul**: Esc ține loc de „La revedere.” doar în meniul omului. În rest, Esc și clicul dreapta nu fac nimic, iar discuțiile fără meniu se duc până la capăt.
- **I și C** nu se deschid peste dialog, cufăr sau panourile mici. La un eveniment de pe drum și în tabără merg: din inventar se fac rații.
- **Esc** și clicul dreapta închid panoul „Dormi” și cufărul. Panourile care cer un răspuns (întrebarea de la „De luat”, veștile) rămân.
- **Fețele grupului** (`BaraGrupului`) se refac pe loc când intră sau pleacă cineva.
  - Fața celui venit are o strălucire aurie care se stinge în 1,5 secunde. Secundele se numără doar cât se vede rândul: cine intră în grup într-un dialog strălucește când se închide dialogul.
  - La 5–6 fețe, pasul dintre ele scade de la 124 la 110 px.
  - Fișa și clicul unei fețe țin omul, nu locul lui în listă.
- **Veștile**: panoul mic al Actului 1, cu „Mai departe”, pentru ce contează (sfârșitul unei lupte, sosirea după un drum lung, cine pleacă). Mesajele de un rând rămân în fișa de la mouse și stau după lungime. Fâșia de pergament de jos, din anexa satului, nu e făcută.

## Un singur loc știe ce e deschis (făcut, 27 decembrie 2026, în tura de noapte; propus de Claude)

`Assets/Scripts/Interfata/Ferestre.cs` ține ferestrele deschise în ordinea în care stau una peste alta: în sat, pe hărți, pe drum, în tabără și în luptă. Cea de deasupra aude Esc, clicul dreapta și tastele ei, iar aceeași apăsare n-o mai aude nimeni altcineva. Orele, mersul și clicurile din lume întreabă tot acolo.

- **Patru straturi**, de jos în sus: `Foaie` (foaia unui loc de pe hartă: orele trec, harta aude), `Pagina` (o întâmplare, tabăra, pagina etapei: peste ele se deschid cartea, rucsacul și meniul), `Fereastra` (o discuție, o întrebare, cartea, meniul: orele stau) și `Negru` (trecerea dintre două scene: nu aude nimeni).
- **Esc și clicul dreapta** închid doar ce e deasupra. Rămân deschise panourile care cer un răspuns. Într-o discuție, clicul dreapta nu face nimic, iar Esc spune „La revedere.” doar în meniul omului. Pe ecranul gol, amândouă duc un loc înapoi; de pe harta Aldenorului, la harta sectorului.
- **Un clic grăbit** (cifrele sunt PROVIZORII, în capul clasei): ce tocmai a apărut nu aude clicul, Enter, Spațiu și cifrele o treime de secundă, iar cine tot apasă în același loc nu e auzit până nu se oprește trei zecimi de secundă (`Ferestre.Apasat`, spus de cursor la fiecare apăsare). Cât nu se aude, vârful mănușii e stins. Esc și clicul dreapta se aud imediat.
  - Regula e și la uși, la „Înapoi”, la răspunsurile unei discuții, la cartoanele de la „Joc nou” și la paginile nopții.
  - **Într-o discuție** (`DialogSat.AsteaptaContinua`, `AsteaptaAlegerea`), replicile merg cât de repede apeși: și prima, și cele de după un răspuns pierd doar al doilea clic al unui dublu clic (`Ferestre.Schimbat(true)`). Același răspuns, sub aceeași replică („Pâine și apă”, de cinci ori), aude fiecare clic.
  - **O scenă nouă** (drumul de aproape, întoarcerea la hartă, o luptă) se socotește la fel, din primul ei cadru: clicurile date cât se încarcă erau pentru cea dinainte (`Ferestre.AltaScena`). Un dublu clic pe „De aproape” apăsa acolo „Pe hartă”, care stă în același loc.
  - În luptă, un dublu clic pe o abilitate o lasă aleasă (`InterfataLupta.ApasaAbilitatea`).
  - Întâmplările de pe drum au și jumătatea lor de secundă (`PanouEveniment.LaClic`), iar vestea unui pas deschide cartea abia după 0,8 secunde pe ecran.
- **Discuția ascunsă cu ochiul** revine la prima ei tastă sau la primul clic, la aceeași replică.
- **O fereastră nouă** intră cu trei rânduri: `Ferestre.Deschide(this, …)` în `OnEnable`, `Ferestre.Inchide(this)` în `OnDisable` și `if (!Ferestre.Aude(this)) return;` la începutul lui `Update`. Clicurile ei nu cer nimic (`LaMouse` întreabă singur). Când își schimbă butoanele sub mouse, spune `Ferestre.Schimbat()`.

## Butoanele pe roluri: patru feluri de benzi (24 decembrie 2026, cerut de autor; alese de Claude)

Autorul: banda albastră cu vârfuri aurii îi place, dar era pe prea multe butoane. Acum fiecare fel de bandă are rostul lui, toate din materialele interfeței Actului 1. Piesele, probele și rețeta sunt în `Surse/Revizie25dec/butoane/README.md`. Codul e în `Assets/Scripts/Interfata/Benzi.cs`: un buton nou se face cu `Benzi.Buton`.

| Pentru ce | Piesa | Unde e acum |
|---|---|---|
| nume, etichete, titluri (nu butoane) | banda albastră (`banda`), neschimbată | numele locului și al hărții, numele locurilor de pe harta sectorului, zilele convoiului, rațiile și monedele |
| o alegere din mai multe | sulul de pergament (`bandaAlegere`), cu cuvintele în Georgia groasă, în cerneala Actului 1 | opțiunile unui eveniment |
| un buton care face ceva | cureaua de piele vișinie cu capete de bronz (`bandaFapta`), cu cuvintele în Georgia groasă, crem, cu umbră | pe harta sectorului: „Pornește”, „Mergeți la pod”, „Pe ocoliș” și butoanele celor două drumuri; în tabără: „Dormiți”, apoi „La drum, în zori”; după un eveniment: „La luptă”, „Mai departe” |
| „Închide” | plăcuța de lemn a Actului 1 (`ui_hud_placuta`), cea de la „Înapoi” | cardul unui loc |

- **Sub mouse**, butoanele de pergament și de piele au o strălucire caldă pe margine (`bandaAlegereSub`, `bandaFaptaSub`; banda albastră are și ea una, `bandaSub`, nefolosită încă). Până acum codul punea o culoare peste 1, pe care o imagine de interfață n-o poate arăta, deci nu se vedea nimic. Plăcuța de lemn doar crește puțin, ca până acum: nu are o imagine pentru mouse.
- **O opțiune care nu se poate alege**: hârtia se face cenușie, iar cuvintele și motivul din paranteză rămân în cerneală întreagă, ca să se citească. Un buton de piele stins e mai închis, cu cuvintele mai șterse.
- **Butoanele mici ale inventarului** (46 înălțime) au capetele de bronz mai scurte (multiplicatorul 3,2), ca literele să rămână cât erau.
- **În `Surse/interfata.txt`**: marginile (`border=`) și cheile temei pentru cele cinci piese noi. `Tools/unity/InterfataBuilder.cs` le pune în `Tema.asset`.
- Dacă o piesă lipsește din temă, butonul cade pe banda albastră, cu scrisul auriu de până acum.
- Autorul încă nu le-a văzut în joc. Credite: 4,5 (`_teste/revizie/implementare/credite_butoane.md`).

**Benzile sunt puse în temă, iar Georgia nu se mai pierde** (24 decembrie 2026, la proba pasului 02): `InterfataBuilder` a rulat cu `Surse/interfata.txt`. Fonturile luate din sistem (`FonturiActul1.Sistem`) se fac în Play și mor la oprirea lui; acum, la Play-ul următor, se fac din nou. Până acum, al doilea Play fără recompilare arăta peste tot fontul de rezervă.

## Textele, după regula Actului 1 (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- **Regula și cuvintele**: `glosar_actul2.md`, în rădăcina proiectului. Interfața spune „tu”, povestea „eu” sau „noi”, niciodată „voi”.
- **Numerele**: `HartaSectorului.Cate(n, "zi", "zile")` scrie „1 zi”, „15 zile”, „60 de zile”; `HartaSectorului.Unitatea` dă doar cuvântul, când cifra e scrisă altfel (alt corp de literă).
- **Motivul unei alegeri stinse** stă după „·”: „(Cumpărăm merinde, 5 monede.) · n-ai destule monede”.
- **Fișa unui loc cu discuție** (moara, tabla mesagerilor, gardul cailor) spune ce face clicul („Un clic: ajuți la saci.”, din rândul `lucru=` al programului), a unui om „Un clic: stai de vorbă.” Locurile se recunosc după alegerea „Pleacă” (`PovesteaSat.ELoc`).
- **Pagina misiunilor**: un pas poate avea, sub sfatul lui Vale, și un rând al jocului (`Pas.ajutor`).

## Sfârșitul luptei și „Fugi” (făcut, 25 decembrie 2026, în tura de noapte; forma e propusă de Claude)

- **Pagina de sfârșit**: `Assets/Scripts/Interfata/PaginaLuptei.cs`, pe `ui_panou` al Actului 1, de 1,38 ori cât panoul mic. Încap șase oameni. Pe bara fiecăruia, roșul stins e viața pierdută în luptă. Merge și cu Enter sau Spațiu.
- **Ce scrie pe ea** vine din `Assets/Scripts/Lupta/RaportLupta.cs`. Lupta pune oamenii, rundele și obiectele folosite (`LuptaPeRunde.Termina`); pe drum, `Calatoria.DupaLupta` adaugă prețul, prada și unde merge butonul.
- **Panoul de jos**, la sfârșit, rămâne doar ardezia cu decorurile de la capete, fără portretul gol și fără iconițe fără cifre.
- **„Fugi”** deschide `PanouMic` (`InterfataLupta.Intreaba`); Esc sau un clic alături înseamnă „Rămâi”. Cât e deschis, tastele luptei tac.
- **Raftul de obiecte** arată ce are grupul (`Grupul.CateObiecte`). `ObiecteGrup.asset` spune doar ce e fiecare obiect și câte sunt la început; nu se mai scrie în el în joc. La o luptă de probă din F2, raftul e plin și nu ia din rucsac.
- **Numerele de deasupra oamenilor** sunt cele adevărate: câtă viață s-a dat de fapt, iar o sângerare oprită de armură scrie „−2 armură”.

## Locurile din luptă (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- **Rândul de pergament** dintre abilități și plăcuțe (`InterfataLupta.Indemnul`): „Din față nu merge niciuna: treci la mijloc.”, „Nicio țintă la îndemână.” sau, la mutare, „Alege un aliat de alături sau un loc gol. Îți ia tura.” Când cere o mutare, „Schimbă locul” strălucește. Cu mouse-ul pe unul din cele trei butoane, rândul spune ce face și cât costă.
- **Butoanele „Așteaptă”, „Schimbă locul”, „Fugi”** sunt `Benzi.Buton(Fel.Fapta)`, pe un rând (`InterfataLupta.ButonActiune`; făcut, 25 decembrie 2026, în tura de noapte; propus de Claude). Plăcile albastre `ButonAsteapta/Schimba/Fugi.png` au rămas în proiect, nefolosite.
- **`Ui.Legat(text)`** ține ultimele două cuvinte ale unui paragraf împreună și nu rupe „să-l” la cratimă. Îl folosesc panourile, întâmplările, pagina luptei, discuțiile și nota de sub monede. Un ajutor de probă care caută un text în joc găsește deci un spațiu nedespărțitor (U+00A0) înaintea ultimului cuvânt.
- **Inelele**: la mutare sunt aurii, și sub vecini, și pe locurile goale; la o lovitură rămân roșii.
- **Fișa unei abilități** are un punct alb pe pătratul în care stă omul, iar dacă nu merge, spune de unde merge („Doar de la mijloc sau din spate”).
- **Numerele inamicilor** stau pe un disc la capătul barei și pe fața din rândul turelor. Numele articulat, pentru fraze, e la `articulat=` în `Surse/luptatori.txt`.
- **Starea „Prins în somn”** nu mai e (pasul L8); iconița ei a rămas pe disc, nefolosită: `Assets/Art/Interfata/Stari/PrinsInSomn.png`.

## „Pregătirea”, înainte de luptă (făcut, 26 decembrie 2026, în tura de noapte, pasul L8; cerută de autor, forma e propusă de Claude)

- **Când**: pe câmpul de luptă, înainte de prima rundă, în orice luptă de pe drum care nu prinde grupul pe neașteptate (`LuptaPeRunde.CuAsezare`, pus de `Calatoria`). Nu apare între valurile podului, la lecția lui Roderick și în luptele de probă din F2. Cât e deschisă, inamicii așteaptă, iar runda 1 n-a început.
- **Ce face jucătorul**: mută un om din două clicuri sau trăgându-l; cine stătea acolo trece pe locul lui. Enter sau „Începe lupta” pornește lupta. Esc nu sare ecranul. Cine e tras și lăsat peste propriile picioare trece pe locul liber din spatele lui, al cărui inel îl ascunde el (`LocLa`); o tremurare a mouse-ului, sub 4% din înălțimea ecranului, nu mută pe nimeni.
- **Cât merge cineva** (`LuptaPeRunde.Muta`, și la „Schimbă locul”): pe linia lui e desenat de la primul pas ca la locul nou; de pe o linie pe alta, abia de la jumătatea drumului. Altfel se vedea o clipă în spatele celui în fața căruia încă stătea.
- **Locurile propuse** sunt cele după abilități; cine a fost mutat pornește și data viitoare de acolo (`Lupta/LocurileGrupului.cs`, în salvare). Se ține minte omul, nu grupul: cine pleacă nu blochează niciun loc.
- **Abilitățile active** se aleg din cartea mare a călătoriei (`Sat/CarteaJocului`), deschisă la „Abilități”, pe omul ales: din butonul „Abilități”, cu C sau G, cu 1–4 sau cu un clic pe o abilitate. Cel puțin una, cel mult 4. Regula e una singură, în `Lupta/AbilitatiActive.cs`, tot în salvare. Cartea se închide cu Esc, C, G, „Închide” sau un clic alături; abia atunci iau luptătorii ce s-a ales (`InterfataLupta.InchideCartea`). Pânza luptei e mai joasă decât a satului într-o fereastră mai lată de 16:9: acolo cartea e desenată puțin mai mică, ca să încapă întreagă. În lupta de pe drum e aceeași carte, doar de citit (`CarteaJocului.DoarDeCitit`): cât e deschisă, fețele și cifrele sunt cele din luptă (`InterfataLupta.CuVietileDeAcum`). Cartea mică (`PanoulGrupului`) rămâne doar în luptele de probă.
- **Ce se vede**: sub numele fiecărei coloane, câte din abilitățile celui ales merg de acolo („niciuna”, „2 din 4”, „toate”): din cele două locuri ale unei coloane merg aceleași. Un clic pe plăcuță îl duce în coloana aceea, pe linia lui. Cu mouse-ul pe o abilitate, locurile de unde merge ea. În dreapta jos, „Cine te așteaptă”: fiecare fel de inamic, cu prima propoziție a regulii de pe fișa lui; când e un singur fel, regula întreagă. La pod, titlul spune „valul 1 din 2”.
- **Măsurile**, pe pânza de 1920×1080 (`Interfata/InterfataLupta.Asezarea.cs`): tabla 560×130, la 18 de la stânga și 11 de sus; plăcuțele coloanelor 86×26, sub numele lor, la capătul din dreapta al inelelor (obiectele „Locul 1”, „Locul 3” și „Locul 5”); butoanele de 48 înălțime, în locul celor trei ale turei; foaia inamicilor 440×226, la 1305 de la stânga și 27 de jos. Macheta: `_teste/revizie/runda2/ramuri/schite/pregatirea.png`.

## Viteza luptei și rândul de sub ceas (făcut, 27 decembrie 2026, în tura de noapte, pasul 6_03; ideea e din Actul 1, forma e propusă de Claude)

- **Butonul „×1”** (`Interfata/InterfataLupta.Ritmul.cs`), de 64×60, în rama meniului, la 260 de la marginea din dreapta și 25 de sus. Un clic sau tasta V trece la viteza următoare: ×1, ×2, ×4. V se aude și în mijlocul unei lovituri, dar nu cât e deschisă cartea, o întrebare sau pagina de la sfârșit. Alegerea e în `Joc.VitezaLuptei` (`PlayerPrefs`, `optiuni.viteza_lupta`); în verificarea jocului construit e mereu 1.
- **Ce se grăbește** (`Lupta/LuptaPeRunde.Ritmul.cs`): în fiecare cadru, `Time.timeScale` e baza jocului înmulțită cu viteza aleasă. Rămâne la bază cât alege jucătorul, la „Pregătirea”, cât e deschis un panou sau cartea și după sfârșit. În meniu e 0 și nu se atinge; la ieșirea din luptă revine baza. Cine pune `Time.timeScale` într-o luptă (F2, o probă) pune baza.
- **Rândul de sub ceas**: 26 înălțime, cel mult 740 lățime, la 104 de sus. Capătul din dreapta nu trece de 72 de la mijloc, fiindcă de acolo încep barele inamicilor din spate; unul lung se întinde spre ai noștri. Ce nu încape se taie cu „...”, iar cardul de la mouse îl arată întreg, cu ultimele opt.
  - O faptă nouă se spune cu `ui.SaIntamplat("…")`. O abilitate se spune singură: ce a pierdut, ce a primit și cu ce a rămas fiecare ies din diferența dintre cum stăteau toți înainte și după (`CumStau`, `SpuneFapta`). Dacă scutul de lumină l-a orbit pe cel care a lovit („Scut și lumină”), rândul îl spune la sfârșit: „· Lupul cenușiu 1: Orbire”.
- **Fișa unui luptător** (`InterfataLupta.PuneCarteaLuptatorului`) ocolește tot ce stă sus: cadranul și plăcuța rundei (de la −132 la 172 de la mijloc, 104 în jos), butoanele (332 de la marginea din dreapta, 88 în jos) și rândul de sub ceas. Întâi coboară până aproape de capul lui; dacă tot nu încape, stă între plăcuță și „×1”, cât e locul de lat. La ai noștri de pe linia de sus n-are unde să stea, deci rândul se stinge cât e deschisă (`FasiaSubCarte`). Un buton nou acolo sus cere și cifrele astea schimbate.

## Plăcuța „Înapoi”, sub mouse (cerut de autor, 28 decembrie 2026)

Plăcuța de lemn a Actului 1 („Înapoi”, „Închide”, „De aproape”, „Pe hartă”) are acum o imagine luminată, `Resources/Actul1/ui_hud_placuta_hover.png` (`Tools/img/harta_provizii.py`), pusă de `Benzi.StralucireIntreaga` în toate locurile.

## Calendarul de sub ceas (decis de autor, 27 decembrie 2026; făcut în aceeași zi; înfățișarea e propusă de Claude)

`Interfata/CalendarulJocului.cs`, deschis de `InterfataSat.DeschideCalendarul`, oriunde e ceasul: în sate, pe hărți, pe drum.

- **Pagina** e desenul din `calendar/arta/pagina_calendar.png`; tot ce stă pe ea se măsoară în pixelii lui (`pagina_calendar.json`). O lună cu cinci săptămâni are căsuțe mai înalte decât una cu șase.
- **Zilele**: cu întâmplări, pictura mică și un romb aurit (două sau trei în aceeași zi stau alături, fiecare cu clicul ei); azi, o bucată de catifea albastră cu numărul în aur; cele care vin, doar numărul, stins.
- **Firul timpului** (`Firul`, `Popas`), din 28 decembrie 2026 pe o bandă de pergament a lui, sub calendar (autorul: pe lemn și catifea nu se citea): un popas pentru fiecare lună cu întâmplări, la distanțe egale, făcut singur din `cronologie.json`, cu poza primei ei întâmplări și cu numele ei: „acum 2000 de ani” (`an_text`, fără „vreo”), numele lunii sau, unde e pus, `popas`; la capăt, „Azi”. Popasul lunii deschise e aprins, iar numele lui e roșu. Între prolog și Actul 1 stă doar un romb mic. Pagina e la 0,605 din mărimea ei (`k_Scara`), ca să încapă banda.
- **Se umblă** din popas în popas (`m_Luni`), niciodată pe o lună goală: săgețile de pe panglică, rotița, tastele ← → (ținute apăsat, merg mai departe), Home pentru azi.
- **O lună cu o singură întâmplare** o arată mai mare și cu o lumină care respiră (`Lumineaza`); celelalte zile din prolog au doar lumina.
- **Întâmplarea mare**: săgețile, rotița și ← → merg prin toate cele 50, de la prima poartă până azi; calendarul din spate vine după ele. Esc, clicul dreapta și clicul alături închid doar ce e deasupra.
- **Anii vechi** nu au număr: titlul arată luna și, sub ea, „acum vreo 2000 de ani” (`an_text`).
- **Memoria**: pictura mare e citită când se deschide și lăsată când se trece la alta; după închidere nu rămâne nimic.

**De schimbat**: textele, zilele și pozele sunt în `calendar/` (`cronologie.json`, `luni.json`, `imagini/<id>.jpg`, 1600 × 900), apoi `Tools/img/calendar.py` (`pagina`: doar pagina, cu șanțul de catifea al firului) și, pentru poze noi, `Tools/unity/CalendarBuilder.cs`. Un eveniment nou = un rând în `cronologie.json` și poza lui. Cum au fost alese zilele scrie în `_teste/revizie/calendar/CITESTE.md`.

## Meniul nou, cartea de la „Joc nou” și filmulețele (decis de autor, 27 decembrie 2026; făcut în aceeași zi)

- **Meniul** (`MeniuPornire.cs`) are măsurile din poza autorului: șase butoane pe două coloane. „Continuă” și „Încarcă joc” sunt stinse cât nu e nicio salvare. Tablele „Încarcă joc” (`IncarcaJoc.cs`) și „Galerie” (`Galeria.cs`) stau pe aceeași tablă agățată (`TablaMeniului.cs`).
- **Galeria**: lista și titlurile sunt în `Assets/Resources/Evenimente/galerie.txt`. Ce s-a văzut se ține lângă salvări (`galerie.txt`, câte un nume pe rând); cine arată o pictură nouă cheamă `Galeria.Vazuta("nume")`. Se uită și la semnele `eveniment:` din călătoriile mai vechi.
- **Cartea** e în `Assets/Scripts/Interfata/Cronica/`:
  - `Cronica.cs`: cartea închisă din meniu, deschiderea, întoarcerea foilor, fuga, butonul „Cuprins”, tastele. Timpii sunt sus, PROVIZORII.
  - `TextulCartii.cs`: citește textele din `Assets/Resources/Cartea/ro` (și `en`). Un capitol = un fișier, în ordinea numelor; cum se scrie e în capul lui `0_carte.txt`. **Textul Actului 1 se pune în `2_actul1.txt`, sub fiecare `parte=`, fără cod.**
  - `PaginileCartii.cs`: împarte singură textul pe pagini (o parte nouă începe pe pagină nouă, afară de cazul când cea dinainte s-a terminat în prima treime) și le desenează.
  - `PozeleFoilor.cs`: fotografiază pagina, pe aceiași pixeli ca pe ecran, pentru foaia care se întoarce. De aceea nu se vede nicio trecere când o foaie pleacă sau se așază.
  - `FoaieCarte.cs` și `Assets/Resources/Cartea/Foaia.shader`: foaia îndoită, cu față, spate și lumină; `UmbraFoilor.cs`: umbra ei pe pagini. Prin hârtie nu se vede nimic, iar o foaie abia ridicată nu crește peste pagina ei.
  - `ColtulFoii.cs`: colțul ridicat sub mouse. Pagina de dedesubt nu e atinsă: peste ea stau doar colțul răsucit și bucata de pagină de sub el (cel mult 121 × 128 de unități, sub ultimul rând). `ColtTest.Film` o filmează cadru cu cadru; în afara colțului, niciun pixel nu se schimbă.
- **Piesele cărții** le face `Tools/img/cartea_cronicii.py`, din desene care există: foile tăiate din `Cartea.png`, harta Aldenorului pe două foi. Dacă se schimbă harta, se rulează din nou, apoi `MeniuBuilder.Build`.
- **Filmulețele** (`FilmeInceput.cs`): `StreamingAssets/Filme/1_lupta.mp4`, apoi `2_osaryon.mp4`; merg și puse direct în jocul construit. Cum se pun: `CITESTE.txt` de acolo. Când e măcar unul, cartoanele negre nu mai vin (`CartoaneInceput.DoarNegrul`).
- **Probe**: `_teste/revizie/unelte/unity/CronicaTest.cs` (`Film`, `Fps`, `Maimuta`, `Rotita`; `CalatoriiTest`, `FilmeTest`).

## Meniul de pornire și meniul din joc (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- **Scena „Meniu”** (`Assets/Scenes/Meniu.unity`) o face `Tools/unity/MeniuBuilder.cs`; ce se vede în ea face `Assets/Scripts/Interfata/MeniuPornire.cs`, după măsurile din `stil.css` al Actului 1. Primele două rânduri ale titlului sunt imagini; subtitlul e text, câmpul `subtitlu` al obiectului „Meniul”. Butoanele: secțiunea de mai sus.
- **Meniul din joc** e `MeniulJocului.cs`, pe tabla agățată a Actului 1 (`ui_meniu_panou`), cu măsurile din `data/aranjare/ui.json`. Opțiunile stau pe aceeași tablă; meniul de pornire le deschide singure. Esc sau clic dreapta: din opțiuni înapoi în meniu, din meniu înapoi în joc. Sub butoane scrie unde și când s-a salvat ultima oară. La plecare, călătoria se salvează pe loc; unde nu se poate, jocul spune ce se pierde.
- **La meniu se ajunge de oriunde** (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude):
  - **în luptă**, din butonul mic de lângă ochi și din Esc, când nu e aleasă nicio abilitate și cartea e închisă (`InterfataLupta.Meniu.cs`). Cât e deschis, timpul jocului e oprit (`Time.timeScale` 0), deci lupta stă și în mijlocul unei lovituri, iar interfața ei nu aude nimic. La închidere revine ritmul dinainte, și cel ales din F2. Meniul are pânza lui, peste numerele unei lovituri, mărită ca a satului: tabla se vede întreagă și într-o fereastră mai lată;
  - **la o întâmplare de pe drum și la garnizoană**, din Esc (`PanouEveniment.Update`): nu se alege și nu se sare nimic. Unde se văd, butoanele pătrate de sus răspund și la mouse, fiindcă panoul lasă clicul să treacă pe ele (`PanouEveniment.IsRaycastLocationValid`, `InterfataSat.PeButoane`);
  - **nu** peste o veste, o întrebare sau pagina de la sfârșitul luptei: acolo tastele sunt ale lor.
- **Tastele 1–4, în luptă**, aleg abilitățile, ca un clic pe căsuță (făcut, 25 decembrie 2026; propus de Claude). Cifra stă pe colțul căsuței, pe un disc ca al luptătorilor. Un „2” care a închis o întrebare nu alege și a doua abilitate.
- **`Joc.cs`** ține jocul întreg: „Joc nou”, drumul spre meniu, ieșirea și opțiunile (`PlayerPrefs`: `optiuni.sunet`, 0–10, `optiuni.ecran_complet` și `optiuni.viteza_lupta`, 1, 2 sau 4). Tasta F și butonul „Ecran complet” trec tot pe aici. În jocul construit, mărimea imaginii o alege `EcranulJocului.cs` (`Tools/README.md`, „Jocul construit”).
- **O stare nouă ținută într-un câmp static** are nevoie de o metodă cu `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` care o pune la început. „Joc nou” le cheamă pe toate; fără ea, starea ar rămâne din jocul dinainte. Mai are nevoie și de semnul ei pentru salvare: vezi „Salvarea”.
- **Iconițele „Meniu” și „Ecran complet”** erau tăiate în bucăți la import, deci se vedea o liniuță din trei și o săgeată din patru. Acum sunt imagini întregi.
- **Piesele** le aduce `Tools/img/interfata_actul1.py`: ale Actului 1, plus cele făcute pentru Actul 2 în `Surse/Revizie25dec/meniu` (masa, titlurile, două iconițe).

## Salvarea (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- **Toată starea jocului stă în câmpuri statice**, iar fiecare spune ce se face cu el: `[Salvat]` (intră în salvare) sau `[Uitat("de ce")]` (`Assets/Scripts/Salvare/Salvat.cs`). Atât trebuie pentru o stare nouă: `StareaJocului.cs` adună câmpurile cu `[Salvat]` și le pune la loc. Știe numere, texte, enum-uri, tupluri, liste, mulțimi, dicționare, clasele simple ale jocului și, după nume, fișele luptătorilor și abilitățile.
- **Se salvează singură**, doar în momente liniștite: după gândurile de la trezire, după o discuție care a schimbat ceva, după orice somn sau așteptare, la plecare și la sosire, în zorii unei tabere sau ai unei lupte de noapte, după o înfrângere, la căderea podului și la ieșirea din joc, dacă grupul stă pe loc (`Salvare.SePoate`). Niciodată în luptă, în mijlocul unei discuții, pe drum sau cu o întrebare deschisă. Cine încheie un moment liniștit cheamă `Salvare.Acum("de ce")`; dacă mai e ceva de terminat, `Salvare.Cere` și, la sfârșit, `Salvare.DacaSACerut`. Un ecran nou care acoperă harta trebuie să facă `SePoate` fals cât e deschis. O salvare ține cam 3 milisecunde, iar aceeași clipă nu se scrie de două ori.
- **„Continuă”** pune toată starea la început, apoi pe cea din fișier, apoi deschide scena satului în vederea și la ora salvate. Un drum început se reia pe harta sectorului, din zorii ultimei tabere.
- **O luptă de probă din F2** închide satul, deci salvează întâi călătoria (`PanouTest.PornesteLupta`, dacă `SePoate`). „Înapoi la călătorie”, în capul panoului, se vede doar într-o astfel de luptă și o reia ca „Continuă” (`PanouTest.LaCalatorie`).
- **Un câmp fără semn** se vede la începutul fiecărui Play din Editor, ca avertisment în consolă.
- **Fișierul** e JSON simplu, cu versiunea sus: `calatorie_0001.json`, `calatorie_0002.json`…, în folderul `salvari` din `Application.persistentDataPath`. Se păstrează ultimele trei **ale fiecărei călătorii** (din 27 decembrie 2026): câmpul `calatorie` spune a cui e. Fișierele mai vechi nu-l au; acolo o călătorie nouă se cunoaște după ceasul care dă înapoi (`Salvare.AleCui`). Se scrie alături și abia apoi își ia numele, deci o cădere nu lasă un fișier pe jumătate. Unul stricat sau dintr-o versiune mai nouă e sărit, iar jocul îl ia pe cel dinainte.
- **Un câmp redenumit sau mutat** își ține numele vechi în fișier: `[Salvat("Clasa.numeleVechi")]`. Dacă se schimbă înțelesul unei valori, se adaugă un pas în `Salvare.k_Pasi`; versiunea crește singură.
- **Trei foldere, unul lângă altul**: `salvari` e călătoria jucătorului, din jocul construit, și nimic din Editor nu scrie în el; `salvari_editor` e călătoria unui Play pornit din scena „Meniu” (meniurile scriu „din Editor”); `salvari_proba` e al probelor: un Play pornit direct din altă scenă, `ProbaAscunsa` și ajutoarele de probă (meniurile scriu „de probă”).
- **Numele companiei și al jocului** din Player Settings fac parte din calea folderului: dacă se schimbă, salvările de dinainte nu se mai găsesc.

## Ținta și tura inamicului (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- **`Assets/Scripts/Lupta/Socoteala.cs`** ține socoteala luptei: șansa, criticul, dauna, vindecarea și cine primește lovitura. O folosesc și zarul (`LuptaPeRunde`), și cifrele de pe ecran. O regulă nouă de daună sau de precizie se scrie doar acolo.
- **Vremea** se scade în `InLupta.PrecizieAcum`, `PrecizieCu` și `VitezaAcum`. Pe ecran se arată acestea, nu `Precizie` și `Viteza`.
- **`InterfataLupta.Prognoza.cs`** desenează pergamentul de lângă țintă, etichetele mici de lângă ceilalți loviți, lovitura inamicului din panou, cifrele de la capătul barelor și vârful de aur de deasupra celui la rând. Pergamentul e bucata din mijloc a imaginii `tema.explicatie`, cu margine maro. Imagini noi nu sunt.
- **Ordinea stărilor** e lista `k_Ordine` din `Socoteala`; o stare nouă se trece și acolo. Pe bară încap trei (`k_Stari`), apoi „+N”, care le explică pe restul sub mouse.
- **Culorile textelor** de pe cardurile închise se înlocuiesc pe pergament cu unele mai închise (`PePergament`).

## Stările, în două forme (făcut, 25 decembrie 2026, în tura de noapte; cele două forme sunt acceptate de autor, restul e propus de Claude)

- **Pătrat, cu cifra lui**: ce ține un timp. La o rană, cifra e câtă viață ia la tura lui; la restul, câte runde mai ține (`Socoteala.Cifra`). **Medalion rotund, fără cifră**: un semn, care se consumă când își face treaba, ca Scutul de lumină și Pânda (`Socoteala.Semn`). Le desenează `InterfataLupta.PuneStarea`.
- **Garda n-are pătrat**: e armură, deci se vede în cifra armurii de la capătul barei, cu auriu („4+6”: 4 ale lui, 6 din gardă).
- **Pavăza** are iconița ei, `Stari/Pavaza.png`, desenată din cod (`Tools/img/iconite_stari.py`), nu mai împarte scutul cu Garda.
- **La o abilitate cu un pas înainte** (Străpungerea), fișa spune cine ajunge unde: „Apoi trece în față, iar Vale la mijloc”.

## Inamicii: regula fiecăruia (făcut, 25 decembrie 2026, în tura de noapte; câte două abilități de fiecare orc sunt cerute de autor, regulile, textele și cifrele sunt propuse de Claude, PROVIZORII)

- **Ce alege și pe cine lovește** fiecare fel e în `Assets/Scripts/Lupta/RegulaInamic.cs`, după numele din fișă, fără zar. Textul de pe fișa lui e la `regula=`, în `Surse/luptatori.txt`: când se schimbă una, se schimbă și cealaltă. Un inamic fără regulă lovește la întâmplare, ca înainte.
- **Ce ține minte de la o tură la alta** stă pe `InLupta` (`ranitDe`, `racnit`, `ochit`, `zimtatUltima`, `prinArmura`).
- **Ce se vede înainte de tura lui** e în `InterfataLupta.Pregatite.cs`: tăblița cu toporul de peste cel ochit și, cu mouse-ul pe un orc, linia „Ranchiună” până la cel care l-a rănit ultimul. Fișa inamicului e mai lată și spune regula, daunele și criticul lui.
- **Ultimul lup, rănit, fuge**: lupta e câștigată, dar blana pleacă odată cu el (`Prada.Fara`).
- **O lovitură pregătită** (Zdrobirea, Năvala) e starea `Efect.Pregatit`, pusă de regula lui, nu de o abilitate. Vine la tura lui următoare, peste cei găsiți atunci acolo (`ReguliLupta.Amenintati`). Până atunci are medalionul deasupra capului, inele roșii sub cei pe care i-ar lovi și, la mistreț, linia aprinsă pe pământ.
- **Amețeala o amână, Orbirea o strică.** După una stricată, niciuna din ele nu mai prinde până lovește (`InLupta.stricata`).
- **Prima din joc** se explică pe panoul mic, o singură dată (`Calatoria.PrimaPregatire`, semnul poveștii `vazut_lovitura_pregatita`). În luptele de probă din F2, nu.
- **Unde stă medalionul**: deasupra capului lui; când chiar în spatele lui stă altul (`InFataCuiva`), jos, la capătul din dreapta al barei lui, altfel ar părea al celui din spate. La fel vârful auriu al celui la rând (la capătul din stânga al barei) și fâșia „Ochit: …” (sub bară; într-o fereastră mai lată de 16:9 panoul nu lasă loc acolo, deci stă pe gambele lui).
- **Inelele de pe pământ nu primesc noaptea** (`Neluminat`): spun pe cine poți apăsa. Sub cei amenințați, inelul are și o lumină roșie în el; tăria ei e în `PunePregatite`.
- **Fișa de sub mouse se rescrie singură** când cel de sub mouse se schimbă fără să fie lovit (ridică ciocanul, își pierde tura): `CarteaDinNou`, în `InterfataLupta.Pregatite.cs`.
- **La „Schimbă locul”**, din două locuri goale unul în spatele celuilalt, clicul merge la inelul mai apropiat de mouse (`LocGolLa`). Înainte mergea mereu la cel din față, deci cine voia să iasă de pe linia aprinsă rămânea pe ea.
- **Panoul mic din luptă** stă pe o parte (`PanouMic.InLupta`): în stânga de obicei, în dreapta când vorbește despre ai noștri. Barele de sub el se ascund (`SubPanou`).
- **Un inamic doborât** se vede o clipă în desenul lui „căzut”, dacă are unul (`LuptaPeRunde.ZaceSiSeStinge`), apoi se stinge. Desenele „căzut” ale inamicilor sunt făcute cu fața spre stânga și nu se mai întorc în oglindă.

## Ce vine de pe drum, rana grea și vremea, în luptă (făcut, 26 decembrie 2026, în tura de noapte; propus de Claude; rana grea e acceptată de autor)

- **Fâșia de pergament** de pe marginea panoului (`InterfataLupta.DePeDrum.cs`): ce aduce cel arătat de pe drum și din tabără, cu nume și cifră, toată lupta. Mouse-ul pe ea spune de unde vine fiecare. Ce e pe ea se pune cu `InLupta.PuneDePeDrum`, câte unul de fiecare fel (`FelDrum`). Când sunt trei sau patru, scrie doar prima cifră a fiecăruia.
- **Cifrele din panou** sunt cele cu care luptă acum; cele schimbate față de fișa lui sunt verzi (mai mari) sau roșii (mai mici): `Cifra`, în același fișier.
- **Rana grea** se vede pe fața de sus, pe pagina de după luptă, pe panoul podului și în tabără. Iconița e `Stari/RanaGrea.png`, desenată din cod (`Tools/img/iconite_stari.py`); `TemaInterfata.RanaGrea` ia pansamentul dacă lipsește. Regula e în `Surse/Tabara/README.md`.
- **Pagina de după luptă**: când vorbele cuiva nu încap pe un rând, stau pe două (ce a pierdut, apoi cu ce rămâne). Cu șase oameni, pradă și note deodată, rândurile se strâng ca butonul să rămână în ramă.
- **Vremea** ia din loviturile de la distanță: `EfectVreme.Precizie(vreme, deDeparte)`. Precizia unei abilități se cere cu `InLupta.PrecizieCu(abilitatea)`; `PrecizieAcum` e cea de aproape.
- **Cardul lucrului pe care sare mouse-ul de pe un om** (fâșia, un obiect, semnul vremii) rămâne: `MouseLa` nu mai închide ce tocmai s-a deschis.
- **Cardul cuiva ridicat de jos** stă iar deasupra capului lui (`PuneCarteaLuptatorului`): cât zace, înălțimea se măsoară de fiecare dată. Înainte rămânea pe pieptul lui până la sfârșitul luptei și acoperea „Rană grea”.
- **Semnul vremii, noaptea**: `vremeSeninNoapte`, luna din `Obosit.png` (`Tools/img/iconite_actul2.py luna`).
- **Torțele din pământ** se așază între coloane când se întind taberele (`AsezareLupta.Intinde`).

## Semnele și pasul de acum (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- **`Assets/Scripts/Sat/SemneMisiuni.cs`** desenează „!” și „?”. Semnul se socotește din pasul principal (`Misiunile`, în `ListaMisiuni.cs`), din `meniuri.semn` și din efectele `misiune=` și `semn=` ale discuțiilor. O misiune nouă în `discutii.txt` își primește semnul singură.
- **Pe hărți**, semnul stă pe intrarea vederii în care e omul la ora aceea (`PersonajSat.AiciLa`). Pe harta sectorului și pe a Aldenorului nu sunt semne. Marginile de la începutul fișierului (`k_SusMin`, `k_StangaMin`, `k_DreaptaMin`) îl țin departe de plăcuțe.
- **`Assets/Scripts/Sat/NotaPasului.cs`** e pergamentul de sub portrete: foaia din inventarul Actului 1 și scrisul cărții (Caveat). Textul vine din `Surse/Baum/misiuni_baum.txt`; acolo se schimbă. Rândurile și le rupe singur (`Randuri`): cât mai puține, fără un cuvânt mic („la”, „cu”, „o”) la capăt, fără un număr despărțit de ce urmează și, pe cât se poate, fără un nume tăiat în două.
- **Plăcuțele** (`BaraGrupului`): lemnele lângă monede; „(+N de făcut)” vine din `Ratia.CateSePot`; cifra e roșie doar pe drum. Un clic pe oricare dintre cele trei deschide inventarul.
- **Panoul evenimentului** (`PanouEveniment`): imaginea e `Assets/Resources/Evenimente/<id>.png`. Fără ea, panoul arată ca înainte. Costurile le scrie `Calatoria.Costuri` din efectele opțiunii, deci nu se mai scriu în text.

## Satul răspunde la mouse (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- **Oamenii** cu care se poate vorbi (rândul `vorbeste=`) au un contur pe forma lor, slab tot timpul și aprins sub mouse, și se apasă pe formă (`TintaSat.cs`). Noaptea și pe ploaie e mai slab, fiindcă imaginea e mai întunecată; în ceață e de o dată și jumătate mai tare, fiindcă ceața stă în fața omului. În camere, vremea nu-l schimbă. Conturul e `<id>_contur.png`, făcut de `Tools/img/contur_oameni.py`; la o vedere nouă îl face singur `sat_imagini.py`.
- **Cardul** (`InterfataSat.Fisa.cs`) stă lângă ce e sub mouse, niciodată peste. La un loc: cât faci până acolo și la ce oră ajungi, apoi ce e acolo la ora aceea, nu acum: fețele oamenilor (`FataOm.cs`), până când stau, ce vând, ce e de lucru. „Nimeni acum.” se scrie doar unde nu e nimeni nici acum; dacă omul pleacă până ajungi: „Când ajungi, nu mai e nimeni.” La un om: cine e, până când e aici, ce face clicul. O cameră goală spune unde e omul ei (`NimeniAici.cs`).
- **Vârful mănușii** se aprinde doar unde un clic ar face ceva. O piesă a interfeței al cărei clic nu face mereu ceva (o abilitate care nu se poate folosi, fundalul unei discuții cu răspunsuri) spune singură când: `LaMouse.poate`.
- **Cine e unde** se socotește într-un singur loc, `CineEUnde.cs`: din orele oamenilor puși în vederi și din rândurile din `Surse/Baum/program.txt`: `p=` (ce face omul acolo), `cine=` (cine e și unde îi e fața), `lucru=` (ce e de făcut la un lucru). Prețurile și orele de lucru se iau din discuții, nu se scriu a doua oară.
- **Discuția** (`DialogSat.Lista.cs`): răspunsurile care nu încap se derulează lângă bara subțire a Actului 1; ieșirea („La revedere.”, „Pleacă”) stă sub ele, mereu la vedere. O întrebare la care omul a răspuns deja e stinsă, iar la lucru și pe bancă scrie până când ține. Plăcuța de pe rama casetei (`DialogSat.Placuta.cs`) apare când o alegere costă monede sau ore.
- **„Dormi”** (`InterfataSat.Dormi.cs`): pe butoane, doar cât; dedesubt, pentru cel de sub mouse, ziua și ora trezirii și inima cu cât reface celui mai rănit din grup (stinsă, cu +0, când nu lipsește nimic).
- **Ce face Vale, pictat pe tot ecranul** (`Sat/ImagineaFaptei.cs`; autorul, 27 decembrie 2026): somnul, apa, pâinea, câmpul, vacile, moara. Orele trec pe cadran, care rămâne singur peste ea (`SemneleZilei.CeasulPe`); ce a adus stă jos, pe plăcuță; un clic grăbește. Pozele sunt cele din Actul 1, puse de `Tools/img/fapte.py` în `Assets/Resources/Fapte`, apoi `CalendarBuilder.Build`; se citesc la cerere și se lasă după. Într-o discuție le cheamă efectul `imagine=<nume>` (`DialogSat.Fapta`), iar la un lucru din casă, `@apa` și `@paine` (`InterfataSat.Fapte.cs`).
- **Mesajele scurte** (`InterfataSat.Mesaj.cs`): un rând jos, pe mijloc (pe drum, deasupra benzii), vreo 3 secunde; clicul, Esc, o fereastră deschisă sau alt loc îl sting. Cardul de lângă mouse (`InterfataSat.Fisa.cs`) a rămas doar pentru ce se vede pe hartă și pe banda drumului și pleacă la aceleași lucruri, oricine l-ar fi pus.
- **Straturile**: ce trebuie să acopere harta se pune după locul ei (`TaberaNoptii.Arata(ui, m_Strat)`), nu după un număr. „Arată pe hartă” din carte pune un strat sub hartă, iar tabăra, pusă „a doua de jos”, ajungea sub numele și drumul hărții.
- **Rândul de sus** e pe plăcuțele de pergament ale Actului 1 (`Pergament.cs`). Sub cadran (`CeasZiNoapte.Ora.cs`), lângă ora de acum apare cea la care duce ce e sub mouse, iar la sosire urcă „+15 minute”. Cardul ceasului se scrie din nou la fiecare minut, cât stă mouse-ul pe el (`SemneleZilei.TineFisa`): pe drum, orele trec sub el.
- **„Ziua de azi”** și așteptatul au ieșit (autorul, 27 decembrie 2026). Clicul pe ceas deschide calendarul (mai jos); nu cât se mișcă orele.
- **Tot satul deodată** (`PrivireAnsamblu.cs`): cât ții apăsat Tab sau după un clic pe numele locului. Plăcuțele își caută singure locul, deci o clădire sau un om nou apar fără nimic în plus. Un loc fără oameni e stins și spune cine vine și când; ce e de făcut la un lucru vine din rândul lui `lucru=`.

## Inventarul și magazinul, „Grupul în picioare” (făcut, 25 decembrie 2026, în tura de noapte; cerut de autor, înfățișarea aleasă de el: ideea D din `inventar_idei`)

- **Ecranul** (`InventarulGrupului.cs`, tasta I): grupul stă în picioare în fața locului unde e, estompat; cel ales e un pas în față, în lumină, cu cele cinci locuri ale lui și cu abilitățile active (`EchipamentulGrupului.cs`; desenul, în `.Scena.cs`). Un clic pe om sau tastele 1–6 îl aleg. O piesă se trage pe omul întreg și își știe locul. Fereastra „Echipamentul” nu mai e: ce o deschidea deschide ecranul ăsta, la omul acela.
- **Aceeași tavă, cu altceva pe scândură** (`CufarulSat.cs`): cufărul din camera lui Vale, magazinul și „De luat”.
- **Magazinul**: alegerea dintr-o discuție cu efectul `magazin` deschide marfa omului. Lucrurile și prețurile sunt rânduri `marfa=` lângă discuția lui (`Surse/Baum/dialoguri.txt`, `Surse/Satuc/discutii.txt`). După o schimbare, construiește din nou satul; un nume greșit oprește construirea. Vânzătorul e portretul lui din discuție; cine n-are portret are marfa la mijloc. Un portret tăiat într-o parte (Agnes; Vale, la „De luat”) stă lipit de marginea ecranului, oricât de lat e. Până la patru lucruri stau mari, pe scândură; de la cinci, pe două rânduri; peste opt, rândurile se schimbă cu rotița.
- **„De luat”**: ce nu încape (`Rucsacul.Primeste`) așteaptă în `Rucsacul.DeLuat` și se deschide singur, pe scândură, când nu mai e nimic deschis. Ce scoți din rucsac ca să faci loc stă tot acolo. La închidere se întreabă o dată, doar de ce n-ai zis deja „Lasă-l”; în camera lui Vale, ce rămâne merge în cufăr.
- **Obiectele de poveste**: semnul de pânză le pune în locul grupului. Fiecare e un rând în `ObiectePoveste.cs`, cu semnul poveștii care spune că e la grup, deci nu se pierde și nu se salvează separat. Pozele (`Assets/Resources/Poveste`) le face `Tools/img/obiecte_poveste.py`; scrisoarea și steagul sunt pictate din nou, mai mari (`poveste/README.md`).
- **Șeile** sunt în `Seile.cs`: numele și lacătul lor, deasupra locurilor din rucsac.

Piesele lor:
- **`Assets/Scripts/Sat/Tava.cs`** desenează rama: scândura, tava de piele, titlurile, căsuțele, butoanele, cardul de sub mouse și lucrul tras (`.Piese.cs`). Măsurile sunt cele din `inventar_idei/D/deseneaza.py`, pe o scenă de 1920 × 1080 prinsă de josul ecranului; tava și scândura merg până la margini. O fereastră nouă în același stil pornește de aici.
- **`FoileRucsacului.cs`** pune lucrurile: în tavă, rucsacul, „Nepurtate” și rațiile; deasupra, cufărul (`.Cufar.cs`), marfa (`.Marfa.cs`), ce așteaptă (`.Asteapta.cs`) sau obiectele de poveste (`.Poveste.cs`). `.Cutia.cs` e stânga tăvii: lucrul ales, ce se schimbă, fapta lui (singurul buton aprins) și întrebările.
- **Mouse-ul** face același lucru peste tot: clic alege, dublu clic face fapta obișnuită a locului, tras mută, clic dreapta lasă. Ce pierde ceva întreabă întâi, tot în stânga tăvii, cu restul ecranului întunecat. O piesă de echipament se aruncă doar de la cufăr.
- **Imaginile** (`Assets/Resources/Inventar`) le face `Tools/img/inventar_piese.py` din `inventar_idei/D/piese`; tot el scrie `inventar.txt`, de aici, pentru `InterfataBuilder`. Desenul amesteca în sRGB, iar jocul amestecă în spațiu liniar, deci umbrele și luminile trec printr-o curbă, iar opacitățile din cod merg cu ea.
- **`vazut.txt`** spune ce se vede din fiecare imagine, fără marginile goale. Imaginea e recunoscută după nume și după formă, deci mărimea la care o importă Unity nu contează.
- **Un obiect nou, un vânzător nou, un om nou în grup**: rulezi din nou scriptul și îi face umbra, lumina și conturul. Fără el, lucrul are o umbră simplă, iar omul e arătat cu desenul lui din luptă.
- **Fundalul** (`InterfataSat.Prinde`): în cadrul copiat interfața se ascunde, deci în spatele ferestrelor se vede doar locul. Cadrul acela se vede și el o clipă, așa că are deja un voal (`k_VoalLoc`), ca să nu clipească. Interfața se ascunde cu opacitatea 0,0001, nu 0: la 0, Unity nu mai desenează deloc pânza, deci nici voalul, nici tabăra de noapte. Pe un ecran mai lat sau mai înalt decât 16:9, din sat și din harta sectorului rămâne doar imaginea, fără benzile negre de lângă ea (`LoculDinCopie`). `FundalEstompat.Estompat(n)` dă aceeași poză estompată mai mult sau mai puțin.
- **Cardul bleumarin de sub mouse** (`InterfataSat.Fisa`) se stinge pe loc când se deschide o fereastră, ca să nu rămână o clipă peste ea. Când mouse-ul trece de pe un loc din sat direct pe un buton, rămâne cardul butonului (`m_FisaSus`). Și pe el, și pe cardul tăvii, ultimele două cuvinte stau împreună (`Ui.Legat`).
- **Dulapul și înfățișarea bleumarin** nu mai sunt.
- **Lucrul ales e o căsuță**, nu tot felul: `Rucsacul.Arunca`, `InCufar` și `DinCufar` mută cât scrie în `Lucru.cate` și întorc câte au mers.
- **Rația** se face cu ce ai ales; ce lipsește completează jocul, din ce ai mai mult (`Ratia.Propune`). Dacă nu încape, așteaptă la „De luat”.
- **Armura e un singur număr**: `Grupul.Membru.ArmuraMax` (a lui, cu nivelul, plus piesele purtate). Îl folosesc ferestrele, cartea și lupta de pe drum. O piesă scoasă și pusă la loc nu repară armura (`SchimbaArmura`).
- **Locurile goale** au desenele Actului 1 (`ui_slot_*`), aduse de `Tools/img/interfata_actul1.py`. Fiecare are arma lui, cu numele, desenul și rândul ei: un singur tabel, `Echipamentul.ArmaLui`; desenele, în `Surse/Arme/README.md`. Cine nu e în tabel (Kaia) are desenul locului, luminat, și numele „Arma”.

## Misiunile din date și filele scrise de mână (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- **Misiunile** stau în `Surse/Baum/misiuni_baum.txt` și `Surse/Satuc/misiuni.txt`. `SatBuilder` le scrie în `Assets/Resources/Misiuni.asset`, iar `ListaMisiuni.cs` (`Misiunile`) spune ce e început, bifat și de făcut, la fel în sat și pe drumul de aproape. După o schimbare în text, construiește din nou satul.
- **Un pas bifat rămâne bifat** (semnul `pas:<misiune>/<pas>`). La „Drumul”, un pas făcut îi bifează și pe cei de dinainte. O misiune încheiată își păstrează cuvintele (semnul `scris:...`), chiar dacă grupul se schimbă după aceea.
- **Pagina Misiuni**: „În lucru” are „Drumul”, cu rombul de aur, și „Pe lângă drum”. În dreapta, deasupra titlului, scrie ce fel de misiune e. O pagină lungă se scrie puțin mai mic, ca să încapă; abia apoi se derulează.
- **Sub portrete** stă pasul misiunii urmărite, doar dacă o cere jucătorul: în carte, rombul din stânga ei (`Misiunile.Urmareste`; în salvare, `Misiunile.s_Urmarita`). Cartea se deschide la ce e nou, altfel la misiunea urmărită, altfel la „Drumul”.
- **Grupul, Abilitățile și Jurnalul** au același scris: Dancing Script la titluri, Caveat la rest.
- **În salvare** intră toate: bifele și cuvintele păstrate sunt semne, iar misiunea prinsă (`Misiunile.s_Prinsa`) e un câmp `[Salvat]`.

## Cartea lui Vale (făcut, 26 decembrie 2026, în tura de noapte; propus de Claude)

- **Ce e nou** are un romb mic, aprins, pe un disc închis (`SemnNou.cs`): pe butonul cărții, pe filă, apoi pe rând, pe față sau pe abilitate, până când pagina lui a fost deschisă sau s-a plecat de la fila lui (`Noutati.Rasfoita`). `Noutati.cs` socotește singur ce e nou, din starea jocului, și ține minte ce s-a văzut (`[Salvat]`); după o noutate, cartea se deschide la ea. Zilele jurnalului nu sunt noutăți: pe drum ar fi una în fiecare zi, iar jurnalul se deschide oricum la ultima pagină. O salvare mai veche se deschide citită toată. Ce s-a citit intră în salvare, dar nu cere una: la ieșire nu se spune că s-a pierdut ceva.
- **Ce e nou în carte** se vede doar pe butonul ei, care se luminează lin (`LuminaCartii.cs`): misiunile, până sunt văzute la „Misiuni”; restul, până se deschide cartea.
- **„Arată pe hartă ›”** (`LoculMisiunii.cs`), pe pagina unei misiuni: locul pasului de acum, luminat pe harta satului sau a sectorului, cu cine e acolo și până când. Îl găsește singur: după oamenii pasului (`cine=`), după discuția care pune semnul lui sau, pe harta sectorului, după `ajuns_<loc>`. Esc, C și butonul cărții se întorc la aceeași pagină; orice altă fereastră deschisă peste ea (inventarul, meniul, ziua de azi) se deschide peste locul de unde s-a plecat. Peste un panou de eveniment nu apare: acolo nu e nicio hartă de arătat. Până se mișcă mouse-ul, harta nu răspunde la ce s-a nimerit sub el: s-ar vedea două locuri aprinse. La un drum cu plăcuță, lumina stă în spatele plăcuței (`Forme.pata`), nu ca un inel.
- **Pagina omului** (`CarteaJocului.Omul.cs`): în stânga, cine e, până unde merge, încrederea și ce scrie Vale despre el (tabelul `k_Oameni`, PROVIZORIU; până la prima discuție cu el, `k_Inainte`, ca pagina să nu spună ce se află abia acolo); în dreapta, fața mare, cifrele și starea lui de acum. Cine nu e în tabel are descrierea din fișa lui de luptător.
- **Fața mare e desenată în cerneală pe pagină** (`PortretInCerneala.cs`), din portretul pictat, prima dată când e nevoie de ea: un om nou nu cere nicio imagine în plus. Tonul, linia, hașura și marginile stinse se schimbă în `Deseneaza`.
- **Abilitățile** (`CarteaJocului.Abilitati.cs`): alegi în stânga, citești în dreapta, cu cifrele omului aceluia. Un clic o face activă sau o scoate (al doilea dintr-un dublu clic nu face nimic). După ce cineva învață o abilitate, pagina se deschide la ea. Regula (cel mult patru, cel puțin una) stă într-un singur loc, `Lupta/AbilitatiActive.cs`, pentru carte și pentru luptă. Pagina arată la fel la toți. Cât omul are cel mult patru, stau pe un singur rând mare, iar cea lăsată deoparte e stinsă pe jumătate; de la a cincea, sus stau cele patru locuri active, iar dedesubt toate (`m_UnRand`). La lecția unchiului, Vale le are pe toate din fișa lui, orice ar fi lăsat deoparte pentru drum.
- **Ce înseamnă** o cifră, un cuvânt sau pătrățelele se scrie la piciorul paginii, cât e mouse-ul pe ele: nicio fereastră peste carte.
- **Jurnalul** (`CarteaJocului.Jurnal.cs`): prima pagină spune ce a fost până aici (`k_PanaAici`, PROVIZORIU), cu Baum desenat; apoi fiecare etapă, cu titlul, drumul cu câte un cort de noapte, zilele și ora pe margine. Etapele le ține `Etapa.cs` (`Capitole`), cu tot cu pagina lor, care se citește din nou în carte. Un drum scurt, care n-a avut pagină, nu e o etapă. Un rând scris cu `rau: true` (`JurnalulDrumului.Scrie`) e cu roșu-maroniu.
- **Răsfoitul** (`CarteaJocului.Foaia.cs`): săgețile de pe margini și cele de pe tastatură duc la omul, misiunea sau paginile următoare; 1–4 sunt filele, iar rândul de sub carte le spune. Foaia se întoarce în jumătate de secundă (`k_Foaie`) la alt om și la alte pagini de jurnal; la altă filă și la altă misiune, nu. Sunetul foii, când vin sunetele, are un singur loc: `Intoarce`.
- **Rândurile** se leagă cu `Pergament.Legat`: niciun cuvânt singur pe ultimul rând, iar un număr stă lângă ce numără („5 monede”).
- **Jocul construit** se uită singur și la carte (`ProbaAscunsa.EcranulCartii`): locul pasului pe hartă, pagina lui Vale cu fața în cerneală, Garda lăsată deoparte și luată înapoi, jurnalul. Cine schimbă „Arată pe hartă”, „din 4 active” sau „Până aici” le schimbă și acolo.
- **Fața desenată prima dată** ține un cadru de vreo 90 ms; ale celorlalți se fac una câte una, cât se citește pagina.
- **„Echipament”** e un buton sub carte, lângă „Închide”, doar pe fila Grup; cele două stau împreună pe mijlocul cărții, iar pe celelalte file „Închide” stă singur acolo.

## Scrisul pe pergament (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude)

- **Literele închise pe fond deschis** se scriu cu `Pergament.Scrie` sau trec prin `Ui.Cerneala(text, cât)`: ies puțin mai groase. Proiectul amestecă în spațiu liniar, iar acolo literele subțiri și închise se văd mai palide decât în desen (ca voalurile din `FonturiActul1.Voal`, invers).
- **Cât**: 0,16 la Georgia obișnuită și cursivă, 0,06 la cea groasă, 0,1 la scrisul de mână și în panourile mici. Mai mult începe să arate ca o literă groasă.
- **La capăt de rând**, un număr sau „o” rămâne lângă cuvântul lui („10 nopți”, „o noapte”): `Pergament.Legat`, folosit și de panourile mici.

## Finisajele ecranelor (făcut, 26 decembrie 2026, în tura de noapte; propus de Claude)

Ce au văzut șapte cititori pe toate ecranele (`_teste/revizie/implementare/FINISAJE.md`, „Pasul 5_01”).

- **Zeroul se scrie în cuvinte**: „Nicio rație”, „Nicio monedă”. În Georgia, 0 e mic și rotund și se citea „o rații”.
- **Stările de sub fețe** (`Medalion.StariPeDisc`) stau fiecare pe un disc închis cu inel auriu, la mijloc sub față. Doar în bara de sus, peste picturi; în carte rămân direct pe pergament.
- **Pâinea are mereu semnul ei** (`FoileRucsacului.CuSemn`): furculița, dacă e merinde, săbiile, dacă e pentru luptă. Sub mouse scrie ce face lucrul („În luptă: dă 12 viață înapoi.”), iar negustorul spune că nu cumpără coiful.
- **Caseta din stânga tăvii**: la arme, întâi fraza, apoi cele trei cifre, luminoase; la obiectele de poveste, numele stă deasupra lucrului, iar fraza doar în tavă.
- **Caseta de discuție** (`DialogSat.Arata`) strânge răspunsurile de la patru în sus, ca rama să rămână sub buze.
- **Panourile mici**: vorbele stau la mijlocul butonului, cu cifra tastei la margine (`PanouMic.CuTasta`).
- **Semnul „!”** are lumina strânsă pe literă, ca în Actul 1. Cu Tab ținut, plăcuțele locurilor goale sunt mai deschise, ca să se citească.
- **Sub o pictură cât ecranul e negru** (`PanouEveniment.Imaginea`). Comprimată (BC7), pictura nu e opacă peste tot: cam 40% din ea are opacitatea 254 din 255. Noaptea, plăcuțele luminoase de sub ea se vedeau ca niște pătrățele în cerul întunecat. Orice pictură nouă pusă peste interfață are nevoie de același fond.
- **Peste un loc** apar doar fețele celor de acolo (`FeteleLocului.cs`), ferite de interfață, de semne și de locul însuși. **Numele unui om sau al unui lucru** (`InterfataSat.LangaTinta`) stă lângă el, unde nu acoperă nimic.

A doua citire a ecranelor, tot pe 26 decembrie (`_teste/revizie/implementare/FINISAJE2.md`):

- **Ce primești într-o discuție** (`DialogSat.SpunePrimite`) se ridică între cei doi, ca în Actul 1: cifra mare, aurie (roșie la ce dai), cu desenul lucrului după ea, toate pe un rând. În cuvinte rămân doar cele fără desen: cine vine, harta, orele.
- **Negustorul** (`FoileRucsacului.Marfa`) spune câtă mâncare și câtă băutură mai trebuie, cât grupul se pregătește în Baum. Ce cumpără scrie doar când ai așa ceva.
- **În luptă**, fâșia de peste obiecte apare doar când e ceva de spus: pentru cine sunt, când în panou e altul decât cel la rând, sau că unul s-a folosit deja. Regula e pe cardul fiecărui obiect. Cât ar lovi un inamic stă pe pieptul celui lovit (`PePiept`).
- **Fișa unui inamic** arată întâi regula lui; descrierea doar când n-are regulă. Pe „Pregătirea”, când e un singur fel, regula e doar pe foaia din dreapta.
- **La o întâmplare**, când n-ai destul, prețul rămâne și spune cât ai: „−5 monede (ai 2)”.
- **În cuvinte și pe roșu**, în carte: „Fără nicio lovitură, Vale nu poate răni pe nimeni.”, când toate loviturile lui sunt lăsate deoparte.

Lista autorului, 27 decembrie 2026 (ce s-a schimbat e în `jocul_nou.md`, la „Interfața Actului 2”):

- **Replicile trecute** (`DialogSat.Trecute.cs`): fiecare replică ținută minte cu tot ce era pe ecran (`Clipa`) se desenează din nou, cu `Deseneaza`, fără să se petreacă nimic; rotița în sus merge câte una înapoi, rotița în jos, clicul, Spațiu sau Enter câte una înainte, Esc și clicul dreapta întorc dintr-odată exact unde erai. Butonul de deasupra ochiului se vede doar dacă ultima atingere a fost cu degetul.
- **Ceața drumurilor** e desenată la 0.6 din cât scrie în `*_vreme.txt` (`MomentulZilei.k_CeataPeDrum`); a satului, cât scrie în `Surse/Baum/vreme.txt`.
- Probele: `_teste/revizie/unelte/unity/Lista1Test.cs` (`A1.Fa`, gesturi cu mouse-ul și tastele adevărate).
