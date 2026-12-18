# Harta Sectorului 6 (Actul 2)

Harta sectorului Baumului, cerută în `interfata_actul2.md` și în `jocul_nou.md` („Harta: Aldenor > sector > locuri de interes”, „Călătoria pe harta sectorului”). E o vedere a scenei satului (`Assets/Scenes/Baum.unity`), deasupra hărții satului:
- „Înapoi” de pe harta satului duce aici;
- un clic pe Baum, cât grupul e acolo, duce înapoi în sat (15 minute, ca orice hartă).

## Ilustrația

Seedream 5.5, 4K (16:9), după două imagini de referință:
- harta Aldenorului din Codex (`Codexul Aldariei/Harta si locatii Aldenor/Harta Aldenor.png`), doar ca stil și ca loc: Baum e la poalele munților din răsărit, cu stepele roșii dincolo de ei;
- harta satului (`Surse/Baum/harta/harta.png`), ca Baum să semene cu el, văzut de departe.

Promptul, pe scurt: *a painted fantasy region map in exactly the style of image 1 …, zoomed in on one small poor frontier province at the eastern edge of the kingdom*. În el:
- un zid de munți în dreapta, cu o trecătoare spre stepa roșie;
- Baum cu palisadă jos în dreapta;
- un castel mic pe o stâncă înaltă (exemplul autorului);
- o tabără militară cu palisadă și corturi;
- pădurea, râul cu podul de piatră și o capelă în ruine;
- un singur drum, de la poarta satului spre apus;
- fără text și fără ramă; sus, doar cer și munți, ca să încapă interfața.

Din 2 variante am ales-o pe prima (`generate/sector_gen_a.png`, copiată ca `sector_zi.png`). Cealaltă e `generate/sector_gen_b.png`.

**Noaptea** e editată din ea (Seedream 5.5, 4K): aceeași hartă, cu lună și lumini mici doar în tabără, pe castel și una-două în sat (`generate/sector_noapte_gen.png`). Am pus-o exact peste zi cu `Tools/img/aliniaza.py`. Marginile, pe care modelul le întunecase ca o ramă, le-am îndulcit cu ziua întunecată la fel (`sector_noapte.png`).

`python Tools/img/sat_imagini.py Surse/Sector6/sector.txt Assets/Art/Sector6` face fundalul de zi și de noapte (1920×1080) și strălucirea fiecărui loc.

**Credite:** 5 pe cele două variante, 2,5 pe noapte, în total **7,5** (1098,25 → 1090,75).

## Locurile (PROVIZORII, propuse de Claude, de hotărât de autor)

| Loc | Ce scrie despre el | Se poate intra? |
|---|---|---|
| Baum | Satul vostru, la poalele munților, liber de trei zile. | da, în sat |
| Castelul de pe stâncă | Un castel mic, pe o stâncă înaltă, deasupra drumului mare. | încă nu |
| Tabăra militară | Aici se vor putea antrena personajele, câteva zile. | încă nu |
| Capela părăsită | Zidurile unei capele vechi, lângă râu. | încă nu |
| Drumul spre apus | Spre sătucul cu cai (cam 10 zile pe jos) și spre Altaris. Aici se termină Sectorul 6. | încă nu |

Numai Baum și castelul de pe stâncă vin de la autor; numele, locurile și textele celorlalte sunt de hotărât.

## Cum se merge (`Assets/Scripts/Sat/HartaSectorului.cs`)

- **Indicatorul**: fața lui Vale în rama de bronz, deasupra locului unde e grupul (decis de autor). Lângă el, iconița cu felul în care merge grupul; deocamdată pe jos.
- **La mouse**, un loc arată cât e drumul până la el și câte nopți în tabără.
- **La clic**, cardul locului:
  - cât ține drumul (zile, ore) și câte ore de mers;
  - când ajung (azi, mâine sau ziua și data);
  - câte nopți în tabără;
  - câte rații trebuie (o rație pe personaj pe zi, decis de autor; aici, câte una la fiecare tabără) și câte are grupul. Cu roșu, când nu ajung.
  - Cardul se pune acolo unde acoperă cel mai puțin din drum.
