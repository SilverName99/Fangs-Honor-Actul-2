# Podul de piatră, după ce cade garnizoana

Pe harta Sectorului 7, după ce învingem garnizoana, palisada rămâne goală. Steagurile sunt jos (au rămas doar două prăjini rupte), corturile, focul și fumul nu mai sunt, bariera e ruptă și trasă la cele două margini ale drumului, iar drumul peste pod e deschis. Noaptea s-au stins și focul, și făclia de la poartă. Restul hărții e neatins, pixel cu pixel.

De văzut: `liber_inainte_dupa.png` (înainte și după, ziua și noaptea, la mărimea din joc și de aproape) și `liber_in_joc.png` (pe o captură adevărată).

| Fișier | Ce e |
|---|---|
| `liber_zi.png`, `liber_noapte.png` | peticele: 264×268 px, cu margini moi, transparente unde nu s-a schimbat nimic |
| `liber_zi_gen.png` | bucata de zi repictată, neatinsă (2720×1530, cât `zi_a.png`) |
| `liber.py` | le reface pe amândouă: `python Surse/Sector7/pod/liber.py`, din rădăcina proiectului |

**Unde stau.** Colțul din stânga sus al peticelor e la **(1252, 1328)** pe harta 1:1 (`sector_zi.png`, `sector_noapte.png`, 3840×2160), adică la (626, 664) pe harta de 1920×1080 din joc.

**Cum s-au făcut.** Ziua: `zi_a.png` (bucata din care e făcută garnizoana de acum), editată cu Nano Banana 3 după o mască (0,75 credite). Din editare s-a păstrat doar ce s-a schimbat cu adevărat. Noaptea a ieșit din zi, din unealtă: culorile sunt învățate din perechea de acum și din harta de dinainte de garnizoană (`generate/v8_zi.png`, `v8_noapte.png`).

Promptul editării, pe scurt: „Only the small raiders' camp and its road barrier change: the camp has been defeated and abandoned [...] The three red banners are taken down [...] The barrier of crossed sharpened stakes at the end of the stone bridge is broken and dragged aside: the pale dirt road coming off the bridge is completely open [...] Inside the wooden palisade it is empty [...] The palisade walls [...] stay exactly as they are".

## În joc

Când se pune semnul `pod_liber`, harta își schimbă singură imaginea, ziua și noaptea. Se schimbă imaginea întreagă, nu se pune un petic peste ea: așa o are și harta mică de pe drum (`Calatoria.HartaZi`), iar la amurg și pe marginile moi nu se vede garnizoana veche prin petic.

- **Cheia**: `fundal_dupa=<semn>|<petic zi>|<petic noapte>|<x>,<y>`, în `Surse/Sector7/sector.txt`, sub `fundal=`.
- **Imaginile**: `Tools/img/sat_imagini.py` pune peticele peste hartă, la mărimea mare, și scrie `Assets/Art/Sector7/fundal_pod_liber.png` și `fundal_pod_liber_noapte.png` (în git intră doar `.meta`-urile lor). Față de harta de acum diferă doar în petic (x 627–754, y 665–794), verificat pixel cu pixel.
- **Scena**: `SatBuilder.cs` pune pe fundal `FundalDupaSemn` (`Assets/Scripts/Sat/FundalDupaSemn.cs`), care schimbă imaginile după semn.
- **Textul cardului**: `sector_loc_dupa=pod|pod_liber|…` spune și că steagurile sunt jos.
