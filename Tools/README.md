# Tools

Unelte pentru personajele animate din oase (2D Animation, PSD Importer) și pentru fundalurile în mișcare. Stau în afara `Assets/`, deci Unity nu le compilează în joc.

## rig/: de la un desen la un PSB cu bucăți (Python)

Instalare: `pip install -r Tools/rig/requirements.txt` (numpy, Pillow, OpenCV).

1. `rig_grid.py desen.png grila.jpg [pas]` pune o grilă cu coordonate peste desen, ca să alegi oasele și contururile.
2. Scrii specificația desenului, `X.rig.json`: oasele, bucățile (rigide pe un os sau moi pe un lanț de oase), umplerile pentru părțile ascunse și ordinea de desenare. Formatul e descris la începutul lui `rig_cut.py`.
3. `rig_cut.py X.rig.json bucati/` taie desenul. Fiecare pixel vizibil ajunge într-o singură bucată. Unealta umple ce rămâne ascuns sub alte bucăți și verifică dacă bucățile puse la loc refac desenul.
   - O bucată se completează doar sub bucăți desenate deasupra ei. Altfel, completarea ar acoperi desenul.
   - O parte mare ascunsă, cum e coapsa din spate, se poate completa cu pixelii altei bucăți (`copy_from`): pânza coapsei din față, mutată de pe osul ei pe cel din spate, cu culoarea potrivită și margini line.
   - `copy_from` cu `offset` clonează de alături, de exemplu vesta de sub o mânecă. `include_empty` umple și fundalul dintr-o zonă: forma întreagă a coapsei, acolo unde desenul are un gol între picioare.
   - `extra` dă unei bucăți pixelii unei zone doar dacă sunt destul de deschiși la culoare (`min_luma`), de exemplu mâneca deschisă de lângă vesta închisă.
   - Cu o variantă aliniată a desenului (`sources`), o bucată poate lua doar pixelii care diferă de ea (`diff_with`, de exemplu pulpanele hainei față de varianta fără pulpane; `min_area` aruncă petele mici), iar alta își ia părțile ascunse din ea (`hidden_from`, de exemplu coapsele de sub pulpane). Merge și pe bucata „rest”, de exemplu tabardul de sub sforile lui Elian, dintr-un desen refăcut cu `img/umple_textura.py`; `polygon` o ține doar unde e corpul în spate, nu sub un topor din aer.
   - `feather` (`core` și `px`) estompează ce duce o bucată dincolo de miezul ei, de exemplu umbra unei sfori tăiată odată cu ea: peste altceva, umbra doar întunecă, fără să lase un petic de pânză.
   - `alpha_clean` scoate ceața aproape invizibilă din jurul unui desen și face opac un desen aproape opac.
   - `planes` pune îmbinarea unei bucăți moi pe o direcție aleasă. De exemplu, o pulpană care atârnă de centură urmează coapsa cu atât mai mult cu cât e mai jos.
4. `rig_pose.py bucati/ poza.png 0.5 os=grade ...` face o previzualizare rapidă, rigidă, pe magenta, ca să se vadă găurile.
5. `rig_mesh.py bucati/ X.rig.txt` face rețelele și greutățile pentru îndoirea moale. Scrie un singur fișier text pentru Unity, cu pânza, oasele, bucățile și rețelele.
   - La genunchi, gleznă și cot, îmbinarea e tăiată pe bisectoarea dintre cele două oase, ca laba să nu ia din gambă.
   - `blends` cu `pieces` țin o bucată legată doar parțial de un os.
6. `rig_psb.py bucati/ X.psb` scrie PSB-ul cu straturi și îl citește înapoi, ca verificare.

`rig_editor.py X.rig.json editor.html` face o pagină de editat contururile și oasele: îi faci dublu-clic și se deschide în browser, cu desenul și specificațiile înăuntru. Pagina conține desenul, așa că ține-o doar pe PC (în `_teste/`).
- Tragi de puncte și vezi pe loc, colorat, ce pixeli ajung în fiecare bucată.
- La „Oase” apare fiecare punct cu numele lui (umăr, cot, genunchi, călcâi...).
- „Salvează” scrie `X.rig.json`.

Numele punctelor vin din `labels` din specificații. Punctele care nu țin de oase, cum sunt călcâiul, talpa și vârful piciorului, sunt în `points`; mersul le folosește cu `@nume`.

`underlap` (în specificații): fiecare bucată intră câțiva pixeli sub bucățile desenate deasupra ei, ca la îndoire să nu apară cusături.

`haze_clean` (în specificații, `[alfa, lumină]`): scoate pixelii aproape transparenți și aproape albi, aburul lăsat de generator pe marginea desenului. Pe fundalul jocului, aburul se vede ca o pată alb-gri, de exemplu sub tivul șorțului lui Bram.

`rig_overlay.py X.rig.json bucati/ contur.png [scară] [x0,y0,x1,y1]` desenează conturul fiecărei bucăți și oasele peste desen. Ce s-a completat sub alte bucăți apare hașurat. Cu el verifici și corectezi contururile.

`rig_anim.py <comandă> ...` arată un mers sau un stat pe loc fără Unity: aceleași curbe ca `AnimBuilder` (din aceleași fișiere), bucățile îndoite cu greutățile din `.rig.txt`. Probată pe mersul lui Vale, Elian și Finn: curbele ies ca ale Editorului (sub 0,04°).
- `cifre`: pasul, viteza, cât se îndoaie genunchii, cât alunecă talpa; cu `--anim`, diferența față de clipul făcut de Unity;
- `foaie`, `cadre`, `gif`: cadrele buclei, pe o foaie, separat sau în mișcare;
- `incheieturi`: fiecare încheietură, mărită, la capetele mișcării ei;
- `drum`: oamenii pe drumul unei scene, cum îi vede camera jocului. Cu fișierul torței (`Surse/<Nume>/<nume>_torta.txt`) ca al optulea câmp al lui `--om`, torța arde în pumnul lui și luminează drumul și oamenii, ca în joc (`planse.py noapte`).

Lumina din `drum` e cea din joc, măsurată pe capturi (25 decembrie 2026): culoarea unei lumini 2D ajunge în shader așa cum e scrisă, fără trecerea în spațiul liniar prin care trece culoarea unui sprite, iar o lumină rotundă scade de la raza dinăuntru la cea din afară pe o curbă sRGB (la jumătate mai rămâne o cincime). Cine desenează cu bucăți din `rig_anim.py`: `Road`, `paint` și `blit` iau o matrice obișnuită; pentru torțe, `Canvas` în locul ei, și `point_light`.

`img_align.py original.png editat.png aliniat.png` aliniază o editare a desenului, de exemplu din AI, peste original, înainte să iei din ea părți ascunse.

`weapon_prep.py arma.png Arma.png --pommel x,y --guard x,y --tip x,y [--hilt-px N] [--offset x,y]` pregătește o armă pentru mână:
- lama culcată spre dreapta;
- pivotul unde o ține mâna;
- mărimea după mâner (de la măciulie la gardă), ca orice armă pregătită pentru aceeași mână să se potrivească la fel.

Scrie și un `.json` cu pivotul.

## img/: imagini generate (Python)

`umple_textura.py X.rig.json bucata,bucata desen_umplut.png --regions zone.json` reface pânza de sub bucățile date (de exemplu tabardul de sub sfori), din petice de țesătură de alături, nu printr-o pată întinsă.
- Umple întâi marginea, apoi spre interior, cu peticul cel mai potrivit din apropiere (`--search`; `--near` le preferă pe cele mai apropiate, ca lumina să rămână aceeași).
- `--regions` împarte pânza în zone (o dungă, rasa de lângă ea, brâul). Fiecare zonă se umple doar din ea însăși, deci dunga nu crește în tabard. `"source": false` nu ia o zonă drept model (frânghia brâului, sforile de care atârnă o cârpă), iar ce cade în ea se umple din rest. `"patch"` îi dă unei zone alt petic.
- `"fill": false` lasă neumplut ce cade într-o zonă (fierul unui topor, peste aer).
- `--light N` potrivește apoi lumina: luminozitatea generală a umpluturii se aduce la a pânzei din jur, pe vreo N pixeli, iar țesătura rămâne. Altfel, o gaură înconjurată de umbră se umple mai închis și arată forma lucrului ascuns când acesta se mișcă.
- `"copy"` copiază o dungă întreagă de mai încolo, cu marginile și cusăturile ei; cu `edge` îi urmează marginea măsurată, dacă dunga e puțin curbă.
- Rezultatul îl ia specificația ca sursă (`sources`), iar bucata de dedesubt își ia din el partea ascunsă (`hidden_from`).

`curata_desen.py in.png out.png --margin 4 [--denoise 5]` curăță o imagine pe fundal transparent înainte să intre în joc:
- face opac ce e aproape opac și scoate pixelii aproape invizibili de pe margine;
- scoate firimiturile desprinse de figură;
- cu `--denoise`, netezește granulația unei imagini salvate cu paletă de 256 de culori, păstrând marginile;
- o decupează cu o margine goală: la o figură întreagă, tălpile nu ating marginea, iar lovitura n-o ia drept tăiată.

`lumina_rotunda.py in.png out.png --margine 100,80 --lumina fx,fy,raza [--lumina ...] [--puncte ...]` întregește o lumină desenată (de exemplu în jurul unei mâini) pe care curățarea a lăsat-o zdrențuită sau pe care marginea desenului a tăiat-o:
- lărgește pânza cu pixeli goi, sus și la fel în ambele lături (nu jos: tălpile rămân pe loc);
- estompează lin, de-a lungul vechii margini, partea străvezie a luminii tăiate (figura rămâne);
- pune sub imagine, la fiecare lumină, o strălucire rotundă în culoarea ei: unde imaginea e opacă nu se schimbă nimic, iar unde e străvezie se vede strălucirea, așa că lumina pare întreagă și rotundă.

Scrie cu cât a crescut înălțimea (mărimea abilității, `parte`, crește la fel) și unde ajung în noua imagine punctele date (de exemplu `palme`).

`bara_viata.py [bara_plina.png] [bara_goala.png]` taie bara de viață a autorului (plină și goală) în piesele barei de deasupra luptătorilor: bara goală în spate, rama cu deschizătura străvezie deasupra, roșul vieții și griul armurii. Scrie unde e deschizătura, pentru joc (vezi `Surse/Interfata/README.md`).

`iconita_clepsidra.py out.png` desenează clepsidra aurie a butonului „Așteaptă” (provizorie, în stilul celorlalte iconițe).

`crop_alpha.py in.png out.png --height 512` taie o imagine cu fundal transparent pe ce se vede din ea și, opțional, o aduce la o înălțime. Un obiect generat (de exemplu torța) are astfel mărimea și pivotul lui, nu ale pânzei goale din jur.

`margine_stinsa.py in.png out.png --box x0,y0,x1,y1 [--lat 6] [--putere 0.45]` stinge o lumină de pe conturul unui desen, într-un dreptunghi: marginea se întunecă, cel mai mult chiar la contur. Pentru o lumină din spate care, când partea iese la vedere (cizma din spate a lui Elian, când vine în față), se vede ca o dungă deschisă.

`pumn_torta.py` face pumnul care ține torța, pentru un desen de mers sau de stat pe loc. Mâinile din desene sunt deschise, iar torța (o imagine separată, peste mână) părea că plutește lângă palmă.
- `pregateste spec.rig.json bucati/ os prefix --grip 0.55 --angle -40 --length px`: doar brațul cu mâna (bucata din `rig_cut`, fără corp în spate), pe gri, cu mânerul torței pus prin mână cum îl pune jocul (la `grip` din drumul de la încheietură la vârful osului, aplecat `angle` grade, cât `length` px), într-un pătrat mărit; plus masca mâinii. Se dau unui model de imagini (Nano Banana 3, cu masca): mâna se strânge pe mâner.
- Două mâini ale aceluiași om încap pe o singură foaie 16:9, lipite de marginea de sus, cu măștile lor (la Bram: amândoi pumnii, 0,75 credite); răspunsul se taie apoi înapoi în cele două pătrate. Foaia a mers la 2720×1530; la 3090 px cererea a dat eroare (poate nu din cauza mărimii).
- `extrage prefix raspuns.png pumn.png --wrist px`: răspunsul, scos de pe gri (`de_pe_gri.py`) și adus la pixelii desenului, doar în mască, cu marginea estompată; nu urcă pe antebraț mai mult decât banda de îndoire a încheieturii (`--wrist`, raza din rig), fiindcă pumnul se întoarce cu mâna. Lângă el, un `.json` cu locul pe desen și osul mâinii, pentru `PumnBuilder`.

`recoloreaza_umbra.py in.png out.png --box x0,y0,x1,y1 --mostra x0,y0,x1,y1 [--max-luma 90] [--umbra 0.85]` face dintr-o pată întunecată a unui desen pânza de alături: pixelii mai închiși decât pragul, dintr-un dreptunghi, iau culoarea medie a unei mostre de pânză, puțin mai închisă, cu lumina și umbra lor ca o textură slabă; forma și opacitatea rămân. Pentru umbra de sub tivul lui Elian, care atârna ca o dungă când cizma pleca.

