# Interfața Actului 2: ce păstrăm, ce schimbăm, ce scoatem, ce adăugăm

Cerut de autor (18 decembrie 2026): interfața din afara luptei (satul, harta sectorului, drumul, tabăra), comparată cu cea din Actul 1. Interfața de luptă e deja făcută; restul trebuie să se potrivească cu ea. Ce scrie aici e direcția; ideile de design și alegerile de detaliu le face sesiunea (cu mână liberă, cel mult 50 de credite), notate în `jocul_nou.md`.

## Unde apare interfața

- **În sat** (harta satului → zonă → loc), ca în Actul 1. Jocul începe aici, cu cele două zile de rămas-bun.
- **Pe harta sectorului** (decis de autor, în `jocul_nou.md`): indicatorul lui Vale, drumul punctat, opririle de noapte.
- **Pe drumul văzut de aproape**: grupul care merge, cu fundalul în mișcare.
- **În tabăra de noapte**: focul, rațiile, rănile, poveștile.
- **În luptă**: deja făcută; restul interfeței trebuie să arate din aceeași familie (ardezie închisă, rame aurii, pânză albastră, rombul auriu, cristalul).

## Păstrăm din Actul 1

- **Butoanele pătrate din dreapta-sus, doar cu iconițe**: Inventar, Cartea, Meniu, Ecran complet. Numele apare la mouse; pe tabletă merg dintr-o atingere.
- **Numele locului**, sus la mijloc, pe o bandă.
- **„Înapoi”**, jos în dreapta, pe fiecare nivel (loc → zonă → hartă).
- **Tastele**: F pentru ecran complet, F2 pentru panoul de test, Esc pentru meniu, plus câte o tastă pentru inventar și pentru carte.
- **Dialogul întreg**: chenarul jos, plăcuța cu numele, portretele (personajul în dreapta, Vale în stânga), alegerile (cu derulare peste 3), săgeata „continuă”, medalionul cu fața vorbitorului când replicile stau peste o imagine, ochiul din colțul stânga-jos, care ascunde chenarul ca să se vadă imaginea.
- **Meniul** cu cele 6 butoane: Continuă, Salvează, Încarcă, Joc nou, Galerie, Opțiuni. Opțiunile: volumele, viteza animațiilor, mărimea cursorului, semnele misiunilor, ecranul complet.
- **Semnele misiunilor** deasupra personajelor și a locurilor: „!” auriu = misiune nouă, „?” auriu = de predat, „?” gri = în lucru.
- **Recompensele care urcă pe ecran** (monede, obiecte, încredere), cu auriu când primești, ca în Actul 1, și roșu când pierzi.
- **Monedele**: în sate, în sătuc și la Altaris tot se cumpără și se plătește.
- **Ecranul de magazin și de schimburi** din Actul 1 (două foi de pergament, marfa și rucsacul).
- **Panoul mic de anunțuri și întrebări** („ești sigur?”), cu butoanele de pergament, nu ferestrele browserului.
- **Cursorul** jocului.

## Schimbăm

- **Panoul lui Vale (viață, stamina, foame, sete) → panoul grupului.** Fețele celor din grup (până la 6), fiecare cu viața ei (inelul roșu, cu armura gri, ca în luptă) și cu iconițe mici pentru stări (rănit, otrăvit, obosit). Un clic pe o față deschide personajul în carte. Acum contează tot grupul, nu doar Vale.
- **Foamea și setea → rațiile** (decis de autor: o rație pe personaj pe zi, făcută din mâncare și băutură). Un singur contor: câte rații are grupul și pentru câte zile ajung, după câți sunt în grup. Se aprinde când ajung pentru puține zile.
- **Ceasul din stânga-jos → cadranul zi/noapte** făcut deja pentru luptă și drum (fereastra în semicerc, fără limbi și cifre), plus **data**: ziua, luna, anul. Calendarul (numele lunilor, anul) e de hotărât; până atunci, provizoriu.
- **Cartea**: pe lângă **misiuni** și **personaje** (descrierea, încrederea), și **abilitățile** fiecăruia, cu cele neînvățate (panoul grupului făcut deja ca o carte). Eventual și un **jurnal al drumului** (ce s-a întâmplat, zi cu zi).
- **Inventarul**:
  - rucsacul grupului, cu locuri în plus de la **șaua zimbracului** și de la cal (decis de autor: șaua dă loc în inventar);
  - echipamentul **fiecăruia** din grup, nu doar al lui Vale: arma, setul (cap, haină, pantaloni; cu tot setul, personajul arată altfel) și **nivelul armurii** (1–3);
  - rațiile și obiectele de luptă (poțiuni, pansamente, torțe) la vedere.