- **Ziua de mers**: grupul pornește la 7 și se oprește la 19 (`sector_zi=`). Noaptea, pornesc în zori. Pe jos, 1,5 ore de mers la 100 px de drum (`sector_ore=`): Baum–castel 14 ore, Baum–tabără 18, Baum–marginea sectorului 23.
- **La pornire**:
  - drumul punctat, cu o iconiță de cort la fiecare oprire de noapte, și rombul auriu deasupra locului spre care merg (decis de autor);
  - indicatorul merge pe drum, iar ora curge (o oră de mers ține 0,8 secunde);
  - la apus fac tabără: se duce câte o rație de fiecare, cu roșu deasupra indicatorului, și noaptea trece în 2,6 secunde;
  - cât merg, vorbesc între ei: fața celui care vorbește și replica lui, jos în stânga, fără să oprească mersul (decis de autor). Replicile sunt PROVIZORII, câte două-trei pentru fiecare.
  - Panoul taberei vine la partea „tabăra de noapte”.
- **Locul grupului** se ține cât ține jocul pornit; fără salvări încă.

## Drumul văzut de aproape și evenimentele (18 decembrie 2026)

- **Grupul** e cel care pleacă din Baum: Vale, Elian și Finn (decis de autor). Până acum erau, provizoriu, cei 6 din lupte. O rație pe zi pentru fiecare: 18 rații ajung 6 zile.
- **Un clic pe indicator, cât merge grupul**, deschide drumul văzut de aproape (decis de autor): cei trei merg din profil pe drumul locului prin care trec. Fiecare bucată de drum de pe hartă are un loc (`sector_drum=…|<loc>`):
  - lanuri, de la Baum până la pod;
  - pădure, de la pod până sub stâncă;
  - podiș, pe urcușul spre castel;
  - lanuri, până la tabăra militară;
  - câmpie, spre apus.

  Deocamdată sunt scenele de test ale drumurilor (`sector_teren=`).
  - **Interfața** e cea din sat, așezarea A. Sus scrie „Spre <loc>”, iar „Înapoi” (sau Esc) duce pe hartă, unde mersul continuă.
  - **Harta mică**, sub plăcuța convoiului, arată bucata de hartă din jurul grupului, cu drumul punctat, corturile, ținta și fața lui Vale care merge (decis de autor). Un clic pe ea duce tot pe hartă.
  - **Timpul curge mai încet** decât pe hartă: o oră de mers ține 4 secunde.
    - La apus, grupul se oprește, mănâncă câte o rație, noaptea trece și în zori merge mai departe.
    - Când se schimbă locul (din pădure în lanuri), se schimbă și drumul, cu o trecere prin negru.
    - Când ajung, se întorc pe hartă.
  - **Ora, ziua și vremea** trec dintr-o scenă în alta (`MomentulZilei.OraCeruta`), la fel și mersul (`Assets/Scripts/Sat/Calatoria.cs`).
- **Evenimentele de pe drum** (decis de autor: grupul e anunțat și alege, de exemplu să fugă sau să lupte; dacă luptă, începe lupta). Sunt PROVIZORII, propuse de Claude, în `Surse/Drum/evenimente.txt`, ușor de schimbat:
  - o haită de lupi (în pădure și pe podiș);
  - un mistreț în drum (în pădure și în lanuri);
  - un călător cu pâine și vești;
  - o căruță răsturnată (în lanuri și pe câmpie).

  Cum apar:
  - Vin cam o dată la două zile de mers, cel mult una pe zi, pe hartă sau pe drumul de aproape. Mersul așteaptă.
  - Unele opțiuni apar doar cu cineva în grup (Finn, Elian). Altele cer rații sau monede: fără ele, se văd stinse, cu motivul.
  - Ce urmează arată și ce s-a câștigat sau pierdut: rații, monede, viață, timp. Timpul pierdut mută și opririle de noapte.
  - **„Luptați”** pornește lupta în scena de luptă a locului (`sector_lupta=`): cei trei, cu rănile lor, contra lupilor sau a mistrețului. După luptă, „Mai departe” îi duce înapoi unde erau, iar rănile rămân. Învinși, scapă cu greu și pierd trei ore.