`mask_ellipse.py in.png out.png --center x,y --radii rx,ry --below y` estompează, sub o linie, tot ce e în afara unei elipse, de exemplu ca să rămână doar puțin pământ la baza unui băț. Cutiile `--keep` rămân neatinse.

`split_alpha.py in.png prefix --join 10` desparte o imagine cu mai multe lucruri pe fundal transparent (de exemplu bălțile) în câte o imagine pentru fiecare. Stropii mai apropiați de un lucru decât `--join` pixeli rămân cu el.

`de_pe_gri.py in.png out.png [--cutie x0,y0,x1,y1] [--mare 700] [--par cutie]` scoate un desen de pe gri plin (128), cu marginea curată. Nano Banana 3 editează cel mai fidel, dar nu dă fundal transparent: imaginea pleacă pe gri și se întoarce pe gri. Fiecare pixel de margine e despărțit în cât e desen și cât e gri, iar culoarea lui o ia de la cel mai apropiat din interior, deci nu rămâne nicio dungă deschisă pe un fundal închis. `--cutie` ia o singură bucată dintr-o foaie cu mai multe, `--mare` aduce latura lungă la atâția pixeli, `--par` spune unde e păr (acolo orice gol dintre șuvițe e fundal), iar `--fara-gri`, că lucrul n-are gri al lui, deci orice gri e o gaură. E și modul, pentru `obiecte_poveste.py`, `pumn_torta.py` și `Surse/Baum/casa_finn/finn_vatra.py`.

`clean_haze.py in.png out.png` șterge aburul alb, aproape transparent, pe care GPT Image îl lasă uneori pe un fundal „transparent” (pixelii aproape transparenți și aproape albi).

`pregateste_interfata.py "<folderul Fangs&Honor Visual Novel>"` pune imaginile interfeței de luptă în `Assets/Art/Interfata`: piese din interfața Actului 1, fețe tăiate din portrete și imaginile generate (`Surse/Interfata/generate`), curățate de abur și tăiate la ce se vede. Taie și golul ramei ceasului într-o mască și scrie unde cad orizontul și raza discului. Ce, de unde și de ce: `Surse/Interfata/README.md`. Cu `fete` după folder, taie doar fețele (lista `FETE`), iar restul rămâne cum e. Cu `iconite`, pune doar iconițele de abilități făcute de autor (`iconita_*`, și cele ținute lângă personaj, în `Surse/<Nume>/`, de exemplu `roderick_iconita_lovitura.png`).

Cu `iteme` la sfârșit pune doar obiectele Actului 1 (`Iteme/`). Sub pixelii lor aproape transparenți erau ascunse culori aprinse, care ieșeau pe margine când imaginea se micșora (o dungă galbenă pe lama sabiei). Unealta le dă culoarea marginii; ce se vede rămâne neschimbat.

Cu `decor`, pune doar decorurile gravate ale panoului de jos (`decor_*`) și steagul lui.

`butoane_actiuni.py foaie.png <folder>` face cele trei butoane ale acțiunilor (Așteaptă, Schimbă locul, Fugi) din foaia autorului: scoate fondul alb-gri (o umflare de la margini peste pixelii deschiși și gri; din umbra de sub ele rămâne o umbră slabă) și o desparte pe coloanele goale în `ButonAsteapta.png`, `ButonSchimba.png` și `ButonFugi.png`.

`gravura_piatra.py sculptura.png out.png [--gri]` face ca o sculptură generată în piatră (ochiul de dragon) să se topească în ardezia panoului: îi potrivește piatra cu cea din `Panou/PanouLupta.png` (media și împrăștierea marginii) și îi estompează marginea într-un oval. Cu `--gri`, ia doar luminozitatea, în culoarea ardeziei, deci nu rămâne nicio urmă caldă.

`efecte_lumina.py` pregătește efectele luminii din luptă (puterile lui Elian) din imaginile generate din `Surse/Efecte/lumina`: lumina pe negru (raza, scutul, fulgerul, firul) cu negrul curat, tăiată și micșorată, firul estompat la capete, raza sus; urma arsă fără inelul nisipos de pe margine; semnul de orbit tăiat la 256 px; glaive-ul Kaiei și cuțitul de aruncat al lui Finn, desenele din Actul 1, tăiate la ce se vede; fumul lui Pas în umbră, alb, cu luminozitatea ca opacitate. Le pune în `Assets/Art/Efecte/Lumina/` (vezi `Surse/Efecte/lumina/README.md`).

`iconita_otrava.py [Sangerare.png] [Otrava.png]` face iconița stării „Otrăvit” (Cuțitul otrăvit al lui Finn): picătura sângerării, cu roșul făcut verde-gălbui, otrăvit; rama aurie și conturul rămân cum sunt.

`iconite_stari.py [folder]` desenează patru iconițe mici ale luptei, în relieful de bronz al celorlalte: `Pavaza.png` (cineva la adăpostul unui scut), `Pregatit.png` (lovitura pregătită cu o rundă înainte), `Ochit.png` (toporul de pe tăblița celui ochit) și `RanaGrea.png` (o inimă crăpată, legată cu pânză). Fără nume de folder, le pune în `Assets/Art/Interfata/Stari`. Provizorii, până alege autorul altele.

`pete_sange.py` scoate petele de sânge generate (`Surse/Efecte/sange/pete_*.png`, pe alb) în 12 imagini cu transparență (`Assets/Art/Efecte/Sange/Pata_*.png`): opacitatea din cât lipsește verdele, culoarea scoasă înapoi din alb, fiecare pată despărțită după formă, cu stropii ei.

`cazut_provizoriu.py Stat.png Cazut.png` face o imagine „căzut” **provizorie** (de hotărât, până o face autorul): desenul de pe câmp, culcat pe spate cu capul în spatele lui, puțin mai închis și mai gri. Scrie înălțimea imaginii față de el în picioare, pentru `Surse/lovituri.txt`.

`lovituri_act1.py idle.png atac.png lovit.png Atac.png Lovit.png` face imaginile de lovitură provizorii din pozele de luptă din Actul 1. Le pune pe o pânză cât cea mai înaltă dintre ele și statul în luptă, ca un fandat să rămână mai jos decât cineva în picioare, și scrie cât e pânza față de statul în luptă (ultimul număr din `Surse/lovituri.txt`).

### Satul (Baum)

**Discuțiile cu oamenii și misiunile** (`PovesteaSat`) se scriu în fișiere text, numite în `Surse/Baum/sat.txt` (`discutii=`, `misiuni=`); formatul e în capul lui `Surse/Satuc/discutii.txt` și `misiuni.txt`. O schimbare doar în cuvintele misiunilor nu cere satul din nou: `--file Tools/unity/SatBuilder.cs --entry SatBuilder.DoarMisiunile --args '["Surse/Baum/sat.txt"]'` scrie `Assets/Resources/Misiuni.asset` și atât.
- În specificația unei zone, `vorbeste=<personaj sau loc>|<nume>|<cine în discuții>` face omul (sau locul) bun de clic: un clic deschide prima lui discuție care ține acum.
- Discuțiile și opțiunile pot cere semne (`semn=`, `fara=`) sau o oră (`ora=21-5`).
- Efectele pot pune semne, porni misiuni și da sau lua rații, monede, viață și timp.

`sat_imagini.py <spec> <folder>` pregătește imaginile unei vederi din sat (harta, o zonă, o cameră) din specificația ei (de ex. `Surse/Baum/harta.txt`), ca în Actul 1:
- fundalul de zi și de noapte și fiecare piesă, la mărimea ei pe ecran (cel mult dublă);
- estomparea de jos, făcută direct în imagini, după rândurile de ecran;
- strălucirea pieselor la mouse, ziua și noaptea, și a contururilor fără piesă. Sunt scrise la mărimea de pe ecran, cu laturile împărțite la patru: sunt pete moi, deci mai mari nu se văd mai bine, iar așa Unity le comprimă (pe hărți țin de vreo zece ori mai puțin pe placa video);
- piesele de noapte puse exact peste cele de zi;
- geamurile luminate, cu forma lor, din harta de noapte.
- taie prim-planul (`primplan=`), adică bucățile de fundal care stau peste oameni, și lasă întregi variantele de fundal din orele `decupaj_ascuns=` (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude).
- conturul oamenilor cu care se poate vorbi (`<om>_contur`, cu `contur_oameni.py`): o margine moale pe silueta lor, care se vede puțin și fără mouse. Singur, fără să refacă restul imaginilor: `python Tools/img/contur_oameni.py Surse/Baum/sat.txt [vederi]`, apoi reconstrucția satului (făcut, 25 decembrie 2026; propus de Claude).

Mai poate face:
- o bucată decupată după contururi, cu fundalul de sub ea refăcut (rufele care se mișcă în vânt);
- stratul din față, de sub o linie (paralaxa);
- personajele;
- noaptea din zi, pentru locurile fără imagine de noapte.

Scrie și `asezare.txt`: unde stă fiecare imagine pe ecran.

`noapte_harti.py` e chemat de `sat_imagini.py` pentru hărțile mari (a sectorului și a Aldenorului), din rândurile lor (pasul V1, 25 decembrie 2026; propus de Claude):
- noaptea mai albastră și mai închisă (`noapte_albastra=`), cu focurile (`arde=`) și numele pictate (`lizibil=`) păstrate și cu geamurile caselor, dacă sunt pictate aprinse, stinse (`stinge=`);
- luminițe în orașe și la hanul fiecărui sat (`geamuri=`), aceleași de fiecare dată;
- un defect pictat, acoperit cu ce e în jurul lui, ziua și noaptea (`curata=`).

Imaginile din `Surse/` rămân neatinse. Peticele de la `fundal_dupa=` trec prin aceeași noapte.

`sat_efecte.py` face imaginile mici ale satului:
- fumul, lumina caldă, umbra de sub un om, umbra norului;
- o pasăre în zbor (3 poziții), un liliac (2);
- sătenii, căruța și găinile, tăiați din foile generate;
- frunza.
- `ceata.png`: pata albă a ceții de dimineață (făcut, 25 decembrie 2026, în tura de noapte; propus de Claude).

`moara.py` desparte aripile morii de turn și face crucea întreagă a aripilor, văzută din față, din aripa cea mai curată. Scrie și transformarea planului, ca aripile să se învârtă în perspectiva desenului.

`moara_zona.py` decupează aripile morii din imaginea zonei morii (Actul 1), ca să se rotească peste turnul din imaginea fără aripi făcută cu Seedream (`moara=` cu piesa `-` în `SatBuilder.cs`). Contururile aripilor, golurile dintre ramă și pânză, brațele și discul din mijloc sunt trase de mână în `Surse/Baum/moara/aripi_contur.txt`; marginea exactă o găsește unealta pe desen. Noaptea aripile au aceeași formă, cu culorile de noapte.

`act1_zona.py <clona Actului 1> <zona> [--peste]` face ciorna unei zone din satul Actului 1: descarcă de pe site imaginile zonei și ale locurilor ei, personajele și piesele de pe hartă (în `Surse/Baum/<zona>/`) și scrie specificațiile vederilor din `locations.json`, `aranjare/` și `npcs.json`, cu sunetul Actului 1 ca notă. Viața se adaugă de mână după ea. Clona Actului 1 e doar citită.

`sat_editor.py <spec vedere> <pagină.html>` face o pagină, ca editorul de contururi al personajelor din oase, în care autorul așază personajele unei vederi, trasează contururile găinilor și ale porumbeilor (`curte=`) și desenează drumurile oamenilor (`drum=`), cu doi săteni de probă pentru mărimea lor jos și sus. Pe o hartă, piesele caselor sunt puse peste harta goală. Ce face salvează ca `<vedere>.aranjare.txt`, pe care `sat_imagini.py` și `SatBuilder.cs` îl citesc peste specificație. Pagina conține imaginile, deci ține-o pe PC (`_teste/`).
- Cu `--contururi`, pagina e doar pentru contururile locurilor (`contur=`), de exemplu hotarele sectoarelor pe harta Aldenorului.
  - Punctele se trag. Cele lipite de ale vecinului (hotarul comun) se mută împreună; cu Alt ținut, doar ale lui.
  - „Desenează din nou” e un creion: ții apăsat și tragi, sau dai clic după clic. Un punct pus lângă colțul unui vecin se lipește de el.
  - Se salvează doar contururile schimbate. Ele trec peste cele din specificație; unul nou intră doar dacă locul lui are `loc=`.

`iconite_actul2.py` taie iconițele interfeței Actului 2 (afară din luptă) din foile generate după iconițele luptei (`Surse/Interfata/Actul2/iconite_gen_*.png`) în `Assets/Art/Interfata/Iconite/`, și plăcile noi (cartușul orei, banda numelui) în `Assets/Art/Interfata/Panou/`. Cu `luna`, face doar semnul nopții senine din luptă, `Assets/Art/Interfata/Vreme/SeninNoapte.png`: luna din `Obosit.png`, fără cele două litere.

