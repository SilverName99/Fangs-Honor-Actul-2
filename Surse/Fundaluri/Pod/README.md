# Podul: lupta cu garnizoana, pe locul ei

Până acum, lupta de la podul de piatră se dădea pe câmpia obișnuită. Aici e locul ei: în dreapta, în spatele orcilor, stau palisada, cele două steaguri roșii cu craniu, un cort de piei, bariera de pari și podul vechi de piatră, peste un râu repede. În stânga, în spatele alor noștri, rămâne câmp deschis cu câțiva copaci. La al doilea val, aceeași imagine, cu bariera ruptă și drumul deschis.

E același loc ca în ilustrația garnizoanei (`Surse/Revizie25dec/evenimente/`), întors în oglindă, fiindcă în luptă orcii stau în dreapta. Planșele sunt machete făcute înainte să intre în joc, cu numerele lui, potrivite pe două capturi adevărate; nu sunt capturi din Unity.

**De văzut întâi**, în `planse/`:

1. `1_inainte_dupa.png`: o captură din joc, cum e acum și cu locul nou.
2. `6_cele_doua_valuri.png`: bariera întreagă, apoi ruptă.
3. `4_noapte_torte.png`: noaptea, cu torțele aprinse.

Restul: `2_zi.png`, `3_seara.png`, `5_ploaie_usoara.png`, `7_langa_campie.png` (lângă câmpia de acum), `8_in_spatele_fetelor.png` (ce se vede în spatele fețelor), `9_marimea_palisadei.png`, `10_steagul_de_aproape.png` (marginea steagului, înainte și acum).

| Fișier | Ce e |
|---|---|
| `pod_3_mijloc.png` | stratul din mijloc, cu bariera întreagă (6240×1328, transparent sus, ca mijlocul câmpiei) |
| `pod_3_mijloc_bariera_rupta.png` | același strat, cu bariera ruptă; restul e identic, pixel cu pixel |
| `pod_lupta.txt` | scena de luptă, pentru `FundalBuilder` |
| `pod_momente.txt` | momentele zilei: ale câmpiei, cu o noapte mai luminoasă în spate |
| `pod.py`, `generate/` | reface cele două straturi din picturile generate |
| `planse/macheta.py` | reface planșele |

Imaginile stau doar pe PC (prin `.gitignore`); în git intră textele.

## Ce e nou și ce e refolosit

Nou e doar stratul din mijloc. Cerul, departele, drumul și prim-planul sunt ale câmpiei și se potrivesc: podul e pictat chiar peste mijlocul ei, cu același orizont. Tot a câmpiei e vremea. Momentele zilei sunt ale ei, în afară de noapte (`pod_momente.txt`): cu noaptea câmpiei, în joc, palisada, steagurile și podul nu se vedeau aproape deloc. Acum se văd ca la lună (propus de Claude, 25 decembrie 2026, culorile PROVIZORII).

- **Torțele**, noaptea: cele două din spatele aliaților, ca peste tot, și două ale garnizoanei, la capetele palisadei.
- **În spatele fețelor** se vede malul celălalt: nori calzi, un șir de copaci în ceață, copacul portocaliu și parapetul podului. La rândul orcilor intră în cadru și steagul lor.

## Cum s-a făcut

Două editări cu Nano Banana 3 (2K, 4:1), 0,75 credite fiecare: **1,5 credite**. Restul, din unealtă.

1. **Schița** (`generate/pod_0_schita.png`): pe câmpia de acum am așezat, din bucăți, podul, palisada, cortul și steagurile din ilustrațiile noastre (`bariera_pod_piatra_16x9.png` și `pod_liber_16x9.png`, întoarse în oglindă), la mărimea de la distanța aceea.
2. **Prima editare** (`generate/pod_1_inchis.png`): schița, repictată dintr-o mână. Referințe: schița, podul cu bariera, palisada cu corturile, iar pentru stilul palisadei, `Harta Satul/Poarta/Poarta blocata.png` din Actul 1.
3. **A doua editare** (`generate/pod_2_rupt.png`): bariera ruptă, interiorul palisadei văzut prin poartă, copacii mici întregi, râul care iese pe jos. Referințe: prima editare și podul eliberat.

