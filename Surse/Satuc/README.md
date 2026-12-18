# Sătucul cu cai (Actul 2)

Cerut de autor pe 18 decembrie 2026: sătucul cu cai și zimbraci, ca model de sat, cu 3–5 locuri de interes, oameni de întâlnit și câteva misiuni, ca drumul Baum → sătuc să se poată testa de-a binelea. Ce e hotărât despre el e în `jocul_nou.md` („Actul 2: drumul spre Altaris”):
- stația de cai a regelui, cu mesagerii care nu s-au mai întors;
- birul în animale către orci;
- zimbracul promis orcilor;
- Kaia, care îi așteaptă aici;
- boierul, care le dă un cal și un zimbrac;
- arcașa, idee a autorului, încă de hotărât.

**Tot ce e mai jos e PROVIZORIU, propus de Claude, de hotărât de autor:** locurile, oamenii, ce spun, misiunile și ce primește grupul. Numele sătucului, al boierului și al arcașei sunt încă de hotărât: în joc apar „Sătucul cu cai”, „Boierul” și „Arcașa”.

## Cum se ajunge

Pe harta Sectorului 7, „Sătucul cu cai” e la marginea de apus: 121 de ore de mers, 10 nopți în tabără, 30 de rații pentru trei. Când grupul ajunge (semnul `ajuns_satuc`), un clic pe sătuc deschide harta lui. Iconița cu harta zonei duce înapoi pe harta sectorului.

Rații pentru drum se cumpără de la **negustorul din piața Baumului** (`Surse/Baum/discutii.txt`): 6 rații pentru 12 monede, 12 pentru 22. Cu cele 18 de la început și 12 cumpărate, grupul ajunge exact cu ultimele rații.

## Locurile (harta: `satuc.txt`)

| Loc | Zona | Cine e acolo | Ce se face |
|---|---|---|---|
| Hanul de la drumul mare | `han.txt` | hangița, 6–23 | rații (6 pentru 12 monede), un pat pentru o noapte (8 monede: +5 viață, trec 8 ore), vești |
| Casa mesagerilor | `posta.txt` | arcașa, 7–19 | tabla mesagerilor (se poate citi), misiunea arcașei |
| Grajdurile regelui | `grajduri.txt` | grăjdarul, 5–21 | misiunea cailor; noaptea (21–5), la gardul țarcului, se pândesc urmele |
| Țarcul zimbracilor | `tarc.txt` | crescătoarea, 6–19 | misiunea zimbracului |
| Curtea boierului | `conac.txt` | boierul (8–20), Kaia și Ember (7–22) | calul, zimbracul și scrisoarea |

## Misiunile (`misiuni.txt`) și discuțiile (`discutii.txt`)

- **Drumul spre Altaris** (principala, în `CarteaJocului.cs`) are acum un pas nou: „Vorbiți cu Kaia și cu boierul”. Se bifează când boierul dă animalele (semnul `animale`).
- **Scrisoarea boierului**: scrisoarea pentru sfatul regelui (ce le dă sătucul orcilor, ce au văzut mesagerii); se duce la Altaris.
- **Mesagerul care nu s-a întors** (arcașa): pașii sunt hangița (când a plecat), tabla mesagerilor („Pândesc la al doilea vad”) și răspunsul dat arcașei. Arcașa poate fi chemată cu grupul (`arcasa_vine`) sau lăsată acolo (`arcasa_ramane`). Deocamdată e doar un semn: ea nu intră în grup, pentru că e încă de hotărât de autor.
- **Zimbracul promis** (crescătoarea): boierul spune cum e cu birul, iar crescătoarei i se promite că Altarisul va afla și de ei, sau i se dau 15 monede.
- **Caii neliniștiți** (grăjdarul): noaptea, la gardul țarcului, o iscoadă a orcilor (o săgeată cu pene negre). Grăjdarul dă 4 rații și 10 monede.

Când grupul primește calul și zimbracul, șeile lor se deschid în rucsac: încă 12 locuri.

## Arta

- **Harta**: `harta/harta.png` și `harta_noapte.png`, generate în stilul hărții Baumului (Nano Banana 3, 4K). Contururile locurilor sunt în `satuc.txt`; autorul le poate trage din nou în pagina de contururi (`Tools/img/sat_editor.py --contururi`).
- **Zonele**: `zone/<loc>.png` și `<loc>_noapte.png`, generate în stilul zonelor Baumului (fierăria și câmpurile ca referință), fiecare după clădirea ei de pe hartă. Noaptea e generată după zi.
- **Oamenii**: `oameni/*.png`, pe fundal transparent, în stilul oamenilor din Actul 1 (negustorul și fermierul ca referință):
  - boierul, arcașa, grăjdarul, crescătoarea și hangița;
  - Kaia în picioare, cu glaiva (după Kaia din Actul 1 și desenul autorului);
  - Ember e cel din Actul 1, stând cu șaua.
- Zimbracii sunt după desenul ales de autor (`Fangs&Honor Visual Novel/Actul 2/Personaje/Zimbrac`).
- Sunetele sunt cele ale Baumului: câmpurile, satul ziua și noaptea, muzica tavernei, încet, la han.

`python Tools/img/sat_imagini.py Surse/Satuc/<loc>.txt Assets/Art/Satuc/<Folder>` face imaginile din joc; vederile sunt în `Surse/Baum/sat.txt`.

**Credite**: 28,5 din cele 70 date de autor:
- harta, ziua și noaptea: 4;
- cele cinci zone, ziua și noaptea: 20;
- cei șase oameni: 4,5.