`benzi.py [folder]` face benzile butoanelor (24 decembrie 2026: banda albastră era pe prea multe butoane) în `Assets/Art/Interfata/Panou/`, din imaginile generate păstrate în `Surse/Revizie25dec/butoane/generate/`: `BandaAlegere.png` (sulul de pergament, pentru opțiunile unui eveniment), `BandaFapta.png` (cureaua de piele cu capete de bronz, pentru butoanele care fac ceva) și strălucirea de sub mouse a celor trei benzi (`BandaSub.png`, `BandaAlegereSub.png`, `BandaFaptaSub.png`: doar strălucirea, cu 24 px în jurul benzii). Capetele rămân cum sunt pictate. Mijlocul, pe care jocul îl întinde (9-slice, bordura 140, ca la `Banda.png`), e refăcut din secțiunea benzii, din petele ei moi și din grăuntele ei, ca întinderea să nu se vadă. Tot aici e `felie()`, banda desenată cum o desenează Unity; cu ea, `Surse/Revizie25dec/butoane/machete.py` face probele din `_teste/revizie/butoane/`. Rețeta și măsurile sunt în `Surse/Revizie25dec/butoane/README.md`.

`trecatori.py [--proba x.gif]` taie sătenii care se plimbă din foile generate (`Surse/Baum/harta/trecatori_gen_*.png`) și le găsește mersul pentru shaderul `FangsHonor/Mers`: unde se despart picioarele, cât vine fiecare talpă spre mijloc, șoldul și banda picioarelor (`Assets/Art/Baum/Efecte/trecatori.txt`). Cu `--proba`, un GIF cu toți mergând pe loc.

`aliniaza.py original.png editata.png iesire.png` pune o imagine editată de un model (care i-a schimbat proporțiile sau a mutat-o puțin) exact peste originalul ei. Folosește colțurile asemănătoare (ORB) și ignoră părțile schimbate (RANSAC). Merge și pentru o noapte pictată altfel decât ziua ei (coliba ierbăresei): la o imagine întreagă, mutarea scade treptat spre margini, ca să nu rămână o fâșie goală.

`noapte_din_editare.py zi_veche.png noapte_veche.png zi_noua.png noapte_noua.png` face noaptea unei imagini de zi editate, fără o generare nouă (așa s-a mutat poarta lui Baum pe harta Sectorului 7). Unde ziua nouă diferă de cea veche, ia ziua nouă întunecată ca noaptea din jur; culorile sunt învățate din perechea veche, pentru fiecare loc schimbat. În rest rămâne noaptea veche. Flăcările (făcliile) rămân aprinse, cu o lumină caldă în jur.

`lipeste_bucata.py mare.png bucata.png x0,y0,x1,y1 iesire.png` lipește înapoi o bucată dintr-o imagine mare, repictată de un model (așa s-a făcut sectorul lui Baum pe harta Aldenorului). Bucata e pusă întâi exact peste cea veche (`aliniaza.py`), apoi marginile ei se pierd treptat, ca să nu se vadă lipitura.

`aldenor_mozaic.py baza.png iesire.png bucati.txt` face harta Aldenorului din bucăți repictate (cerut de autor): baza e mărită de două ori, apoi fiecare bucată e pusă exact peste locul ei, cu marginile pierdute treptat. Ce trebuie să rămână ca pe bază (numele tăiate de margini) se pune înapoi la sfârșit.

`baum_aranjare.py` face o pagină (`_teste/baum_aranjare/baum_aranjare.html`), cerută de autor, în care el aranjează Baumul pe harta Sectorului 7. Clădirile sunt piesele hărților Baumului văzute de aproape, puse inițial unde sunt acum pe hartă. Pe pagină autorul:
- mută clădirile, le mărește, le întoarce, le dublează sau le scoate;
- trage zidurile de lemn, bucata unde zidul e căzut și turnurile de pază.

„Salvează” dă `baum.aranjare.txt`, cu pozițiile în pixelii hărții de 1920×1080, iar „Imaginea” dă o imagine a aranjării. Din ele se pictează Baumul din nou. Pagina conține imaginile, deci ține-o pe PC.

`sector7_compune.py` scoate tabăra militară de pe harta Sectorului 7 (a Baumului) și mută castelul de pe stâncă, ziua și noaptea, din editarea modelului. Restul hărții rămâne neatins (detaliile în capul fișierului).

`stinge.py intrare.png iesire.png x0,y0,x1,y1 ...` stinge luminile calde (foc, felinar, geam aprins) din zonele date ale unei imagini de noapte (în părți din imagine). Pixelii mai calzi primesc tonul rece al nopții, la aceeași luminozitate, cu marginea zonei moale. Așa a rămas stins Turnul tăcut pe harta Sectorului 6, unde modelul aprinsese un foc.

**Sătucul refăcut „ca Baumul”** (24 decembrie 2026; planul e în `_teste/revizie/date/satuc_plan.md`, ce s-a făcut în `Surse/Satuc/nou/README.md`). Uneltele de mai jos nu ating nimic din joc și nu schimbă nicio imagine sursă.

`masoara_baum.py <imagine> ... --tip zona|noapte|noapte_luminata|harta|harta_noapte|piesa|piesa_noapte|om [--scara 0.30]` măsoară o imagine nouă față de Baumul din Actul 1 și spune, cifră cu cifră, dacă e în intervalele lui:
- ziua: luminozitate, culoare, pixeli foarte saturați, claritate la mijloc, cât de moale e banda de jos, cât roșu are;
- noaptea: luminozitate, roșu față de albastru, lumini calde;
- la o piesă, pe pixelii ei, la mărimea de pe ecran (`--scara`, ca în `piesa=`); la un om, și cât din contur e străveziu (halou).

Intervalele sunt scrise în unealtă (`ETALON`), măsurate pe imaginile din `Surse/Baum`; `--etalon` le măsoară din nou. Iese cu 1 dacă vreo cifră e în afară, ca un pas de lucru să se poată opri singur.

`potoleste_zona.py intrare.png iesire.png [--pe-cladire x0,y0,x1,y1 | --decupaj x0,y0,x1,y1] [--auto] ...` aduce o zonă lângă zonele Baumului, fără nicio generare:
- strânge cadrul pe clădire (`--pe-cladire`: clădirea umple 82% din înălțime, ca în Baum) și scrie fereastra, ca noaptea să fie tăiată la fel;
- `--auto` caută cea mai mică potolire (estompare măruntă, saturație, lumină) cu care imaginea intră în intervale; `--sigma`, `--saturatie`, `--luminozitate` le dau de mână;
- `--fara-rosu` împinge roșul spre brun; `--ascute K` ridică puțin detaliul unei imagini mai moi decât perechea ei;
- `--jos` estompează josul, ca prim-planul Baumului (`--jos -` îl lasă cum e);
- `--noapte` stinge luminile calde ale unei imagini de noapte și o răcește până la cifrele fierăriei.

`taie_piesa.py <ieșire> --spec <harta.txt> --loc <id>` (sau `--harta`, `--noapte`, `--contur`) taie o clădire dintr-o hartă pictată dintr-o bucată, după conturul locului, ziua și noaptea, cu marginea moale (`--pana`) sau zdrențuită (`--zdrente`), și scrie rândul `piesa=` care o pune exact peste locul ei. Dă și bucata de pornire pentru o piesă trecută printr-un model.

`noapte_ca_baum.py zi.png noapte.png --reteta <rețeta.txt>` (sau `--pereche <zi Baum> <noapte Baum>`) face noaptea unei imagini de zi noi, exact peste ea, cu culorile, tonurile și contrastul învățate dintr-o pereche zi–noapte a Baumului (zona tavernei, piesa tavernei). Întâi scoate soarele din zi, apoi recolorează:
- `neteda=<poligon>` aduce la aceeași lumină un acoperiș, o curte, un horn pe care soarele le împarte în două; `egal=<A> ~ <B>` aduce un perete însorit la lumina altuia; `petic=` și `linie=` șterg umbrele subțiri;
- geamurile și felinarele aprinse ziua le găsește și le stinge singură; `geam=` și `nu-geam=` corectează;
- cerul merge până la linia dealurilor, iar `departe=<poligon>` face din dealuri și copaci siluete închise; un cer plumburiu se trage de mână, cu `cer=<poligon>`;
- `--verifica <imagine>` arată pe zi tot ce a găsit. Merge și pe o piesă cu fundal străveziu.

Rețeta stă lângă imagine (`Surse/Satuc/nou/zone/han_noapte.txt` e exemplul întreg). Cifrele nu prind petele și muchiile arse: fiecare noapte se privește și luminată de două ori, la 1:1.

`noapte_luminata.py noapte.png iesire.png --zi zi.png --textura <ziua fără soare> --lumini <lumini.txt>` aprinde un loc cât e deschis (hanul, 18–23), ca taverna luminată a Actului 1. În fișierul de lumini, câte un rând: `geam=` (un geam aprins), `cade=` (lumina care cade pe o masă, o treaptă, un stâlp), `fara=` (ce rămâne neluminat, în față), `din=` (lumina luată dintr-o altă imagine care stă exact peste cadru). Restul imaginii rămâne pixel cu pixel noaptea. Textura o scrie `noapte_ca_baum.py --textura`. Exemplu: `Surse/Satuc/nou/zone/han_lumini.txt`.

`noapte_culori.py zi.png noapte.png iesire.png --reteta <rețeta.txt>` e pasul al doilea al nopții, după `noapte_ca_baum.py`. Fără el, totul iese gri-albastru, „ca sub brumă”. Citește dintr-o pereche zi–noapte a Baumului ce nuanță ia noaptea fiecare culoare de zi și o pune pixel cu pixel: iarba verzuie, lemnul și frunzele brune. Tot în rețetă se sting petele de soare rămase (`ridica=`, `potoleste=`), se face apa (`apa=`) și se ridică lucirile (`sclipiri=`). La sfârșit spune cât din imagine e verde sau brun, lângă aceeași cifră a perechii. Exemple: `Surse/Satuc/nou/zone/han_noapte_culori.txt` și `Surse/Satuc/nou/harta/harta_goala_noapte_culori.txt`.

`noapte_din_model.py model.png noapte.png --reteta <rețeta.txt> --forma <ziua.png>` e cealaltă cale: noaptea vine de la un model, fiindcă sunt mai multe piese pe o singură foaie sau fiindcă animalele trebuie culcate. Taie piesa din foaie, o pune exact peste zi și îi dă lumina, contrastul și culorile perechii din Baum. În rețetă se șterg umbrele de zi (`neteda=`), se acoperă sau se mută ce a greșit modelul (`clona=`, `muta=`), se pun la loc steagurile pierdute (`din-zi=`) și animalele care stau în picioare și noaptea (`animal=`). Exemplu: `Surse/Satuc/nou/harta/piesa_grajduri_noapte.txt`.

`umbra_zilei.py zi.png zi_fara_umbra.png --reteta <rețeta.txt> [--verifica v.jpg]` scoate umbra pe care soarele o lasă ziua pe un zid, pe un acoperiș sau pe pământ. Noaptea ea n-are de unde să vină, dar rămâne în poză, cu margine dreaptă, iar cifrele din `masoara_baum.py` nu o prind. Merge singură, pe ziua din care se face apoi noaptea, sau din rețeta lui `noapte_din_model.py`, cu aceleași rânduri:
- `umbra=<regiunea>|<umbra>` ridică partea umbrită exact cât a scăzut lumina peste marginea umbrei; marginea o caută singură, la câțiva pixeli în jurul liniei trase;
- `ca-lumina=<A> ~ <B>` dă unui loc lumina și culoarea altuia, din același material (o pantă de acoperiș bătută de soare, lângă cea umbrită);
- `acopera=` pune peste o pată pământul sau lemnul de alături; `doar=`, cu `--peste veche.png`, ia dintr-o noapte refăcută numai locul îndreptat.

La fiecare umbră scrie de câte ori era mai luminoasă partea dinspre soare și cât a mai rămas; ținta e cel mult 1,35, ca pe acoperișul tavernei din Baum. Exemple: `Surse/Satuc/nou/zone/han_noapte_umbre.txt` și `Surse/Satuc/nou/harta/piesa_conac_noapte.txt`.

`termina_zona.py generata.png zona.png --reteta <rețeta.txt> [--verifica v.jpg]` face, din imaginea unui loc văzut de aproape, așa cum vine de la model, imaginea din joc (1920×1080). Fără nicio generare, loc cu loc, după rețetă:
- acoperă sau copiază (`clona=`, `copiaza=`, și în oglindă), umple, luminează, stinge, schimbă culoarea unui loc; `brun=` întoarce spre brun roșul pe care Baumul nu-l are;
- pune ce lipsește: un căpăstru atârnat în cui (`capastru=`), o urmă de cizmă în noroi, veche sau proaspătă (`urma=`);
- scoate prim-planul din focalizare (`estompeaza=`), ca în Baum;
- la sfârșit, pentru toată imaginea, `adancime=` face umbrele mai adânci, iar `claritate=`, `saturatie=` și `lumina=` o aduc la cifrele Baumului, pe care le și scrie;
- după toate, `arbori=`, `coroana=` și `ruginiu=` trec copacii din zare în toamnă (`toamna.py`, mai jos).

Exemple: `Surse/Satuc/nou/zone/grajduri_zi.txt` și `tarc_zi.txt`.