**Ce s-a păstrat din fiecare** (`pod.py`): din prima, palisada, poarta, cortul, bariera întreagă, podul și râul; din a doua, bariera ruptă, interiorul palisadei, copacii și marginea din dreapta. Cele două stau exact una peste alta. A doua scosese și cortul, fără să i-l cer: e pus la loc din prima. Fiecare lucru e dus apoi puțin spre culoarea câmpiei, după cât de departe e, iar podul și spuma râului sunt înmuiate, ca să nu tragă ochiul. În afara locurilor pictate, stratul e câmpia de acum, neatinsă.

**Marginea steagurilor**, refăcută fără credite. La prima tăiere, pe conturul celor două steaguri rămăsese o dungă deschisă, lată de un pixel, din cerul gol al picturii. Acum `pod.py` le taie din pictura neatinsă, la mărimea ei: fiecare pixel de pe margine e despărțit în pânză (sau lemn) și cer, iar cerul se scoate. Prin rupturile de sus ale pânzei se vede acum câmpul din spate, nu o pată deschisă. Pixeli prea deschiși pe contur: la steagul de lângă pod, 316 înainte și niciunul acum; la cel de pe palisadă, 48 și niciunul. S-au schimbat doar marginile steagurilor și ale lemnului de lângă ele (câțiva pari și capătul grinzii de la poartă); restul stratului e același, pixel cu pixel.

**Cât trage ochiul.** Măsurat pe ecran, ziua, după cât de tari sunt liniile (mai mult = sare mai tare în ochi): palisada 4,2, iarba câmpiei 4,5, podul cu râul 5,3, orcii 9,2.

Refacerea, din rădăcina proiectului:

```bash
python Surse/Fundaluri/Pod/pod.py
python Surse/Fundaluri/Pod/planse/macheta.py
```

## Ce nu e perfect

- **Zidul palisadei are cam un orc și jumătate**, nu doi (stâlpii porții au aproape doi). Am încercat și unul de doi orci: urca în cer, în spatele barelor de viață, și trăgea ochiul de la luptători.
- **Cu patru orci pe câmp, bariera se vede puțin**: o acoperă coloana a doua. La primul val (trei orci) se vede pe jumătate, iar cea ruptă, la al doilea val, se vede întreagă.
- **Noaptea, torțele nu ating palisada.** Ele luminează drumul și luptătorii, nu straturile din spate; palisada și podul se văd doar din culorile lor din `pod_momente.txt`. Planșa `4_noapte_torte.png` e dinainte de ele.
- Steagurile nu se mișcă în vânt, ca toate fundalurile de luptă.

## În joc

Lupta cu garnizoana se dă aici: câmpul al cincilea din `sector_bariera=` (`Surse/Sector7/sector.txt`) e `pod`, iar `sector_lupta=pod|Test_LuptaPod` spune scena lui. De la același câmp îl iau și lupii care vin noaptea la tabăra de lângă pod. În panoul F2 e „Pod”, la „Locul”.

- **Imaginile** stau în `Assets/Art/Fundaluri/Pod/` (în git intră doar `.meta`-urile): `pod_3_mijloc.png` ca `Pod_Mijloc.png`, `pod_3_mijloc_bariera_rupta.png` ca `Pod_Mijloc_BarieraRupta.png`.
- **Bariera ruptă** vine cu semnul `pod_bariera`, pus chiar când cade ultimul de la barieră. Rândul `layer_after=` din `pod_lupta.txt` pune pe strat `StratDupaSemn` (`Assets/Scripts/Camere/StratDupaSemn.cs`), care schimbă imaginea singur. După o retragere, lupta începe direct cu bariera ruptă.
- **Scena** se reface din `pod_lupta.txt`:

  ```bash
  unity command script run --project-path . --file Tools/unity/FundalBuilder.cs --entry FundalBuilder.Build --args '["Surse/Fundaluri/Pod/pod_lupta.txt"]'
  ```

  Deschide o scenă nouă în locul celei de acum, deci la urmă se redeschide `Assets/Scenes/Baum.unity`.

