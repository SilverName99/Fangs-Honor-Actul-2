# Locurile hărții, ca în Actul 1 (28 decembrie 2026)

Cerut de autor: „să le refaci pe hartă să arate asemănătoare ca în Actul 1”. Harta de dinainte e `../generate/v9_zi.png` și `v9_noapte.png`; toate uneltele de aici pornesc de la ele.

| Locul | Ce s-a schimbat | După ce imagini din Actul 1 | Din ce bucată |
|---|---|---|---|
| Poarta de piatră | arc rotund cu iederă, peste drum, cu ziduri și turnuri surpate; casa veche din stânga e pajiște | `drum_poarta`, harta soldatului din `roderick_hartii` | `A_2.png` |
| Piatra cu semne și urcușul | piatra la piciorul stâncilor, puțin mai sus de poartă, lângă cele patru gheare; apoi stânci cât niște munți mici, cu o urmă de potecă | `drum_piatra`, `drum_stanci` | `A2_1.png`, apoi `A3_1.png` |
| Garnizoana tăcută | palisadă arsă, stâlpii porții, foișorul ars, fântâna; fără turn și fără fum | `drum_turn_4` | `B_1.png` |
| Fortul Străjii | zid scund, două foișoare cu acoperiș de lemn, o baracă, steagul Străjii | `drum_turn_1`, `drum_pasari_3` | `B_1.png` |
| Podul ars | o singură bârnă, spumă și bolovani | `drum_rau` | `C_1.png` |
| Tabăra Kaiei | cortul albastru-cenușiu, bolovani cu mușchi, brazi strânși; casa cu fum nu mai e | `Padure camp` | `C2_1.png` |
| Cardul garnizoanei | fără turnul de piatră | `drum_turn_4` | `card_1.png` |

**Cum** (nano_banana_3, 2K, cu mască, 0,75 credite imaginea; 12 imagini, 9 credite):
1. `schite.py` taie trei bucăți din hartă și desenează din linii ce trebuie să apară, unde și cât de mare; masca spune ce are voie să se schimbe.
2. Prima rundă a dat poarta, garnizoana, fortul și podul. Stâncile ieșiseră ca niște piramide la rând, iar brazii prea verzi și prea conturați.
3. `schite2.py` face colajul rundei a doua din stânci și brazi ai hărții însăși; modelul doar le-a legat. De aceea se potrivesc cu restul.
4. `schite3.py`: în prima formă piatra stătea sus, lângă crăpătură. Autorul a îndreptat ordinea: întâi poarta, puțin mai sus piatra, apoi urcușul, apoi crăpătura. Piatra și ghearele pictate s-au mutat jos, iar modelul le-a legat de locul nou și a pictat stânci și potecă în locul vechi.
5. `compune.py` ia din fiecare doar ce s-a schimbat, cu margini moi: 5,9% din hartă; restul e la fel, pixel cu pixel.
6. `noapte.py` face noaptea din zi, fără credite: culorile se învață din perechea veche, bucată cu bucată; focul Kaiei își păstrează lumina, iar baraca fortului are o fereastră aprinsă.

Refacerea, din rădăcina proiectului: `python -I -X utf8 Surse/Sector7/actul1/compune.py`, apoi `noapte.py`; `sector_zi.png` și `sector_noapte.png` de aici se copiază în `Surse/Sector7/`, apoi `Tools/img/sat_imagini.py` și `SatBuilder`.
