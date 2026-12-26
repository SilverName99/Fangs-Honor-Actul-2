# Imaginile turei de noapte (24 → 25 decembrie 2026)

Făcute de atelierul de imagini al turei, pentru pașii din `_teste/revizie/implementare/PLAN.md`. Imaginile stau doar pe PC (prin `.gitignore`); în git intră README-urile și cele trei scripturi de aici.

**Regula ta:** totul în același stil și design ca Actul 1. Așa că, la fiecare lucru, am căutat întâi o imagine a Actului 1. Unde exista, am luat-o ca atare sau am scos doar oamenii din ea; am generat doar ce lipsea, cu imagini ale Actului 1 ca referințe, iar la personaje cu A-pose-ul și portretul lor. Fiecare rezultat l-am privit lângă Actul 1 înainte să-l las aici.

| Folder | Ce e | Pentru | README |
|---|---|---|---|
| `meniu/` | trei mese pentru meniu (masa Actului 1 cu harta și sabia), titlul desenat ca în Actul 1, iconița „Ieșire”, emblema, trei machete | pasul 05 | `meniu/README.md` |
| `iconite/` | „Prins în somn” și „Flămând”, fiecare pe pergament și în relief de bronz | pașii 04 și 06 | `iconite/README.md` |
| `locuri/` | câte o imagine pentru fiecare loc de pe harta Sectorului 7 (800×450 și mari) | pasul 08 | `locuri/README.md` |
| `evenimente/` | ilustrațiile celor patru întâmplări de pe drum și a garnizoanei de la pod (1280×600 și 16:9) | pasul 08 | `evenimente/README.md` |
| `echipament/` | figurile lui Roderick și Bram pentru fereastra „Echipamentul”, din A-pose-urile Actului 1 | pasul 09 | `echipament/README.md` |
| `baum/` | Finn la câmp, în hainele din Actul 2 | pasul 10 | `baum/README.md` |
| `mers/` | Roderick și Bram mergând și stând pe loc, pentru drumul văzut de aproape | în joc, pasul `2_06_mersul` | `mers/README.md` |

Lista tuturor imaginilor, cu mărimea și creditele fiecăreia: `_teste/revizie/implementare/imagini.json`. Registrul creditelor: `_teste/revizie/implementare/credite.md`.

**Ce e în joc** e copiat de pașii turei în `Assets/`: masa meniului cu cartea și iconița „Ieșire”, cele două iconițe de bronz, imaginile locurilor (fără `vad`), cele cinci imagini de întâmplări ale primei runde, figurile lui Roderick și Bram, Finn la câmp, benzile butoanelor, Roderick și Bram pe drum (`mers/`). Restul (întâmplările noi, variantele) stă doar aici. Niciun fișier al Actului 1 n-a fost atins.

De atunci au intrat în joc și locurile ocolișului (`loc_*`, `vad`; pasul C3), cele zece întâmplări noi și apusul de la „Se lasă seara” (pasul C2, 26 decembrie 2026). Cele patru fiare vin odată cu întâmplările lor.

## Scripturile

Refac toate fișierele de aici din imaginile Actului 1 (folderul „Fangs&Honor Visual Novel/Actul 1” de pe desktop) și din cele generate, păstrate neatinse în `<folder>/generate/`:

```bash
python Surse/Revizie25dec/pregateste.py            # locurile, întâmplările, iconițele, figurile, desenele de drum, Finn
python Surse/Revizie25dec/pregateste.py locuri     # doar un subiect
python Surse/Revizie25dec/meniu.py                 # mesele meniului, titlul și machetele
```

`compune.py` ține o imagine a Actului 1 neatinsă în afara a ceea ce a schimbat cu adevărat o editare: modelul repictează puțin toată imaginea, iar scriptul pune înapoi peste original doar locul schimbat (oamenii scoși, harta și sabia adăugate), cu marginea estompată. Au nevoie de Pillow, numpy și OpenCV.

## Cu ce s-a generat

- **Picturi noi** (întâmplări, castel, turn, vad): GPT Image 2.6, 2K, high, 2 credite. Cu el au ieșit cel mai aproape de Actul 1 și zonele sătucului (`Surse/Satuc/README.md`).
- **Editări** ale imaginilor Actului 1 (scos oameni, adăugat harta pe masă): Nano Banana 3, 2K, 0,75 credite.
- **Personaje** pe fundal transparent (mers, stat pe loc): Seedream 5.5, 2K, 1,5 credite, ca la Elian și Finn.
- **Iconițe** în stilul interfeței Actului 1: GPT Image 2.6, 1K, high, 1,25 credite; cele pe pergament, Nano Banana 3, 1K, 0,5 credite, ca iconițele taberei.

## Ce n-am generat, și de ce

- **Oamenii sătucului și arcașa**: înfățișarea lor n-ai hotărât-o.
- **Semnele „!” și „?”**: în Actul 1 sunt litere aurii (Georgia), nu imagini.
- **Lacătul**: există (`Assets/Art/Interfata/Iconite/Lacat.png`).
- **Titlul jocului, pictat**: în Actul 1 e scris cu Dancing Script; l-am desenat din același font.
- **O foaie nouă cu toate iconițele de stare din luptă, într-un singur stil** și **iconițele de rol ale popasurilor**: țin de întrebări la care n-ai răspuns (anexa luptei, Î7; popasurile ocolișului).
- **Fundalul luptei de la pod** și **schițele în creion ale lui Vale și Finn pentru carte**: nu sunt în planul turei și au variante de ales.