`noapte_zona.py model.png noapte.png --zi zona.png --reteta <rețeta.txt> [--verifica v.jpg]` e `noapte_din_model.py` pentru un loc văzut de aproape: noaptea vine de la model, peste ziua noastră, iar unealta o pune exact peste zi și îi dă lumina și culorile perechii din Baum. Cerul rămâne cum e. În rețetă:
- `umbre-zi=` ridică toate umbrele soarelui dintr-un loc deodată, citind din zi unde e umbră; `umbra=`, `ca-lumina=` și `acopera=` sunt ale lui `umbra_zilei.py`;
- `din-zi=` ia un loc din ziua noastră, cu culorile nopții, când modelul a pus ceva de la el (un horn străin); `cer-nou=` și `stele-doar=` repară cerul; `din-imagine=` ia un loc dintr-o altă generare;
- `fara-umbra=` șterge, la sfârșit, ce a mai rămas din umbra unui animal sau a unui copac pe iarbă (și o dungă de soare uitată), fără să atingă ce e deja luminat;
- `curba-loc=` lasă blana unui animal brună și noaptea, ca vacile Baumului; `genunchi=fin` păstrează firele unei coame în lumină;
- `animal=`, cu `din-zi=` și `restul=`, face **a doua noapte** a aceluiași loc, fără credite: animalele stau ca ziua, iar restul e pixel cu pixel cealaltă noapte;
- `trepte=<poligon>|de la:la …` dă unui loc treptele de lumină scrise de mână (și la capătul unui `animal=`), când modelul i-a șters petele, ca la calul sur;
- `desen=` și rândurile de lângă el limpezesc o noapte moale (`desen_din_zi.py`), iar `toamna=<rețeta zilei>|0.5` trece în toamnă copacii ei (`toamna.py`); amândouă sunt mai jos.

Exemple: `Surse/Satuc/nou/zone/conac_noapte.txt` și `grajduri_noapte_devreme.txt`. Umbrele rămase se văd doar cu `--verifica` (noaptea luminată de două ori).

`zi_sub_noapte.py zi.png noapte.png iesire.png --reteta <rețeta.txt> [--devreme noapte_devreme.png --verifica v.jpg]` face ziua care se vede pe sub noapte cât timp noaptea nu e deplină: ziua noastră, cu animalele deja la locurile lor de noapte. Fără ea, la ora la care se mută animalele, ele s-ar vedea duble sau cerul s-ar stinge într-o clipă. Intră în specificație ca `varianta_fundal=<imagine>|21|5|zi`. În rețetă:
- `animal=` leagă animalul din noapte de același animal din zi, de la care ia lumina și culorile;
- `loc=` șterge umbra lui de zi; `pamant=` spune unde e pământul; `umbra=` spune unde cade ziua umbra unei clădiri, ca pământul de sub animalul plecat să fie umplut și în umbră, și la soare; `neatins=` ține gardul din față cum e ziua.

Cu `--devreme` și `--verifica` arată locul la 20:59, 21:00, 21:30 și 22:00. Exemplu: `Surse/Satuc/nou/zone/grajduri_sub_noapte.txt`.

`nori_pe_cer.py <rețeta.txt> [locuri]` face cerul de ploaie al locurilor din sate: un petic de nori (din `Tools/fundal/cer_ploaie.py`), tăiat după copaci, coame și hornuri, pe care jocul îl pune peste imaginea locului când plouă (`Surse/Baum/nori.txt`; `cer_ploaie.png` în dosarul locului, pe care `SatBuilder.cs` îl ia singur, `cer_ploaie_noapte.png` unde tabloul de noapte are alți copaci, `cer_ploaie_vz1.png` unde locul are alt tablou între anumite ore ale zilei). Linia zării și ce nu e cer se dau din rețetă; frunzele și vârfurile de brad se deosebesc singure, după cât sunt de închise și de arămii, iar marginea unui horn sau a unei coame se strânge singură până la piatră.

`desen_din_zi.py --proba <imagine>@x0,y0,x1,y1 ...` e **proba de claritate**: spune dacă o imagine e moale, adică pare o poză mică, mărită. Modelul întoarce uneori așa ceva, iar `masoara_baum.py` nu o prinde. Compară contrastul de sub un pixel cu cel de unu–trei pixeli, pe clădire (cutia de după `@`): sub 0,9 e moale; nopțile Baumului au 0,95–1,30. Nu schimbă nimic și iese cu 1 dacă vreuna e moale. Se dă la orice imagine nouă, lângă perechea ei din Baum.

`desen_din_zi.py noapte.png iesire.png --zi zi.png` limpezește o noapte moale fără să o ascută: ia din ziua peste care stă exact firul de pai, fibra lemnului și grăuntele pietrei, atât cât îi lipsește în fiecare loc. Nu apar margini albe, iar ce e în afara focalizării rămâne așa. De obicei se cheamă din rețeta lui `noapte_zona.py`:
- `desen=<cât>` pornește totul; `desen-cat=` dă altă măsură unui loc (mai puțin pe paie);
- `desen-fara=` sare peste ce arată altfel noaptea (un animal mutat, jarul din vatră); `desen-din=` ia grăuntele pământului dintr-un petic curat, acolo unde ziua stătea un animal.

Exemple: `Surse/Satuc/nou/zone/posta_noapte.txt` și `grajduri_noapte.txt`.

`toamna.py intrare.png iesire.png --reteta <rețeta.txt> [--noapte zi.png --cat 0.5]` trece copacii din zare în toamnă, coroană cu coroană: `arbori=` e conturul lor, `coroana=` dă fiecăreia nuanța frunzei luminate și a celei din umbră (sau o lasă verde), iar `ruginiu=` pune pete pe un deal împădurit. Schimbă numai copacul de sub ceață; cerul și câmpul rămân. Noaptea citește locurile din imaginea de zi și face schimbarea pe jumătate. De obicei se cheamă din rețetele lui `termina_zona.py` și `noapte_zona.py`. Exemplu: `Surse/Satuc/nou/zone/tarc_zi.txt`.

`om_la_loc.py desen.png om.png --reteta <rețeta.txt> [--verifica v.jpg] [--cifre]` aduce un om desenat la locul unde stă, fără nicio generare: fața și hainele rămân cele din desen. Rețeta se face rând cu rând:
- haina: `alege=` găsește o stofă după conturul și nuanța ei, `vopseste=` îi schimbă culoarea și îi lasă cutele și petele; `romb=` coase semnul regatului;
- trupul: `brat=` îndoaie un braț, `scoate_randuri=` așază un om la masă, `sterge=` și `adauga=` scot sau aduc un lucru;
- locul: `lumina=` (de unde vine și ce culoare are), `contur=` (marginea aprinsă), `jos=` (picioarele, mai stinse, lângă pământ);
- un animal dintr-o imagine cu fundal: `decupeaza=` îl scoate, `punte=` îi întregește picioarele pe care le acoperea un gard;
- un portret: `taie=` îl încadrează, `curata=` și `tusa=` îl fac bun la mărire, iar emoțiile sunt câteva rânduri `trage=`, `mareste=` și `linie=` peste același portret.

`ca=<altă rețetă>` cheamă întâi rândurile ei: hainele unui om sau lumina unui portret se scriu o dată. `--cifre` spune numerele față de oamenii Baumului. Exemple: `Surse/Satuc/nou/oameni/` și `Surse/Satuc/nou/portrete/`.

`om_din_bucati.py <rețeta.txt> om.png [--cifre] [--pana_la <bucata>] [--panza]` face o poză nouă a unui om din bucăți tăiate din desenele lui, fără nicio generare: capul și spatele dintr-unul, picioarele din altul. Fața, părul și hainele rămân ale lui. Bucățile se pun una peste alta, prima dedesubt:
- o bucată: `bucata=<nume>|<imagine>[|oglinda]`, tăiată cu `decupaj=`; pe ea merg toate rândurile lui `om_la_loc.py` (haina vopsită, lumina);
- cum se îndoaie: `plasa=` întinde un braț sau un arc după puncte, `aplecare=` pleacă trupul, `intoarce_cap=` întoarce și apleacă fața;
- cum stă: `pus=` o mută, o mărește și o rotește, `umbra=` îi pune umbra peste ce e dedesubt, `taiat_de=` o ascunde în spatele a ceva;
- după `gata`, rândurile se fac pe omul întreg: lumina locului, umbra de jos, conturul.

E nevoie de un desen din unghiul cerut: Tessa se vede din spate fiindcă are un astfel de desen, la tabără. Exemple: `Surse/Satuc/nou/oameni/arcasa_tinte.txt`, `crescatoare_gard.txt`, `grajdar_masa.txt`.

`previzualizare_loc.py <loc.txt> iesire.png --ora 18:50 [--semne dar_promis] [--detaliu x0,y0,x1,y1]` arată un loc cum îl arată jocul la o oră și cu anumite semne ale poveștii puse: fundalul orei, oamenii de atunci cu umbra lor, noaptea venită treptat, ce stă în fața lor. Merge și pe locurile Baumului (`--fara-umbre`, fiindcă acolo n-au). Cu `--umbre` scrie rândurile `umbra_om=` ale unui loc nou (`Surse/Satuc/nou/integrare.md`, 2.2).

`stele_din_baum.py noapte.png iesire.png --reteta <rețeta.txt>` pune pe cerul unei nopți noi stelele mărunte ale unei nopți din Actul 1, luate de acolo una câte una (`cer=`, `din=`, `cate=`). E pentru fâșiile înguste de cer, unde `noapte_ca_baum.py` pune puține și cu halou. Exemplu: `Surse/Satuc/nou/harta/harta_goala_noapte_stele.txt`.

`piesa_luminata.py piesa_noapte.png iesire.png --zi piesa.png --lumini <lumini.txt>` e `noapte_luminata.py` pentru o piesă de pe hartă: aprinde geamurile și felinarele ei, iar în rest o lasă pixel cu pixel. Exemplu: `Surse/Satuc/nou/harta/piesa_han_lumini.txt`.

`curata_piesa.py intrare.png iesire.png --reteta <rețeta.txt> [--verifica v.jpg]` îndreaptă o imagine de zi (o piesă sau o hartă goală), loc cu loc, în ordinea din rețetă:
- acoperă ce a pictat modelul în plus cu ce e alături (`clona=`) sau îl șterge (`sterge=`);
- aduce ceva dintr-o altă imagine: același loc dintr-o variantă a hărții (`petic=`) ori o tufă, un pietroi, un smoc (`planteaza=`);
- schimbă culoarea unui loc (`nuanta=`, `roteste=`), stinge așchiile prea deschise sau verzui (`potoleste=`, `verzui=`) și trage luciul bălților spre al celor din Baum (`balta=`);
- la sfârșit, ridică contrastul mărunt până la o claritate cerută (`claritate=`) și spune cifrele față de Baum.

Exemple: `Surse/Satuc/nou/harta/harta_goala.txt` și `piesa_tarc.txt`, de lângă ea.

`tusa_din_baum.py intrare.png iesire.png --reteta <rețeta.txt> [--verifica v.jpg]` e pentru pământul prea neted, care iese ca o peluză. Ia din hărțile Baumului doar detaliul mărunt (smocuri, bulgări, pietricele) și îl coase peste imaginea nouă, iarbă peste iarbă și pământ peste pământ. Culorile și lumina rămân ale imaginii, iar copacii, gardurile și animalele nu sunt atinse. Exemplu: `Surse/Satuc/nou/harta/piesa_tarc_tusa.txt`.

`pajiste_din_baum.py intrare.png iesire.png --reteta <rețeta.txt> [--verifica v.jpg]` reface pajiștile unei hărți din iarba hărților Baumului (cam un minut). E pentru iarba pe care modelul o face din cocoloașe în relief: lumina largă și culoarea locului rămân, iar tot ce e mărunt vine din Baum:
- `iarba=` spune de unde se ia iarba liniștită și la ce mărimi, `pajiste=` unde se pune, `pastreaza=` ce nu se atinge (copaci, garduri, tufe);
- `fire=` risipește fire și smocuri, `presara=` pietricele în grămezi lângă pietre, `palc=` pietricele de-a lungul unui gard sau al unui drum;
- `piatra=` taie o piatră din harta Baumului, după conturul ei, iar `pune=` o așază, cu iarba de la poale;
- `muta=` duce un loc în alt loc al hărții, și în oglindă; `clona=` și `planteaza=`, ca la `curata_piesa.py`.

Drumurile, curțile și tot ce e în afara poligoanelor rămân pixel cu pixel. La sfârșit scrie, pentru fiecare pajiște, câți pixeli deschiși și cenușii are, lângă cifrele Baumului. `--pietre foaie.png` arată pietrele tăiate, mărite. Exemplu: `Surse/Satuc/nou/harta/harta_goala_pajiste.txt`.

`margine_curata.py intrare.png iesire.png [--strange 1]` scoate dunga albicioasă pe care modelul o lasă uneori pe conturul unei imagini cu fundal străveziu: doar pixelii de margine mai deschiși și mai spălăciți decât interiorul de lângă ei își iau culoarea de la el. Firele de păr rămân neatinse. După ea vine `curata_desen.py`.

`sat_piese.py <harta.txt> --pagina <pagină.html>` face pagina în care piesele unei hărți se mută și se măresc peste harta goală (editorul satului le arată lipite în fundal); „Salvează” dă rândurile `piesa=`. Cu `--imagine <fișier>` (și `--noapte`) scrie harta compusă ca în joc, cu estomparea de jos: o probă, fără Unity.