- **Panoul mic cu Dormi și Muncă → panoul taberei**: focul (cere lemne), rațiile (se consumă câte una de fiecare), oblojitul rănilor, cine adună lemne sau vânează (unii sunt mai buni la asta), poveștile de la foc.

## Scoatem

- **Taxa orcilor** și **datoria de blăni**: satul e liber.
- **Bara de foame și cea de sete** ale lui Vale (le iau locul rațiile).
- **Reputația satului**, cel puțin pe drum. De hotărât dacă rămâne doar în sate.

## Adăugăm

- **Harta sectorului** (decis de autor): indicatorul cu iconița lui Vale deasupra locului unde e grupul; un clic pe un loc de interes arată cât durează drumul (zile, ore) și câte rații trebuie; la pornire, drumul punctat, cu o iconiță la fiecare oprire de noapte, iar indicatorul merge pe el.
- **Mini-harta pe drumul văzut de aproape** (decis de autor): într-un colț, sus, timpul care curge și indicatorul care merge pe hartă.
- **Replicile de pe drum** (decis de autor): cât merge grupul, apare fața celui care vorbește, cu replica lui, fără să oprească mersul.
- **Vremea**: iconița ei (senin, ceață, ploaie ușoară, ploaie torențială), cu ce face la mouse, ca în luptă.
- **Evenimentele de pe drum** (decis de autor): un panou cu ce se întâmplă (de exemplu o haită de lupi) și opțiunile (fugi, luptă, altele, unele după cine e în grup).
- **Zilele până la convoi** (propus de Claude): un semn mic, care arată cam câte zile mai are armata orcilor până la Altaris. Dă tensiune drumului.
- **Animalele de călărie**: unde se vede că grupul merge pe jos, călare sau cu zimbracul (de exemplu o iconiță lângă indicator).

## Cum lucrezi

1. **Referințele**: interfața de luptă deja făcută (ca familie de stil) și piesele Actului 1 din folderul „Fangs&Honor Visual Novel”, la `Actul 1/Interfata` (Lupta, Meniu, Inventar, Cartea, iteme, Dialog, pe harta, Prologul), plus ce e în `CLAUDE.md` din repo-ul Actului 1, secțiunile 9 și 10 (interfața și dialogul).
2. **Întâi 3 schițe de așezare** pentru interfața din sat și de pe drum (unde stau panoul grupului, cadranul cu data, rațiile, monedele, butoanele, mini-harta, vremea, zilele până la convoi), trimise autorului. Până alege el una, lucrează la piesele comune: ramele, butoanele, iconițele, cadranul cu data.
3. Apoi, pe varianta aleasă: satul, harta sectorului, drumul, tabăra, cartea și inventarul, pe rând.
4. **Mână liberă** la idei de design și la alegerile de detaliu, notate în `jocul_nou.md`. Ce ține de poveste sau de reguli și nu e hotărât (calendarul, reputația în sate) rămâne provizoriu, marcat „de hotărât”.
5. **Credite**: cel mult 50 în total; soldul înainte și după.
6. **Commit și push** după fiecare parte, cu capturi: satul ziua și noaptea, harta sectorului, drumul, tabăra, cartea, inventarul.