## Prompturile

Prima editare:

> Edit image 1. It is the middle-distance strip of a painted side-scrolling landscape: a golden autumn plain seen from the side, with the sky left out (the flat grey-lilac area is an empty backdrop). On its right half there is a rough paste-up of a raiders' outpost in front of an old stone bridge, and there are a few rough autumn trees. Turn this rough paste-up into one finished painting, as if the same painter had painted the outpost, the bridge and the trees together with the plain, in one sitting: the same soft painterly brushwork, the same low warm golden light coming from the left, the same gentle haze of distance, the same calm low contrast, muted colours, no black, no hard outlines, no crisp photographic detail.
>
> Keep every thing exactly where it is and at exactly the same size as in image 1: the palisade of sharpened logs tied with rope and cross-poles, weathered warm grey-brown, softened by distance, its left end turning back a little into the field, its foot standing in the grass; at its right end the gateway: two taller sharpened posts with a beam across, open, with soft warm shade inside; the small patched hide tent in front of the palisade, tan and faded red hides on poles, as in image 3; the two ragged faded-red banners on wooden crossbars, each with a pale painted skull, as in image 2: one above the palisade, one on the pole at the head of the bridge; the low fence of sharpened logs and the barrier of crossed sharpened stakes that closes the way onto the bridge; the old bridge of grey stone with one round arch, low parapets and capped stone posts, exactly the bridge of image 2; the fast river with pale rapids and rocks coming through the arch towards us and leaving at the lower right; the far bank rising to a stubble field with a rail fence; a trodden dirt path that comes from the gateway and from the barrier and runs down through the grass to the bottom edge; the few small autumn trees on the horizon line, with full round crowns and trunks, painted like the tree that already stands in the field. Image 4 only shows the style of the raiders' palisades and banners.
>
> Repair what is rough: ragged cut-outs, missing trunks, hard borders between the pasted pieces and the grass, the ground and the grass at the foot of each thing, the bank on both sides of the river, which must melt into the plain.
>
> Do not change the rest of the plain: its grass, bushes and horizon stay as they are. The grey-lilac backdrop stays perfectly flat and empty: no sky, no clouds, no hills, no mist, no gradient. No people, no orcs, no animals, no fire, no smoke, no text, no frame.

A doua editare:

> Edit image 1, a soft painted background strip: a raiders' outpost by an old stone bridge on a golden autumn plain (the flat grey-lilac area is an empty backdrop). Change only the four things below. Everything else - the plain, the palisade, the banners, the tent, the stone bridge, the rocks, the path, the backdrop, the framing - stays exactly as it is, in the same place, at the same size, with the same colours and brushwork.
>
> 1. The barrier at the head of the bridge has been broken and dragged aside. The crossed sharpened stakes and the low fence behind them no longer close the way: a few snapped stakes and one toppled cross lie at the two sides of the path, with splinters on the ground, as in image 2, and the dirt path now runs up, open and empty, between them, onto the stone deck of the bridge. The pole with its red banner and the few upright logs tied to it, next to the bridge's post, stay as they are.
>
> 2. Through the open gateway of the palisade one sees the inside of the stockade instead of the open field: bare trodden earth and, a little behind, the inner face of another wall of upright logs, in soft warm shade. The wooden door leaf stays.
>
> 3. The four small trees on the horizon (two near the left end, one to the right of the big green-gold tree, one above the stubble field near the right end) are rough cut-outs with pale patches and no trunks. Repaint them as complete small autumn trees, the same size and in the same places: full rounded crowns in soft ochre and rust, a short trunk with a few branches, standing on the ground, painted like the big green-gold tree that already stands in the field.
>
> 4. At the right end the river turns down and leaves the picture through the bottom edge before it reaches the right edge: along the whole right edge there is only the far bank, with the same golden grass as at the left edge of the picture.
>
> The same soft painterly brush, the same low warm light, the same haze of distance. The backdrop stays perfectly flat and empty. No people, no orcs, no animals, no fire, no smoke, no text, no frame.