`plansa_baum.py iesire.jpg "<eticheta>=<imagine>@<tip>" ...` face o planșă de comparație: fiecare imagine cu cifrele ei dedesubt, verzi dacă sunt în intervalul Baumului și roșii dacă nu. `#x0,y0,x1,y1` după imagine arată doar o bucată (un detaliu 1:1).

## fundal/: straturi de fundal care se repetă (Python)

`tile_h.py in.png out.png` face un strat să se repete fără cusătură pe orizontală.
- Suprapune capetele imaginii și le îmbină pe drumul unde diferă cel mai puțin, cu margini line. La un strat transparent, tăietura trece mai ales prin golurile dintre copaci.
- `--search 0.8` folosește doar partea din imagine (cel puțin 80% din lățime) ale cărei capete se potrivesc cel mai bine. Lasă afară, de exemplu, un tufiș tăiat de marginea imaginii.
- `--feather` lat, de exemplu 120, dă o îmbinare foarte lină, bună la straturile îndepărtate, în ceață.
- `--low 12` îmbină în două benzi. Ce e lent (ceața, lumina, culoarea; un blur de atâția pixeli) trece uniform de la un capăt la celălalt pe toată suprapunerea, iar ce e fin (iarba, copacii) se îmbină pe tăietură, ca înainte. Așa, o ceață mai deasă la un capăt nu mai apare ca o dungă la fiecare repetare, iar iarba nu se încețoșează. Folosit la câmpie: 12 la mijloc, 25 la departe (la 12, copacii mari se văd ca niște pete).
- `--flatten` scoate o diferență de lumină de la stânga la dreapta, de exemplu un cer mai luminos într-o parte. `--cols` și `--crop` taie coloane sau rânduri înainte, iar `--check` scrie stratul de două ori, alăturat, ca să vezi îmbinarea.

`trecere.py out.png a.png b.png [c.png ...]` lipește imagini una după alta, fără cusătură, cu aceeași tăietură ca `tile_h.py`. Are două folosiri:
- **O bandă de trecere** dintr-un loc în altul, de exemplu repetarea pădurii, liziera și repetarea câmpiei. Marginea ei din stânga continuă prima imagine, iar cea din dreapta ultima.
- **Cu `--tile`, o repetare mai lungă din mai multe imagini**, ca același copac să revină mai rar.

Opțiunile:
- `--match` aduce culorile fiecărei imagini la cele dinaintea ei.
- `--shifts 0,auto,0` coboară sau ridică fiecare imagine; `auto` caută singur, până la `--dy` pixeli.
- `--grow` întinde o imagine în jos.
- `--mirror 2` întoarce o imagine în oglindă.
- `--fit 2` caută singur, pentru imaginea din mijloc, cât s-o întindă în jos și cât s-o miște. `--slant 2` îi înclină treptat un capăt, ca să se potrivească la ambii vecini.
- `--match-ends 2` îi aduce culorile la ale vecinului din stânga la un capăt și la ale celui din dreapta la celălalt.
- `--fill-bottom 0.8 --fill-with g.png` pune sub golurile de jos pământul altui strat.
- `--head N --head-rest` și `--tail N --tail-rest` păstrează în bandă doar câte N coloane din prima și din ultima imagine. Restul merge în bucăți puse chiar înainte și chiar după bandă, ca banda să încapă într-o singură textură.

Exemple: `Surse/Fundaluri/Trecere/README.md`.

`oglinda.py in.png out.png [--check c.png]` face un strat să se repete **prin oglindire**: imaginea întreagă, apoi aceeași imagine întoarsă în oglindă (cerut de autor, 14 decembrie 2026).
- Nu taie nimic, îmbinările se continuă pixel cu pixel, iar stratul e de două ori mai lung, deci se repetă de două ori mai rar. E metoda de folosit când `tile_h.py` lasă o dungă sau pete la îmbinare ori când repetarea iese mai scurtă decât ecranul.
- Ce se poate vedea sunt cele două axe ale oglinzii (la capătul stratului și la mijlocul lui): un copac sau un pâlc apare de două ori, față în față, iar liniile oblice fac un „V”. Acoperă-le cu ceva **pe același strat** (pe alt strat, paralaxa îl mută de pe axă) sau repictează partea din dreapta a axei cu `axa_oglinda.py`.
- Lumina se întoarce în jumătatea oglindită (soarele bate din partea cealaltă). La departe și la mijloc nu se observă; la drum și la prim-plan s-ar putea vedea.
- O imagine mai lată de 4096 px se importă cu limita 8192 (`FundalBuilder` o pune singur), deci rămâne clară.
- Folosit la câmpie (mijlocul și departele): `Surse/Fundaluri/Campie/README.md`.

`axa_oglinda.py pregateste|lipeste ...` strică simetria la o axă a unui strat oglindit:
- `pregateste` taie o fâșie de 1800 px în jurul axei (`--axa capat` sau `mijloc`), pusă peste o culoare de cer, și o mască peste partea din dreapta a axei. Cu `--sterge-deasupra Y` scoate întâi ce stă deasupra rândului Y în dreapta (un copac de care vrei să scapi), ca repictarea să nu-l continue.
- Fâșia se repictează cu FLUX 3.1 Image după mască (cam 2 credite): promptul cere să continue partea din stânga, dar clar altfel, nu în oglindă. Cele două părți sunt aceeași imagine, deci repictarea doar o continuă; nu are de legat lucruri diferite, ca la o îmbinare tăiată.
- `lipeste` o pune înapoi: îi potrivește lumina spre ambele margini, o leagă în dreapta pe drumul unde diferă cel mai puțin (fără amestec lat, deci fără pete) și scoate culoarea cerului. `--ceata-pana Y` păstrează marginea de ceață dreaptă la un strat îndepărtat; `--acopera` acoperă cu iarba de alături o rămășiță pe care repictarea a lăsat-o (de exemplu un trunchi).
- La un strat cu marginea de sus neregulată (dealuri, pădure), `--cheie` reface transparența cerului după culoarea lui, nu după un rând fix, ca repictarea să poată scoate un copac și să lase cer în locul lui. `--deplasare D` mută fâșia spre dreapta, pentru ceva mai lat decât fâșia (un stejar mare); `--contrast N` aduce și contrastul repictării la al vecinului din stânga. Folosit la podiș.
- Merge bine la straturile cu iarbă, tufișuri și copaci răzleți. La un departe cu dealuri oblice în ceață n-a mers (podișul): FLUX picta mai clar decât ceața din jur și lăsa o pată la marginea măștii, așa că acolo departele a rămas oglindit fără repictări.
- **Din 15 decembrie 2026, repictările se fac cu Nano Banana 3** (0,75 credite pe imagine; masca albă = se schimbă): lasă neatins ce e în afara măștii și ține lumina, ceața și pensulația, deci merge și la departele în ceață.
- `--cheie-plata` e pentru un strat fără cer de-a lungul marginii de sus (trunchiuri înalte, cu coroanele ieșind din imagine, la pădure): cerul se măsoară în golurile dintre trunchiuri, iar opacitatea trece mai lin, ca razele de lumină și ceața dintre trunchiuri să rămână străvezii. `--cheie` ar fi luat drept cer chiar coroanele din rândurile de sus.

`retus.py <comandă> in.png out.png ...` are retușurile mici de după repictarea axelor, fiecare pentru un cusur văzut de autor în joc (15 decembrie 2026; detaliile în docstring):
- `jos-cald`: o ceață cenușie de la baza unui departe, adusă la culoarea caldă a acelorași rânduri (câmpia);
- `margine-calda`: o linie cenușie-albăstruie pe marginea de sus a unui strat (un orizont cețos repictat), adusă la culoarea pe care marginea o are în rest (câmpia);
- `margine-moale`: o margine de sus decupată (pâlcuri de ceață cu contur tare) înmuiată, ca să se citească drept ceață (lanurile);
- `margine-cer`: franjurile de cer pe care le lasă cheia de culoare pe o margine (podișul);
- `nuanta`: o tentă albastră pe care a dat-o repictarea (un trunchi, o coroană), adusă la griul cald al stratului (pădurea);
- `acopera`: un loc acoperit cu aceleași rânduri copiate de alături, cu margini moi: `umbra` (un gard viu tăiat de îmbinare), `margini`, `ton` (copia adusă întâi la lumina, culoarea și opacitatea din jur);
- `franjuri-jos`: o franjură deschisă pe marginea de jos a unui strat (pădurea);
- `umple-jos`: o margine de jos decupată, ridicată pe alocuri de o repictare, lasă cerul să se vadă deasupra ierbii drumului; sub ea, stratul e umplut până la un rând dat cu aceeași coloană, în oglindă (pădurea);
- `dezalbeste`: câmpuri spălate, albicioase, pe o bandă de rânduri, iau tenta aurie a pixelilor aurii din jur, la aceeași luminozitate (lanurile);
- `taie-ceata`: ceața străvezie de sus a unei benzi de trecere, tăiată, dar nu și pe capătul cu lanuri (câmpie ↔ lanuri).

`repictare.py pregateste|lipeste piese ...` repictează cu Nano Banana 3 un singur loc al unui strat, oriunde, nu doar la o axă: o cusătură lăsată de `trecere.py` între două picturi diferite, o pată ștearsă.
- Piesele se dau una după alta (de exemplu bucata `_Inainte` și banda), ca fâșia să vadă ce e de o parte și de alta a marginii unei piese.
- `pregateste` taie o fâșie de 1800 px în jurul coloanei `--x`, de la rândul `--rows`, peste culoarea cerului, și o mască albă doar peste dreptunghiul `--masca X0,X1,Y0[,Y1]`: masca are imagine de ambele părți, deci repictarea leagă două lucruri diferite.
- `lipeste` pune înapoi doar ce e în mască, adus rând cu rând la lumina din stânga și din dreapta ei, cu margini moi (`--pana`, 24 px). Opacitatea rămâne a stratului. Folosit la trecerile câmpie ↔ lanuri și pădure → podiș (`Surse/Fundaluri/Trecere/README.md`).

`mai_putina_ceata.py in.png out.png --culoare R,G,B --tarie D --pana y0,y1 [--alfa-taie a] [--culori c] [--contrast k] [--umbra u]` ia înapoi o mare parte din ceața de deasupra unui strat îndepărtat, fără să-l refacă. Lucrează la fel pe toată lățimea, deci și pe axele repictate:
- lumina se depărtează de culoarea ceții, cu D deasupra rândului y0 și tot mai puțin până la y1 (doar lumina, ca o ceață mai rece să nu se albăstrească);
- pe aceleași rânduri, culori mai pline, mai mult contrast și o lumină puțin mai joasă, așa că ceața pictată în imagine devine pământ;
- cu `--cer R,G,B` (culoarea cerului la orizont, cum o arată jocul), partea aproape străvezie de sus ia culoarea cerului, cu atât mai mult cu cât e mai străvezie, deci se topește în cer în loc să rămână o bandă;
- `--alfa-taie a` scurtează trecerea în cer, dar de obicei e mai bine să nu se folosească: scurtată, marginea de sus a pământului se vede ca o linie dreaptă care retează vârfurile copacilor.

`ceata_locala.py in.png out.png --x x1,x2,... --latime px --rows y0,y1,y2,y3 --culoare R,G,B --tarie t` pune o ceață ușoară, locală, peste câteva locuri ale unui strat, de exemplu peste îmbinările unei axe repictate. Ceața e cea mai tare pe coloana din mijloc și se stinge în lături (gaussian) și pe verticală, între rândurile date. Stratul se repetă, deci un loc de la un capăt ajunge și peste celălalt.

`moara_departe.py Moara.png Moara_Departe.png` face moara de departe a lanurilor: mai mică, puțin estompată, puțin în ceață, cu movila de sub ea trasă spre culoarea miriștii și estompată într-o elipsă în jurul bazei turnului, ca să nu se vadă un petic de iarbă pe câmp.

`ceata_orizont.py in.png out.png` pune o bandă de ceață peste vârful unui strat îndepărtat, la fel pe toată lățimea: golurile dintre dealuri se umplu cu ceață, pământul de sub vârf devine tot mai cețos spre el, iar vârful se pierde în cer. Ascunde siluetele tăiate ale dealurilor (de exemplu o umbră care se termină ca un vârf de stâncă). Rândurile se aleg cu `--color-rows`, `--fill`, `--front` și `--fade`. Cu `--color R,G,B` ceața are culoarea dată, de exemplu a cerului de la orizont, și nu media rândurilor; așa, pământul se pierde în cer fără bandă albicioasă.

`cer_ploaie.py <nori.png> <iesire.png>` face din niște nori de furtună pictați o panoramă care se repetă, la mărimea cerurilor de pe drum: norii de trei ori, topiți unul în altul, turtiți spre orizont, luminați și răciți (`Assets/Art/Fundaluri/Cer_Ploaie.png`; pe drum prin `nori=` din fișierul vremii).

