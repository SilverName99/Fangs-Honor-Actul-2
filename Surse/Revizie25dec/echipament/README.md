# Figurile lui Roderick și Bram pentru fereastra „Echipamentul” (tura de noapte, 24 → 25 decembrie 2026)

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar fișierul acesta și `../pregateste.py`.

Fereastra îi arată pe Vale, Elian și Finn în A-pose (`Assets/Resources/Echipament/ApozaVale.png`, `ApozaElian.png`, `ApozaFinn.png`); la Roderick și Bram rama rămânea goală. A-pose-urile lor există în Actul 1, în aceeași poză și în același stil ca ale lui Vale și Elian (care vin tot de acolo). **Nimic generat, 0 credite.**

| Fișier | De unde | Ce e |
|---|---|---|
| `roderick_apose_act1.png` (529×823) | `Actul 1/Personaje/Roderick Lightfinder/Roderick A pose fata.png` | copia, neatinsă (doar adusă la RGBA) |
| `ApozaRoderick.png` (518×806) | din ea | gata de pus în `Assets/Resources/Echipament/` |
| `bram_apose_act1.png` (668×891) | `Actul 1/Personaje/Bram Emberforge/Bram A pose fata.png` | copia, neatinsă |
| `ApozaBram.png` (636×868) | din ea | gata de pus în `Assets/Resources/Echipament/` |

Pregătite exact ca `ApozaVale.png` (`Tools/img/interfata_v2.py`): tăiate la ce se vede, cu 4 px margine, cel mult 1024 px. Se refac cu `python Surse/Revizie25dec/pregateste.py echipament`.

**În joc** (pasul 09): `EchipamentulGrupului.Apoza()` primește „Roderick” → `ApozaRoderick` și „Bram” → `ApozaBram`. Înălțimile lor față de ceilalți (`Statura`) rămân de hotărât de autor; în luptă, Roderick e puțin mai înalt decât Vale, iar Bram mai scund și mai lat.

Roderick e în haina Străjii din Actul 1, cu sabia la șold, cum e și în luptă. Dacă în Actul 2 se îmbracă altfel, figura se schimbă atunci.
