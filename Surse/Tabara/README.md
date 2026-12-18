# Tabăra de noapte (Actul 2)

Decis de autor (`jocul_nou.md`, „Tabăra de noapte”):
- fiecare oprire de noapte e o tabără: se folosesc rațiile, se oblojesc rănile, se spun povești la foc;
- trebuie să dea o senzație de liniște, calm și siguranță;
- pentru foc trebuie lemne; lângă o pădure, cineva din grup poate aduna lemne sau vâna;
- unii sunt mai buni decât alții la treburile astea.

`interfata_actul2.md` adaugă panoul taberei, în locul panoului mic cu Dormi și Muncă din Actul 1: focul, rațiile, oblojitul, cine adună lemne sau vânează și poveștile.

## Imaginile

Sunt patru, generate cu Seedream 5.5, la 2K (16:9). Nu au oameni; grupul e în panou. Ca referință stilul locului de campare din pădurea Baumului (`Surse/Baum/padure/padure_campsite_seara_aliniat.png`) și mijlocul drumului:
- **pădurea**, după mijlocul pădurii;
- **locul deschis** (câmpie, lanuri, podiș), după mijlocul câmpiei.

Ce e în ele:
- un foc mic, între pietre, cu un ceaun pe un trepied, aproape de mijloc;
- trei culcușuri, desagi, lemne, un felinar și o copertină;
- noaptea, liniște.

Din câte două variante, alese de Claude: `generate/padure_a.png` și `generate/camp_b.png`.
- Pădurea avea jos o bandă goală, întunecată. Pământul pădurii e prelungit până jos printr-o editare (`padure_a_umplut.png`).
- Pentru fiecare loc, o editare cu **focul stins**: cenușă rece, felinarul stins, lumină rece de lună (`padure_a_umplut_stins.png`, `camp_b_stins.png`).

`python Tools/img/tabara.py` pune fiecare imagine cu focul stins exact peste cea cu focul aprins (`aliniaza.py`) și le aduce la 1920×1080, în `Assets/Art/Tabara/`. Sunetul e cel al locului de campare din Actul 1 (`campsite.mp3`).

**Credite:** 6 pe cele 2×2 variante, 1,5 pe pământul pădurii, 3 pe focul stins: **10,5** (1090,75 → 1080,25).

## Cum merge (`Assets/Scripts/Sat/TaberaNoptii.cs`)

La apus, pe hartă sau pe drumul de aproape, peste ce se vedea, apare tabăra: imaginea locului (pădure sau loc deschis), sunetul ei și o căldură care respiră puțin peste foc. Grupul, ora și butoanele rămân sus, ca peste tot.

**Panoul taberei**, jos:
- **Fiecare din grup** are fața, viața și patru treburi pentru noaptea asta: se odihnește, adună lemne, vânează, oblojește rănile. La mouse se vede cât de priceput e la ele și ce dă locul.
- **La început**, cel mai bun la oblojit îngrijește rănile, dacă e cineva rănit. Cel mai bun la lemne le adună, când sunt puține. Cel mai bun vânător vânează, dacă e pădure. Ceilalți se odihnesc.
- **Focul**: arde dacă sunt lemne (grupul pornește cu 2 brațe; arde unul pe noapte) sau dacă cineva le adună. Fără lemne, imaginea trece în cea cu focul stins.
- **Cina**: câte o rație de fiecare.
- **Poveștile**: doar la foc.

**„Dormiți”** arată cum a trecut noaptea:
- cine a adunat câte lemne;
- cine a vânat și ce a prins;
- focul;
- cina;
- cine pe cine a oblojit;
- cât s-au odihnit;
- și, la foc, câteva vorbe între ei.

**„La drum, în zori”** lasă noaptea să treacă. Tabăra se stinge, iar grupul pleacă mai departe.

**PROVIZORIU** (propus de Claude, de hotărât de autor):

| | lemne | vânat | oblojit |
|---|---|---|---|
| Vale | ★★ | ★ | ★ |
| Elian | ★ | – | ★★★ |
| Finn | ★★ | ★★ | ★ |

- **Locul**:
  - pădurea dă lemne și vânat din belșug;
  - podișul dă cam 60%;
  - locul deschis dă puține lemne (35%) și vânat rar (50%).
- **Ce dă noaptea**:
  - odihna: 4 viață la foc, 1 fără;
  - cei care muncesc: 1 viață la foc;
  - oblojitul: 2 + 2 pe stea, plus 2 la foc;
  - flămânzii pierd 3 viață;
  - vânatul reușit dă 1 + stelele în rații.
- **Poveștile**: cinci schimburi scurte de vorbe.