`egalizeaza.py in.png out.png [--sigma 90] [--strength 0.7] [--rows y0,y1] [--wrap] [--color]` netezește lumina și umbra mare dintr-un strat, păstrându-i textura.
- Rezolvă umbrele pictate pe care nu le aruncă nimic și care revin la fiecare repetare, sau o pată de soare cu marginea dreaptă.
- `--wrap` măsoară și peste lipitura repetării, ca stratul să se repete în continuare fără cusătură.
- `--color` egalizează fiecare culoare separat, de exemplu o ceață care spală culorile într-o parte.

`lumina_drum.py in.png out.png --rows y0,y1,y2,y3 [--lat 200] [--inalt 44] [--putere 1]` scoate de pe un drum o pată de lumină cu marginea dreaptă, pe care `egalizeaza.py` ar lăsa-o: lumina se măsoară cu mediana, care ține marginea pe loc, și se împarte la ea. Pământul, pietrele și frunzele rămân; `--proba` arată bucata de două ori la rând, înainte și după.

`margine.py imagine.png x0 x1 --pastreaza fasia.png` taie de pe marginea de sus a unui loc o fâșie palidă, rămasă din cerul pictat: pe orizont se vedea ca o linie albă, zdrențuită. În coloanele date, ce e mult mai palid decât pământul de dedesubt devine transparent, după o singură linie netedă. Rândurile de dinainte se păstrează în `fasia.png` și se pun la loc cu `--inapoi`.

`claritate.py [specificații]` face fundalurile drumului mai limpezi, aproape cât ale satelor (25 decembrie 2026, cerut de autor): lângă fiecare mijloc, drum și prim-plan din `Surse/Fundaluri` scrie o copie, `<nume>_Clar.png`, pe care `FundalBuilder.cs` o ia singur oriunde o găsește. Firul ierbii, formele și lumina mare se întăresc fiecare pe rând, de-a lungul marginilor (fără dâre în jurul copacilor); ce e deja luminos, media luminii, transparența și mărimea rămân. Cerul și departele își păstrează ceața.
- Fără nume, le face pe toate cele care lipsesc sau sunt mai vechi decât imaginea lor (cam două minute); `--iar` le face din nou pe toate, `--tarie 0.5` la jumătate.
- Copia are 4/5 din mărimea imaginii: cam cât se vede pe un ecran de 1920×1080. Se importă fără variante mai mici (mipmaps), deci comprimată: un drum ține vreo 20 MB pe placa video în loc de 130, o trecere 40–70 în loc de 270–500, la fel de limpede și fără să tremure iarba.
- Bucățile unei treceri se lucrează ca o singură imagine, între cele două locuri ale ei, deci îmbinările rămân exacte.
- Pe marginea pajiștii podișului curăță și firimiturile cenușii de cer rămase la decupare (acolo unde stratul se repetă).
- Din pădure scoate punctele albe și turcoaz rămase între frunze la decupare: iau culoarea frunzelor din jur, iar unde pata e mare, între ace închise la culoare, rămâne un gol prin care se vede departele.
- După o imagine nouă sau schimbată se rulează din nou, apoi se refac scenele. Fără copii (șterse), drumul arată ca înainte.

## unity/: în Editorul deschis

Rulezi cu `unity command script run --file Tools/unity/<fișier>.cs --entry <Clasă.Metodă> --args '[...]'`:

- `PumnBuilder.cs`, `Build`: pune pe prefab-ul unui personaj în ce mână ține torța în fiecare desen de drum și pumnul strâns pe mâner (`Assets/Scripts/Lumina/TortaInMana.cs`), dintr-un fișier cu `prefab=` și câte un `hand=desen|os|pumn.json|pumn.png`. Pumnul se importă cât desenul (PPU-ul lui), cu pivotul pe încheietură. După `RigBuilder.Combined` pe același prefab, se rulează din nou.
- `RigBuilder.cs`
  - `Configure`: setările de import ale PSB-ului (mozaic, personaj, PPU, mipmaps, sprite-uri refăcute din straturi).
  - `Rig`: oasele și rețelele din `.rig.txt`.
  - `Hierarchy`: lista prefab-ului generat.
  - `Weapon`: importă o armă pregătită cu `weapon_prep.py` (pivotul din `.json`, același PPU ca personajul).
  - `Variant`: varianta de prefab a personajului, cu Animator și Sorting Group.
  - `WeaponSlot`: obiectul „Arma” de pe osul mâinii, desenat în locul stratului cu arma din PSB, plus componenta `ArmaInMana`, cu lista de arme.
  - `Combined`: un personaj făcut din mai multe desene, de exemplu mers și luptă. Rădăcina are Animator-ul, iar fiecare desen e un copil cu bazinul deasupra rădăcinii și tălpile pe y = 0.
    - Cu o stare după fiecare desen (`Nume|cale|bazin|Stare`), rădăcina primește componenta `Desene` (`Assets/Scripts/Personaje/Desene.cs`). Ea arată desenul stării din Animator, iar la o trecere aduce desenul nou peste cel vechi, cât ține trecerea.
    - Un al cincilea câmp, opțional, mărește desenul doar în personajul acesta (`Nume|cale|bazin|Stare|1.36`), de exemplu ca fața să fie cât în celelalte desene.
- `AnimBuilder.cs`
  - `Idle` și `Walk`: animațiile de stat pe loc și de mers, din fișiere text. Formatul e la începutul fișierului.
  - `Idle` cu `root`, `bob` și `plant` face statul în luptă: corpul coboară și urcă, iar tălpile rămân pe loc.
  - `plant=coapsă,gambă,talpă,back` (sau `forward`) alege în ce parte se îndoaie genunchiul. Fără ea, partea e cea din desen, care la un picior aproape drept poate ieși pe dos.
  - `wobble=os,grade,fază,one` mișcă osul doar într-o parte și înapoi, de exemplu o coadă care nu trebuie să se depărteze de piciorul lângă care stă.
  - `reach=braț,antebraț,mână,px înainte,px în jos,fază` mută încheietura atât și înapoi (și tot atât în partea cealaltă), de unde o duce corpul; cotul o urmează, iar palma își păstrează unghiul. Așa, o mână urcă și coboară în loc să se rotească.
  - `wobble2=os,grade,fază` adaugă o legănare de două ori pe buclă peste `wobble=` pe același os, ca o sfoară sau o mânecă care atârnă să nu bată ca un pendul.
  - `WalkContact`: mersul pornit dintr-un desen în poza de contact (un călcâi pune, celălalt picior împinge). Formatul e la începutul metodei.
    - Gleznele urmează un drum: pe sol merg înapoi cu viteză constantă, deci tălpile nu alunecă.
    - Genunchii se calculează, labele se rulează de la călcâi la vârf, iar brațele își schimbă locurile la fiecare pas.
    - Corpul urcă la mijlocul pasului cât îi permit picioarele. Cu `path=hug`, nu pe un val fix, ci cât îl lasă picioarele în fiecare clipă (netezit): piciorul de sprijin rămâne aproape drept tot pasul. Unde nicio talpă nu-l ține (cea din spate s-a desprins, cea din față n-a pus încă), corpul trece drept de la o înălțime la alta, fără să sară.
    - Raportează cât de îndoit e genunchiul la pus, la mijlocul pasului și la împins (grade față de drept) și cât de smucit se mișcă (cea mai mare schimbare a vitezei lui de la o cheie la alta, și unde în pas).
    - Mai pot fi potrivite: `back=px` (talpa din spate se desprinde mai departe sau, cu minus, mai aproape decât în desen), `ground=same` și `ground_back=px` (amândouă tălpile pe o linie, cea din spate puțin mai sus, în loc de liniile din desen), `heel_off`/`hold` (când se ridică călcâiul de sprijin și până când ține corpul), `lift_peak`/`lift_fall` (când e laba cea mai sus în aer și cât de repede coboară apoi), `step=smooth` (laba pleacă și pune cu viteza tălpii de pe sol, fără smucitură), `soft=px` (în ultimii px până la întins, genunchiul se îndreaptă tot mai încet, nu dintr-odată; talpa de pe sol rămâne atunci puțin în urma locului ei, iar unealta spune cu cât: `soft` mic, cu `straight` sub 1), `straight` (cât de întins poate ține corpul piciorul de sprijin, 0,995), `bob=px` (cu `path=hug`, cât urcă și coboară corpul cel mult într-un pas). Folosite la Finn (`Surse/Finn/finn_mers_walk.txt`).
    - `follow` leagănă o pulpană a hainei, aflată pe osul ei, odată cu coapsa ei, dar mai puțin și puțin mai târziu.
  - `ForChild`: clipul unui desen pentru un personaj `Combined`. Cu lista desenelor, arată desenul acela și le ascunde pe celelalte; cu lista goală (`[]`) doar mișcă oasele, iar desenele le arată `Desene`.
  - `Controller`: Animator-ul cu stările „Stat” și „Mers”. Între desene diferite trecerea e instantanee.
  - `States`: un Animator dintr-un fișier text, cu parametri, stări și treceri cu condiții, toate cu aceeași durată (`fade`). Formatul e deasupra metodei.
    - Cu `cycle_offset=<parametru float>`, fiecare stare își pornește bucla de la valoarea parametrului (0..1). Așa, mai multe copii ale aceluiași personaj (un grup) nu pășesc și nu respiră toate deodată.
  - `Render`: cadre PNG ale unei animații, în edit mode, pe fundal magenta.
- `ApaBuilder.cs` (importul imaginilor pentru trecerile peste apă, `Assets/Resources/Treceri`; `Surse/Drum/README.md`)
- `FundalBuilder.cs`
  - `Build`: o scenă văzută din lateral, dintr-un fișier text: camera, straturile de fundal (fiecare cu `Paralaxa`, repetat fără capăt) și, opțional, un grup de personaje care merg împreună spre dreapta, cu camera după ei. Formatul e la începutul fișierului.
    - Grupul (`group=`) poate avea mai multe personaje: cu mai multe prefaburi, despărțite prin virgulă, membrii le iau pe rând (de exemplu Vale, Elian, Finn). Cele patru drumuri din joc îi au pe toți cei cu desen de mers (Vale, Elian, Finn, Roderick, Bram), iar jocul îi arată doar pe cei din grup (`DrumulDeAproape.Aseaza`; făcut, 25 decembrie 2026, în tura de noapte).
    - Momentul zilei (`moments=`, dintr-un fișier cu `moment=` pe linie): culoarea și tăria luminii generale 2D, culoarea fiecărui strat, cât de aprinse sunt torțele și cât se văd stelele. În scenă, componenta `MomentulZilei` (`Assets/Scripts/Lumina/`) le schimbă lin. Se aleg din panoul F2; tastele 1–4 și S (stelele) merg doar cât e panoul deschis.
    - Vremea (`weather=`, dintr-un fișier cu `vreme=` pe linie): peste momentul zilei, lumina mai cenușie și mai slabă, pânze de ceață în fața straturilor și ceață care plutește, ploaie, stropi pe drum, bălți cu cercuri (`balti=`), fire de apă pe ecran și norii care acoperă cerul (`nori=`). Firele deformează ce e în spate, cu shaderul `Assets/Shaders/PicaturaEcran.shader`; pentru asta, unealta pornește în rendererul 2D textura cu ce s-a desenat până la stratul Default (Camera Sorting Layer Texture) și face stratul de desenare „Ecran”, în față.
    - Torțele (`torches=`, `torch_hand=`, `ground_torch=`): `Assets/Art/Efecte/Torta.prefab`, cu bățul pictat (`Assets/Art/Efecte/Torta.png`), flacăra din particule, un halou și o lumină 2D care pâlpâie. O torță ținută în mână trece de la o mână la alta odată cu desenul; când desenul n-are mâna liberă (statul în luptă), se ascunde. Un personaj cu mâinile lui (`TortaInMana`, pus de `PumnBuilder`) o ține în pumn: cât arde, mâna deschisă din desen se ascunde (osul ei se strânge la nimic), pumnul strâns pe mâner se desenează peste băț, iar torța se întoarce întocmai cu mâna; ziua, mâna rămâne deschisă.
    - Un al șaptelea câmp la `layer=` pune stratul pe alt strat de desenare (de exemplu „Fundal”, făcut dacă lipsește), unde nu ajunge lumina torțelor.
    - `Torch`: face din nou prefab-urile torțelor: cea ținută în mână (`Torta.prefab`) și, dacă e imaginea ei, cea înfiptă în pământ, cu grămăjoara (`TortaPamant.prefab`, folosită de `ground_torch=`).
    - Lupta de test (`battle=`): componenta `AsezareLupta` (`Assets/Scripts/Lupta/`) pune aliații în stânga și inamicii în dreapta, pe 2 linii cu câte 3 locuri, toți în statul de luptă. Coloanele se întind după cameră, de la golul din mijloc până la marginile ecranului; x-urile din `battle=` contează doar cu întinderea oprită (`peTotEcranul`). Cine luptă alege panoul de test (F2, `Assets/Scripts/Test/PanouTest.cs`, tabul „Luptători”); fără el, luptă luptătorii din `battle=`. Torțele `ground_torch=` stau în spatele personajelor, iar `camera_x=` mută camera.
    - Zona din spatele fețelor din interfața de luptă (`portrait_zone=x|y|latura`): componenta `ZonaPortret`, desenată în timp real de camera ei.
    - Un drum dintr-un loc în altul:
      - `route=<strat>|<distanțe>|<bucăți>` pune un strat din bucăți cap la cap, nu dintr-o imagine care se repetă (`PieseStrat`). `<png>*` se repetă cât trebuie, iar `@<png>` e o bandă care ajunge la mijlocul ecranului după ce camera a mers distanța ei.
      - `fade=<strat>|in sau out|d0|d1[|urca=N]` face un strat îndepărtat să apară sau să dispară treptat cât merge camera (`ApareCuCamera`); cu `urca=`, urcă de jos cât apare.
      - `rare=<png>|PPU|y|paralaxă|perioadă|ordine|strat de desenare|d|stratul a cărui culoare o ia` pune ceva ce apare doar din când în când, de exemplu moara din lanuri, cam o dată la 10 ecrane.
      - `fast_key=1` pune tasta T, care grăbește timpul de 4 ori în Play.
      - O imagine mai lată de 4096 px se importă până la 8192.
    - Scena făcută intră în Build Settings, ca panoul de test s-o poată deschide.
