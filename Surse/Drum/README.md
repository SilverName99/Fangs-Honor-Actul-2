# Drumul: întâmplările, vorbele și trecerile peste apă

`evenimente.txt` (ce se întâmplă pe drum și la locurile hărții) și `grup.txt` (vorbele grupului) ajung în joc prin `SatBuilder` (`Surse/Sector7/README.md`).

## Peste apă, văzut de aproape (decis de autor, 28 decembrie 2026)

„Treci peste apă, pe podul de piatră sau prin vad.” Codul: `Assets/Scripts/Sat/DrumulDeAproape.Apa.cs` (unde și când), `TrecereaApei.cs` (ce se vede), `Assets/Resources/Treceri/Apa.shader` (apa care curge).

- **Unde**: tabelul `k_Ape` are cele două maluri ale fiecărui râu, în pixelii hărții (1920 × 1080). Un drum trece apa dacă merge pe lângă amândouă. Dacă se mută podul sau vadul pe hartă, se schimbă aici.
- **Când**: primul din grup ajunge la apă odată cu semnul de pe hartă, iar ultimul iese când semnul e pe malul celălalt. Cât sunt pe apă, ceasul merge atât cât trebuie. Cu ×2 apăsat chiar înainte, semnul așteaptă la mal câteva secunde.
- **Nu se oprește nimeni pe apă**: tabăra, întâmplările și schimbarea pământului așteaptă malul. „Oprește” și pauza merg.
- **Podul**, din spate în față: râul din câmp (rămâne în urmă cu camera, tot mai mult spre zare), tablierul cu parapetul de dincolo, grupul, parapetul de aproape cu arcul și apa de sub el. Cocoașa (0,9 unități) e aceeași formulă în `straturi.py` și în `TrecereaApei.Urcare`: dacă se schimbă una, se schimbă și cealaltă.
- **Vadul**: oamenii coboară în apă (1,7 unități, până la genunchi), iar peste picioarele fiecăruia se pune aceeași apă, din același loc al picturii, deci nu se vede nicio margine. În jurul fiecărui picior, cercuri; la Fratele Elian, unul mare, în jurul robei.
- **Înapoi** (spre Baum), pictura e întoarsă în oglindă. Apa curge mereu spre noi: pietrele și căderile sunt pictate așa.
- **Lumina** e a drumului: ora, vremea, ceața și torțele. Pe ploaie, cercuri pe apă.
- **Sunetul** nu există încă (`TrecereaApei.Sunet`, „apa_curgatoare”): autorul nu vrea sunete generate.

### Imaginile (`apa/`)

Trei picturi cu Nano Banana 3 (2K, 21:9), câte 0,75: **2,25 credite**, toate din prima. Fiecare e o editare a drumului din joc, cu râul sau podul însemnat grosolan peste el, deci marginile se pierd singure în drum.

1. `ghid.py rau_pod` → `imagini/rau_pod_2.png`: râul prin câmpie, fără pod;
2. `ghid_pod.py` → `imagini/pod_4.png`: podul, peste pictura 1;
3. `ghid.py vad` → `imagini/vad_2.png`: vadul.

`straturi.py` le taie în straturi și scrie cursul apei (`*_curs.png`: roșu și verde = încotro și cât de repede, albastru = unde e apă). Rezultatul se copiază în `Assets/Resources/Treceri`, apoi `Tools/unity/ApaBuilder.cs`. `macheta.py` arată totul fără Unity, cu oamenii și lumina din joc (`Surse/Calare/drum.py`):

    python -I -X utf8 Surse/Drum/apa/straturi.py
    python -I -X utf8 Surse/Drum/apa/macheta.py cadru <pod|vad> <jos|calare> <1-4: ora> <unde e grupul> <secunda> <iesire.png> [ploaie 0-1]

Lucirile (`apa_zgomot.png`) sunt făcute de `macheta.py` (`zgomot`). Imaginile stau doar pe PC.

### Ce nu e perfect

- Banda de jos a drumului acoperă o parte din apa de sub arc: la pod, râul se vede mai ales în spate, spre câmp.
- De la un mal la altul apa are aceeași viteză pe orice vreme.
- Tabăra de seară care ar cădea pe pod se face dincolo de el, dar pe hartă semnul rămâne peste noapte la mijlocul podului.

De probă în Unity: `_teste/revizie/unelte/unity/Rau28Test.cs`.
La fiecare joc nou, proba cu fereastra trece singură și pe pod, și prin vad (`ProbaAscunsa.EcranulApelor`; pozele `podul_de_piatra` și `vadul`).
