# Efectele luminii (puterile lui Elian)

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar textele de aici.

Le-a cerut autorul pe 13 decembrie 2026, cu mână liberă și cel mult 25 de credite: razele care cad, scutul de lumină, fulgerul orbitor și lumina vindecării, generate de Claude și puse frumos în joc, în stilul imaginilor (lumină caldă, aurie), toate în mișcare.

## Ce s-a generat

**Seedream 5.5** (Higgsfield), 2k: câte două variante din fiecare, 1,5 credite pe imagine. Lumina e pe negru curat, ca să se poată **aduna** peste ce e în spate (shaderul `FangsHonor/Lumina`): negrul nu adaugă nimic, deci nu trebuie decupată. Urma arsă e pe fundal transparent. Semnul de orbit e făcut cu **GPT Image 2.6** (high, fundal transparent), cu iconița amețelii (`Assets/Art/Interfata/Stari/Ametit.png`) ca referință, ca să fie în stilul celorlalte stări.

Am ales câte una (aici, cu numele scurt), iar cealaltă e în `variante/`:

| Aici | Ce e | Aleasă pentru |
|---|---|---|
| `raza.png` (9:16) | o rază de lumină aurie care cade drept în jos, cu scântei, mai lată jos, unde lovește | scânteile și impactul de jos |
| `scut.png` (3:4) | scut oval din lumină aurie, cu o palmă în mijloc | e ca ovalul din imaginea autorului și din iconiță |
| `fulger.png` (1:1) | fulger alb-auriu, cu raze lungi și subțiri, ca o stea | cel mai alb, orbitor |
| `flux.png` (21:9) | un fir de lumină aurie care curge în valuri, cu scântei | cel mai plin |
| `arsura.png` (21:9) | urmă arsă pe pământ, cu jar și puțin fum | mai mult jar |
| `orbit.png` (1:1) | un ochi închis, din bronz auriu, cu raze de lumină | se citește mai bine mic |

Credite: 10 imagini Seedream (15) și 2 GPT Image (2,5), în total **17,5 credite** din cele 25 date de autor.

**Fumul lui Pas în umbră** (Finn; cerut de autor pe 17 decembrie 2026, după ce fumul din cod ieșea prea slab): `fum.png`, un fir de fum alb pe negru, **Nano Banana 3**, 2K, 2:3, o singură imagine, 0,75 credite (1130 → 1129,25). Promptul: *A single wisp of smoke rising and curling upward, soft and thin, isolated in the middle of the frame. Pure white smoke on a pure solid black background, no other light, no ground, no floor, no particles, no text. The plume starts narrow at the bottom, rises in soft curling tendrils and fades out at the top; its edges are soft and wispy, with fine swirls inside. Real smoke photographed against black, high detail, centered, with empty black space all around it.* Nu e lumină: `efecte_lumina.py` îl face alb, cu luminozitatea ca opacitate (12 → 0, 150 și peste → plin), estompat spre marginile cadrului, iar jocul îl colorează violet-închis.

Prompturile (pe scurt; toate cu *isolated on a pure solid black background, nothing else*, în afară de urmă și semn):
- raza: *a single vertical shaft of holy warm golden light falling straight down from the top edge of the frame to the bottom edge, a bright white-gold core with soft glowing edges, faint drifting sparks and tiny embers, a little wider at the bottom where it strikes the ground with a small bright glow*;
- scutul: *an oval magical shield made purely of warm golden light, taller than wide, seen straight from the front, a translucent glowing surface with a bright luminous rim, faint concentric rings, a softly glowing sigil of an open palm at its centre*;
- fulgerul: *a brilliant flash of blinding holy light, a white-hot centre inside a warm golden glow, with many long thin sharp rays bursting outward in all directions like a star*;
- firul: *a flowing stream of soft warm golden healing light running horizontally, gently waving like a ribbon, with many small sparkles and motes drifting along it*;
- urma: *a scorched burn mark on bare dirt ground, seen from a low side angle so it is a wide flat oval, charred black and dark brown earth, a few small glowing orange embers and thin wisps of grey smoke* (fundal transparent);
- semnul: *a small game status icon in exactly the style of the reference icon: a closed eye with short sharp rays of white-gold light bursting around it, as if blinded by a flash of light* (fundal transparent).

## În joc

`python Tools/img/efecte_lumina.py` le pune în `Assets/Art/Efecte/Lumina/`:
- la lumină, negrul aproape negru devine negru curat, iar imaginea e tăiată la lumina ei și micșorată;
- firul se estompează la ambele capete, raza în partea de sus;
- urmei arse i se estompează spre margine inelul de pământ nisipos, deci rămân miezul ars și jarul;
- semnul e tăiat la ce se vede și adus la 256 px.

Apoi, cu Editorul deschis, `Tools/unity/EfecteBuilder.cs` le importă ca sprite-uri, face materialul `Lumina.mat` (shaderul `FangsHonor/Lumina`) și umple `Assets/Resources/EfecteLumina.asset`, pe care lupta îl încarcă singură:

```bash
python Tools/img/efecte_lumina.py
unity command script run --project-path . --file Tools/unity/EfecteBuilder.cs --entry EfecteBuilder.Build
```

Haloul și scânteile sunt desenate în cod (`EfecteLumina.Halou`, `EfecteLumina.Scanteie`).

## Cum se mișcă (ales de Claude)

- **În lovitură** (`LuminaInLovitura`, peste imaginile mari):
  - Vindecarea: firul curge din palmă spre aliat, care se luminează cald, cu scântei care urcă;
  - Lumina orbitoare: o rază scurtă din palmă și fulgerul pe fața inamicului;
  - Scutul: firul spre aliat, apoi scutul vine în fața lui, puțin prea mare la început, și rămâne pâlpâind;
  - Razele: câte o rază pe fiecare inamic de pe linie, una după alta, oblic din stânga sus, mai groasă cu cât e dauna mai mare, oprită pe inamic, cu scântei;
  - Strigătul Străjii: o strălucire caldă cu jar pe fiecare aliat;
  - o lovitură oprită de scut: scutul în fața celui lovit se sparge în cioburi de lumină.
- **Pe câmp** (`SemnePeCamp`): scutul stă în fața aliatului și pâlpâie până oprește o lovitură; semnul de orbit plutește deasupra inamicului cât își pierde tura; urmele arse fumegă vreo 10 secunde, apoi se sting; un căzut ridicat de Vindecarea primește o rază de sus și se ridică.

Lumina se adună peste ce e în spate (`Blend One One`). În Unity 6, culoarea și tăria sprite-ului ajung în shader prin `unity_SpriteColor`, nu prin culoarea vârfurilor; de aceea shaderul include `Core2D.hlsl`.