- `LovituraBuilder.cs`
  - `Build`: din `Surse/lovituri.txt`, fișa de lovituri a fiecărui personaj (`ImaginiLovitura`, în `Assets/Art/Lovituri/`): imaginea cu el lovind și cea cu el lovit, importate ca sprite-uri. Află singur la ce margini e tăiată fiecare imagine (pixeli opaci pe margine), ca lupta să țină marginile acelea în afara ecranului. Măsoară și unde e pieptul în fiecare imagine: mijlocul pixelilor opaci din jumătatea de sus a figurii, socotită de la ce e desenat, nu de la marginea imaginii. Acolo cad razele și strălucirile, oricum ar sta figura (un lup ridicat în două labe, un orc aplecat). Imaginile vin tăiate la alfa fără margine (`crop_alpha.py --margin 0`).
  - Lupta le ia prin `battle=` (două câmpuri în plus), iar componenta `Lovitura` le arată.
  - Opțional, o fișă mai are imaginea „ferit”, arătată când o lovitură îl ratează, și pe cea „în picioare” (desenul lui de pe câmp), arătată când un tovarăș îl apără. Fiecare imagine își are mărimea ei față de el pe câmp.
  - Și imaginea „căzut”: lui rămâne pe câmp de la căderea lui până la sfârșitul luptei (sau până îl ridică Vindecarea) și respiră ușor din cod (`SemnePeCamp`). Mărimea ei e înălțimea față de el în picioare; un al treilea câmp, `1`, o marchează provizorie (de hotărât).
- `ManechinBuilder.cs`
  - `Build` (fără argumente): importă imaginile manechinului de paie din lecția lui Roderick și îi face prefab-ul, un singur desen, fără oase (`Surse/Manechin/README.md`). Se rulează înaintea lui `LovituraBuilder` și `LuptatoriBuilder`.
- `LuptatoriBuilder.cs`
  - `Build`: din `Surse/luptatori.txt`, abilitățile (`Abilitate`, în `Assets/Date/Abilitati/`: de unde se folosesc și pe cine lovesc, pe grila de 2×3, daunele, efectul, imaginea din lovitură), fișele luptătorilor (`FisaLuptator`: cifrele, fața, portretul, arma, setul, abilitățile știute și cele 4 active) și obiectele de luptă ale grupului (`ObiecteGrup`).
  - Lupta le ia prin `battle=` (încă patru câmpuri: fișele, tema interfeței și obiectele), iar `InterfataLupta` face interfața de luptă.
  - O fișă poate avea și prefab-ul luptătorului pe câmp și „persoana”, când același personaj are mai multe fișe (Kaia pe jos și Kaia pe Ember): în grup intră doar una.
  - Ținta `inamic strapunge` lovește și pe cel din spatele țintei, pe aceeași linie (Străpungerea lui Roderick). Un câmp opțional spune dacă lovește de departe; Riposta nu răspunde la o lovitură de departe. Fără câmp, de departe e cea care ajunge la locurile din spate. Efecte noi: `Riposta` și `Atac`.
  - `armura=<fișa>|<numele armurii>|<armură pe nivel>`: armura grupului are nivelurile 1–3, alese deocamdată din panoul de test (F2).
  - O abilitate poate ținti `langa` (un aliat de lângă el: deasupra, dedesubt sau alături pe aceeași linie), ca Garda lui Vale. Efectul `Aparat` trimite la el loviturile pentru aliat, până la tura lui următoare, și îi dă armură în plus.
  - Un câmp în plus spune cât de înaltă e imaginea întreagă a abilității față de el pe câmp. La o tăietură, al cincilea număr al urmei (înălțimea gărzii) face arcul să vină de sus și să coboare la vârf.
  - O abilitate din `abilitati=` care nu e în `stiute=` e încuiată (lacăt în cartea grupului). Cea învățată în joc (Tăietura largă a lui Vale: `LectiaLuiRoderick.cs`) sau deblocată de încercat, cu o bifă, în panoul de test (F2, „Luptători”), e ținută în `FisaLuptator.Deblocate`, fără să schimbe fișele.
  - Ținte noi: `inamic linie` (toți de pe linia țintei, Razele arzătoare) și `aliat ridica` (poate fi îndreptată și spre un tovarăș căzut, pe care îl ridică: Vindecarea). Efecte noi: `Orbit` (pierde tura următoare) și `ScutLumina` (oprește de tot următoarea lovitură și se sparge; neatins, se stinge după rundele lui, iar cu 99 ține până oprește una).
  - `Sangerare` și `Otrava` sunt răni: un singur număr, tăria, care scade cu 1 la fiecare tură; rundele din fișier nu se citesc. Ce fac stările una cu alta (cum se adună, ce se anulează, cât schimbă dauna) e în `Assets/Scripts/Lupta/Socoteala.cs`, nu în date.
  - Ultimul câmp, cuvinte: `vindeca=<min>-<max>` (viață înapoi), `mortivii=<de câte ori>` (contra morților vii; fișa unui mort viu are `mortviu` după persoană), `vizual=<Vindecarea, Orbire, Scut, Raze, Strigat>` (lumina care se mișcă, `LuminaInLovitura` și `SemnePeCamp`), `palme=<x>,<y>;<x>,<y>` (de unde pleacă lumina, în imaginea din lovitură).
  - `lista=` face lista din care alege panoul de test (`ListaLuptatori`, în `Assets/Resources/`): aliații care pot intra în grup și felurile de inamici. O fișă fără prefab nu apare în panou.
- `EfecteBuilder.cs`
  - `Build`: importă ca sprite-uri imaginile din `Assets/Art/Efecte/Lumina/` (făcute de `img/efecte_lumina.py`), face materialul `Lumina.mat` (shaderul `FangsHonor/Lumina`, care adună lumina peste ce e în spate) și umple `Assets/Resources/EfecteLumina.asset`, pe care lupta îl încarcă singură. Se rulează înaintea lui `InterfataBuilder`, fiindcă semnul de orbit e și iconița stării.
- `InterfataBuilder.cs`
  - `Build`: din `Surse/interfata.txt`, cum se importă fiecare folder de imagini al interfeței (sprite-uri, mărimea, marginile 9-slice) și tema (`TemaInterfata`, `Assets/Art/Interfata/Tema.asset`): fiecare cheie pune câmpul cu același nume.
  - Ceasul zi/noapte (`CeasZiNoapte`) îl ia din temă; pe drum îl pune `clock=` din `FundalBuilder` (`CeasPeEcran`), în luptă interfața de luptă.
- `SuneteBuilder.cs`
  - `Build`: din `Surse/sunete.txt`, felurile de sunet și variantele lor (`BancaSunete`, `Assets/Resources/Sunete.asset`), pentru panoul sunetelor (F3). Importă sunetele pentru efecte scurte (decomprimate la încărcare, Vorbis). Vezi `Surse/Sunete/README.md`.
- `SatBuilder.cs`
  - `Build`: satul Baum dintr-o specificație (`Surse/Baum/sat.txt`): o scenă cu vederile satului (harta, zonele, locurile), ca în Actul 1. Conține piesele de zi și de noapte, zonele de clic cu strălucirea lor, fișa de sub mouse, navigarea (camera coboară spre locul ales), ambianța și viața fiecărei vederi (fum, ferestre, păsări, lilieci, licurici, nori, ceață, săteni, moara) și vremea (ploaia și ceața, din panoul F2; tasta V merge doar cât e panoul deschis).
  - Scena se face alături de cea deschisă și se închide după salvare. Vezi `Surse/Baum/README.md`.
- `MeniuBuilder.cs`
  - `Build`: scena meniului de pornire (`Assets/Scenes/Meniu.unity`), importul pieselor lui și lista de build: „Meniu” prima, „Baum” a doua, apoi drumurile și luptele; `SampleScene` e scoasă. Se rulează cu altă scenă deschisă, nu în Play.
- `FonturiBuilder.cs`
  - `Build`: fonturile TextMeshPro dinamice ale scrisului de mână din cartea Actului 1, Caveat și Dancing Script (`Assets/Fonts/`, licență OFL), în `Assets/Resources/Fonturi/`. Georgia nu e aici: e a Microsoft, deci nu intră în repo; jocul o ia din Windows cât rulează (`FonturiActul1.cs`).
- `FontBuilder.cs`
  - `Static`: un font TextMeshPro cu un set fix de caractere (ASCII, Latin-1, diacriticele românești și semnele din texte), care nu se mai schimbă singur pe disc când rulează jocul.
  - `Create`: un font TextMeshPro static nou, dintr-un fișier de font (de exemplu Cinzel și Alegreya, în `Assets/Fonts/`), cu același set de caractere.
    - Grupul e așezat puțin la întâmplare, nu pe rânduri: unul după altul, la distanța aleasă (fiecare cu până la 30% mai aproape sau mai departe), fiecare la alt loc pe lățimea drumului. Cei mai din spate sunt mai sus și desenați în spatele celorlalți. Sămânța alege așezarea, mereu aceeași. Camera ține mijlocul grupului în locul ales de pe ecran.
  - `CapturePlay`: cadre PNG din Play.

Exemplele din capul fișierelor sunt pentru Git Bash. În Windows PowerShell 5.1, ghilimelele din `--args` se scriu `\"`.

## Jocul construit: `Tools/unity/ConstruiesteJocul.cs` (25 decembrie 2026; propus de Claude)

Ca autorul să joace ultimul pas probat cât timp Editorul e ocupat, lângă proiect stă un joc construit pentru Windows: `_teste/joc/Fangs&Honor Actul 2/`, cu `_teste/joc/CITESTE.txt` alături (`_teste/` nu e în git). Tot drumul, dintr-o singură comandă la sfârșitul unui pas: `bash _teste/revizie/unelte/joc_nou.sh "<ce e nou, pe înțelesul autorului>"`. Construiește în `_teste/joc/nou`, joacă jocul de două ori, fără să se vadă nimic, și abia apoi îl pune în locul celui vechi. Dacă autorul joacă, cel nou așteaptă în `urmatorul`. Ține vreo două minute și jumătate; prima construire după o schimbare mare de shadere, ceva mai mult.

- **`Porneste`** construiește un joc de dezvoltare (F2 și F3 merg), Mono, LZ4, fără depanare, fără profiler și fără niciun port deschis: `boot.config` primește o adresă pe care nu se poate asculta, altfel Windows ar întreba de firewall. Nu schimbă nicio setare a proiectului: ce scrie Unity în setări în mijlocul construirii pune la loc la sfârșit. La urmă se uită și dacă vreo lumină din scene sau din prefab-uri a rămas fără shaderul ei: URP îl lasă pe dinafară dacă nu o găsește în scenele din lista proiectului.
- **Scenele** nu se iau din lista proiectului. Sunt meniul, Baum și orice scenă numită în cod sau în datele scenelor găsite (drumurile și luptele de pe harta sectorului). Cele pe care jocul nu le deschide rămân pe dinafară.
- **`Verifica`** spune ce i-ar lipsi unui joc construit: un shader căutat după nume la care nu duce nimic, un cuvânt-cheie pus din cod, lumina pe sprite-urile făcute în cod, o scenă care nu există, ceva citit de lângă folderul jocului. O imagine din `Resources` care nu există e doar spusă: lipsește și în Editor.
- **`Modele`** face materialele din `Assets/Resources/Modele/`. Un material făcut în cod ajunge întreg într-un joc construit doar dacă în proiect există unul la fel: conturul luptătorului (`ConturLuptator`), umbra textelor (`UmbraTextului`) și lumina de pe sprite-urile făcute în cod (`SpriteDinCod`). La unul nou se adaugă un rând în `k_FacuteInCod`.
- **`PornesteFinal`** construiește jocul așa cum pleacă la alții: fără panourile F2 și F3, fără tastele lor și fără rândul de erori. Ce e doar pentru probă stă în cod sub `#if UNITY_EDITOR || DEVELOPMENT_BUILD || UNITY_INCLUDE_INSTRUMENTATION` (F2: `PanouTest.cs`, F3: `PanouSunete.cs`, T: `GrabesteTimpul.cs`). Ce folosește jocul stă separat: tasta F (`TastaEcran.cs`) și ascultătorul sunetelor pe drumuri și în lupte (`Ascultatorul.cs`). Proba ascunsă nu e în jocul final, deci `joc_nou.sh` nu-l face.
- **`Tools/unity/VerificaBuild.cs`** spune, fără să construiască nimic, ce i-ar lipsi jocului final și ce n-ar trebui să aibă: numele, versiunea și iconița, lista de scene a proiectului (meniul întâi, apoi doar scenele pe care le deschide jocul), shaderele și cuvintele-cheie cerute din cod, numele din `Resources`, fișierele citite din afară, tastele pe care le-ar auzi. Se termină cu `GATA` sau cu ce e de îndreptat. `Pune ["<versiunea>", "fara"]` pune singur numele, versiunea, semnul Unity de la pornire („fara” sau „cu”) și lista de scene. O tastă nouă a jocului se scrie în `k_Taste`.
- **Ecranul negru** dintre două scene nu rămâne niciodată: dacă scena următoare nu vine (o eroare, o scenă care lipsește), după două secunde se vede iar cea dinainte (`Joc.DupaNegru`).
- **Iconița** (`Tools/unity/IconitaJocului.cs`): e A, aleasă de autor. `Pune ["A"]` ia una dintre cele patru idei din `Surse/Meniu/iconita`, o pune în `Assets/Art/Meniu/Iconita` și o dă jocului de Windows, fiecare mărime cu desenul ei. `Stare` spune care e pusă, `Inapoi` o pune la loc pe a lui Unity. Se vede de la următorul joc construit. `_teste/revizie/unelte/vezi_iconita.py "<joc>.exe"` citește din fișier ce iconiță are, fără să-l deschidă.
- **Un sprite făcut în cod** fără material (inelele de sub luptători, găinile, norii) primește în Editor materialul pe care cade lumina. Într-un joc construit îl primește pe al lui Unity, pe care nu cade: noaptea, inelele ar străluci ca ziua. De aceea `Assets/Scripts/Lumina/SpriteDinCod.cs` îl luminează la pornirea jocului, o dată pentru toate. (Câmpul lui din `GraphicsSettings` nu se poate schimba: Unity îl pune la loc.)
- **Ecranul** (`Assets/Scripts/Interfata/EcranulJocului.cs`): pe tot ecranul, imaginea e cea mai mare de 16:9 care încape, cu benzi negre pe un ecran mai înalt (2560×1440 pe unul de 2560×1600). Fără fereastra în față, jocul stă pe loc și tace.
- **O eroare** se vede într-un rând mic, jos de tot (`LiniaErorii.cs`), cu fișierul în care scrie tot. F4 îl ascunde. Doar în jocul de dezvoltare.
- **Proba fără fereastră** (`Assets/Scripts/Test/ProbaAscunsa.cs`, doar în jocul de dezvoltare): pornit cu `-batchmode -proba "<fișier>"`, jocul nu arată nicio fereastră și nu scoate niciun sunet. Trece singur prin meniu, un joc nou, vederile și ferestrele satului, o salvare reluată cu „Continuă” (toată starea, comparată câmp cu câmp), o bucată de drum, o luptă și fiecare scenă, apoi scrie câte un rând pentru fiecare: s-a încărcat, erori, materiale stricate, texte fără font, sprite-uri goale. Se închide singur în cel mult trei minute. Nu atinge salvările și opțiunile jucătorului: scrie în `salvari_proba`, golit la început.
  - Ce nu poate vedea: cum arată jocul pe ecran (o umbră sau o estompare care lipsește, un text ieșit din casetă, un ecran negru). Cu `-poze "<folder>"` face la sfârșit câte o poză a fiecărei scene și una a unei lupte de noapte, din camera ei.
- **Proba cu fereastră** (același fișier; `joc_nou.sh` o face la fiecare joc nou, `joc_nou.sh --ecran` o repetă): jocul cu fereastra lui adevărată, pornit cu `-proba`, fără `-batchmode`, pe un desktop Windows separat, care nu ajunge niciodată pe ecran (`_teste/revizie/unelte/desktop_ascuns.py`). Nu are sunet. Apasă singur F, „Opțiuni”, I, C, „Meniul principal”, „Continuă”, F2, „Pornește lupta”, F3 și F4 și face câte o poză a ecranului întreg, cu interfața, în `_teste/joc/lucru/ecran`. Pozele se privesc: așa îl vede și autorul. Cât joacă el, proba asta nu se face, ca placa video să fie a lui.

## Memoria jocului: `Tools/unity/Memoria.cs` (26 decembrie 2026; propus de Claude)

Ce ține fiecare scenă pe placa video, măsurat cu `Masoara` înainte și după, în MB: Baum 3430 → 942, un drum 1432 → 271, o trecere 1731 → 312, o luptă 1403 → 242 (plus imaginile celor care luptă, citite când se deschide). În jocul construit, cu tot cu ecrane: cel mult 3959 → 1403 în Full HD și 4150 → 1545 pe 2560×1440.

- **`Masoara`** spune, scenă cu scenă, câți MB țin imaginile pe placa video și sunetele în memorie, așa cum sunt importate acum, ce se citește doar la cerere și ce imagini mari au rămas necomprimate, cu motivul. Nu schimbă nimic.
- **`Pune`** face ca sunetele lungi (ambianțele, muzica) să se citească de pe disc cât se aud, în loc să fie despachetate întregi la deschiderea scenei: 375 MB în sat, înainte. Se rulează din nou după un sunet lung nou.
- **La cerere** (`Assets/Scripts/Interfata/LaCerere.cs`): imaginile din lovituri, portretele din discuții și prefab-urile luptătorilor nu mai vin odată cu satul. Fișele lor țin doar calea spre un fișier mic din `Assets/Resources/LaCerere/`, care duce la imagine; jocul o citește când are nevoie de ea și o lasă la schimbarea scenei. Ale unei lupte se citesc dinainte, pe lângă joc: când se deschide (și cei din valul al doilea) și la începutul fiecărei ture (`FisaLuptator.PregatesteImaginile`). Fișierele acelea le fac constructorii (`LovituraBuilder`, `LuptatoriBuilder`, `SatBuilder`) și intră în git. În cod nu se vede nimic: câmpul se citește ca înainte. Dacă vrei doar să știi dacă un luptător are prefab, întreabă `FisaLuptator.Gata`: `prefab` îl și citește.
- **Regula importului**, ținută de constructori: Unity comprimă o imagine cu variante mai mici (mipmaps) doar dacă laturile ei sunt puteri ale lui 2, iar una fără ele doar dacă laturile se împart la 4; altfel ține patru octeți de punct, nu unul. Deci variantele mai mici rămân doar la ce se vede mult mai mic decât e desenat.
- O formă desenată din cod trece prin `Forme.Una("<nume>", () => ...)`: se desenează o singură dată pe joc.
- În jocul construit, fiecare rând al probei ascunse spune câți MB de imagini sunt pe placa video în clipa aceea.

## Tabăra de noapte: `Tools/img/tabara.py`

Din imaginile generate în `Surse/Tabara/generate`, fiecare tabără cu focul stins e pusă exact peste cea cu focul aprins (`aliniaza.py`). Toate patru sunt aduse la 1920×1080, în `Assets/Art/Tabara/`. Detaliile: `Surse/Tabara/README.md`.

## Piesele celei de-a doua treceri prin interfață: `Tools/img/interfata_v2.py`

Taie și pregătește piesele generate în `Surse/Interfata/Actul2/v2`: semnul de carte (și, din el, butonul întreg al semnului), chenarul pătrățelelor, fundalul portretelor, rama vieții, iconițele echipamentului și ale rucsacului (două foi de 2×4). Pregătește și A-pose-urile din `Surse/Echipament`. Totul ajunge în `Assets/Art/Interfata` și `Assets/Resources/Echipament`. Detaliile: `Surse/Interfata/README.md`.

`arme_inventar.py [folder]` face desenele armelor din inventar (sabia lui Roderick, toporul lui Bram, cuțitele lui Finn, cartea Fratelui Elian, arcul Tessei), tăiate din desenele autorului sau făcute după ele, în `Assets/Resources/Echipament` sau, cu un folder, acolo. După ea se rulează `inventar_piese.py`. Detaliile: `Surse/Arme/README.md`.

`portrete_dialog.py` pune portretele dialogurilor (`Surse/Dialog/portrete.txt`: ale Actului 1, câte unul pe emoție) în `Assets/Art/Dialog/Portrete` și chenarul dialogului din Actul 1 în `Assets/Art/Interfata/Dialog` (`Surse/Dialog/README.md`).

`interfata_actul1.py` copiază piesele interfeței Actului 1 folosite acum și în Actul 2 în `Assets/Resources/Actul1`, cu numele lor de acolo:
- butoanele pătrate ale casei (și imaginea lor sub mouse), iconițele lor, plăcuța lui „Înapoi”, ochiul dialogului;
- panoul mic (`ui_panou`) și butoanele lui;
- din ecranul inventarului: foaia și desenele locurilor goale (`ui_slot_*`; fundalul, semnul și căsuțele nu mai sunt folosite);
- cartea; meniul de pornire și cel din joc (și piesele lor făcute pentru Actul 2, din `Surse/Revizie25dec/meniu`). După el se rulează `cartea_cronicii.py`, care mută puțin harta de pe masa meniului.

`cartea_cronicii.py` face piesele cărții de la „Joc nou”, în `Assets/Resources/Cartea` (foile, harta pe două foi, semnele de carte), și masa meniului (`Surse/Interfata/README.md`). Importul îl face `Tools/unity/MeniuBuilder.cs`.

`calendar.py` pune în `Assets/Resources/Calendar` calendarul de sub ceas (pozele, desenele lunilor, textele, săgețile și rombul), din `Surse/Interfata/calendar`; importul îl face `Tools/unity/CalendarBuilder.cs`.

`harta_provizii.py` face, din piesele care sunt deja în joc, lumina de sub mouse a plăcuței „Înapoi” și iconițele goale de rații și lemne de pe foile drumului (28 decembrie 2026).

Le citește `Assets/Scripts/Interfata/FonturiActul1.cs`. Autorul a dat voie (20 decembrie 2026).

`inventar_piese.py` face piesele inventarului și ale magazinului din desenul ales de autor (`Surse/Interfata/inventar_idei/D/piese`), în `Assets/Resources/Inventar`. Se rulează din rădăcina proiectului și scrie și `Surse/Interfata/inventar.txt` (importul și marginile, pentru `InterfataBuilder`), și `vazut.txt`, lângă piese (ce se vede din fiecare imagine). Se rulează din nou după un obiect, un vânzător sau un om nou: îi face umbra, lumina și conturul.

`tabara_piese.py` face la fel piesele taberei de noapte din desenul ales de autor (`Surse/Tabara/panou_idei/A/deseneaza.py`), în `Assets/Resources/Tabara`: cartonașele, etichetele, luminile, conturul fiecăruia, formele pentru mouse (`siluete.txt`) și zorii; cele două fundaluri de pe ploaie, fără foc, le ia gata pictate din `Surse/Tabara/v3/fundal`. Scrie și `Surse/Tabara/piese.txt`, pentru `InterfataBuilder`. Se rulează din nou când vine cineva nou la foc.

`font_instanta.py <font variabil> <greutatea> <font.ttf>` (în `Tools/`) scoate o singură greutate dintr-un font variabil. Așa e făcut `Assets/Resources/Fonturi/CinzelBold.ttf`, literele groase ale inventarului: `python Tools/font_instanta.py Assets/Fonts/Cinzel/Cinzel.ttf 700 Assets/Resources/Fonturi/CinzelBold.ttf`.

`taie_manechin.py [folder]` taie manechinul de paie al lecției din imaginea locului de antrenament din Actul 1 și îi scrie cele patru imagini (pe câmp, în picioare, lovit, fața) unde le ia jocul sau, cu un folder, toate acolo (`Surse/Manechin/README.md`).

`foaie_lata.py [folder]` face foaia lată de pergament a drumului (`Assets/Resources/Actul1/ui_foaie_lata.png`) din pergamentul meniului de pornire al Actului 1: marginile rupte, linia aurie și colțurile lui, fără lumina lumânării. În joc se întinde de la mijloc (`Assets/Scripts/Interfata/Pergament.cs`).

`merinde.py` pune iconițele merindelor din care se fac rațiile (pâinea, carnea, tocana, apa, laptele, berea, hribii), ale lucrurilor de seară (mierea, alifia, mușețelul, lumânările), a sunătoarei de pe marginea drumului și ale prăzii de vândut (blana de lup, pielea de mistreț), toate obiecte din Actul 1, în `Assets/Resources/Merinde`. Rețeta rației e în `Assets/Scripts/Sat/Ratia.cs`, iar ce lasă fiecare inamic, în `Assets/Scripts/Sat/Prada.cs`. O imagine nouă din folderul acesta (sau din `Assets/Resources/Poveste`) are nevoie de mipmap, filtru Trilinear și compresie High Quality, ca echipamentul: fără ele iese granulată în căsuțele inventarului.

`bucata_pune.py <bucata> <harta> <harta nouă> x0,y0,x1,y1 [margine]` lipește la loc, cu marginile pierdute, o bucată de hartă repictată (podul cu garnizoana, pe harta Sectorului 7).
