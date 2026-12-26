# Orcii: Craniile Sângerii

**De văzut întâi:** `planse/orcii_toti.jpg`, toți orcii, cu câte două abilități fiecare, și palisada de la pod, cu Stegarul și Toboșarul (machetă, nu captură din joc).

Cerut de autor în 24 decembrie 2026: orcii obișnuiți să arate diferit, fiecare să aibă cel puțin două abilități, să mai fie câteva feluri de orci, iar celor de acum să nu le lipsească nicio imagine. Orcul colector e mort: niciunul nu e el și nu-i seamănă.

## Ce este

| Orc | Folder | Ce are nou |
|---|---|---|
| Orcul (cel de acum) | `Surse/Orc` | răcnetul, ferit, căzut, în picioare; atacul și lovitul, aduse la culoarea lui |
| Orcul, cu blană de lup | `Orc2/` | tot, și oase |
| Orcul, cu coif și zale | `Orc3/` | tot, și oase |
| Zdrobitorul | `Surse/Zdrobitor` | ciocanul ridicat (și pe câmp), ferit, căzut, în picioare |
| Aruncătorul | `Surse/Aruncator` | toporul zimțat, ferit, căzut, în picioare |
| Toboșarul | `Surse/Tobosar` | bățul de tobă, ferit, căzut, în picioare |
| **Scutașul** (nou) | `Scutas/` | tot, și oase |
| **Vânătorul** (nou) | `Vanator/` | tot, și oase |
| **Stegarul** (nou) | `Stegar/` | tot, și oase; la pod vine cu Toboșarul, abia după ce joci podul |

**În joc din 25 decembrie 2026**, toți: imaginile noi ale celor patru orci de până acum (pasul 4_03, `orci_aplica.py --part acum`), apoi Orc2, Orc3, Scutașul, Vânătorul și Stegarul (pasul 4_04, `--part noi`; comenzile, în `_teste/revizie/runda2/ramuri/LIPIRE_ORCI.md`). Vânătorul și Stegarul se văd deocamdată doar în lupta de probă (F2): pe drum, Vânătorul vine cu pasul `C2`, iar la pod, Stegarul vine cu pasul `T`.

## Ce e în folder

- `poze/`: imaginile gata. `generate/`: cele neatinse. Rețetele și înălțimile: `README_A.md` (orcii de acum, Orc2, Orc3), `README_B.md` (Scutașul, Vânătorul) și `README_C.md` (Stegarul).
- `Orc2/`, `Orc3/`, `Scutas/`, `Vanator/`, `Stegar/`: desenul curat, oasele (`*_lupta.rig.json`), mișcarea (`*_lupta_idle.txt`) și Animator-ul (`*_stari.txt`).
- `unity/`: PSB-urile și `.rig.txt`, gata de copiat.
- `orci_aplica.py`: pune pozele și rândurile la locul lor. Fără `--scrie` doar spune ce ar face.
- `unelte_a/`, `unelte_b/`, `unelte_c/`, `unelte_d/`: scripturile. `unelte_c/plansa_toti.py` reface planșa cea mare.
- `planse/oase_*.jpg`: contururile, câte opt cadre din mișcarea fiecăruia și încheieturile mărite.

Imaginile și PSB-urile stau doar pe PC; în git intră textele.

## Cum se mișcă fiecare

| Orc | PPU | O respirație | Cum stă |
|---|---|---|---|
| Orc2 | 188 | 1,98 s | ca orcul de acum (1,8 s), puțin mai rar |
| Orc3 | 188 | 2,16 s | mai greu, cu fierul pe el: coboară mai puțin |
| Scutașul | 206 | 2,6 s | abia se mișcă; scutul și mâna de pe el stau nemișcate, trupul respiră în spatele lor |
| Vânătorul | 195 | 1,36 s | pe arcuri; se leagănă pânza roșie, panglica suliței și iepurii |
| Stegarul | 190 | 2,9 s | bătrân și greu: respiră adânc și rar; steagul stă înfipt, pânza lui se leagănă, barba și toporul vin cu o clipă mai târziu |

- **Scutul, sulița și topoarele nu se îndoaie.** Sulița merge cu brațele, ca o singură bucată.
- **Scutul e „plantat”** ca o talpă (`plant=brat_sus_s,antebrat_s,scut`): de aceea rămâne pe loc. Cele două oase ale brațului nu duc niciun pixel.
- **Steagul e „plantat” la fel**: bățul, stinghia și pumnul nu se mișcă deloc, iar brațul se îndoaie din cot după trup. Pânza are trei oase ale ei (`flamura_1`–`flamura_3`) și trece pe sub băț. Coapsele se strâng puțin când coboară trupul: picioarele lui sunt drepte, iar un genunchi îndoit s-ar fi dus în lături.
- **`poala`**: fâșia de pânză din spatele coapselor e o bucată separată, desenată sub picioare. Fără ea, când se îndoaie genunchiul, se vedea fundalul între coapsă și pânză.

## Cum luptă cei noi

Regulile stau în `Assets/Scripts/Lupta/RegulaInamic.Orci.cs`. Pe înțelesul jucătorului, aceleași reguli sunt pe fișa fiecăruia (rândurile `regula=` din `Surse/luptatori.txt`). Cele trei înfățișări ale orcului au același nume și aceeași regulă.

- **Scutașul**: Pavăza, când un orc de lângă el sau din spatele lui a pierdut jumătate din viață (dintre mai mulți, cel cu cea mai puțină). Cât îl păzește, loviturile le primește el. Altfel, Izbitura cu scutul, în primul de la îndemână. Amețit sau orbit, îl lasă pe loc.
- **Vânătorul**: Sulița, pe linia unde stau doi de-ai noștri. Cât n-are niciun orc în față, o tură din două stă la pândă, ghemuit și pe câmp, și răspunde celui care îl lovește de aproape.
- **Stegarul**: până la pasul T lovește ca un orc și e doar în lista F2.

Unde stau: al patrulea om al nostru aduce în palisada de la pod un Scutaș, la mijloc, pe linia de sus (`sector_bariera=` din `Surse/Sector7/sector.txt`). Vânătorul așteaptă evenimentul „Fum printre copaci” (pasul C2). Înfățișările orcului se împart singure, ca doi la fel să nu stea alături (`Calatoria.Fisele`).

## Cum se refac

Din rădăcina proiectului, în Git Bash (Python cu Pillow, numpy și opencv-python); la fel pentru `Orc3`, `Scutas`, `Vanator`, `Stegar`:

```bash
N=Orc2; n=orc2; B=_teste/orci/$N
python Tools/rig/rig_cut.py  Surse/Orci/$N/${n}_lupta.rig.json $B
python Tools/rig/rig_mesh.py $B Surse/Orci/unity/$N.rig.txt
python Tools/rig/rig_psb.py  $B Surse/Orci/unity/$N.psb
python Tools/rig/rig_anim.py foaie Surse/Orci/$N/${n}_lupta_idle.txt $B _teste/orci/$N.jpg --rig Surse/Orci/unity/$N.rig.txt
python Surse/Orci/unelte_c/plansa_toti.py
```

Comenzile din Editor: `LIPIRE_ORCI.md`, partea 2.

## Ce e propus, nu hotărât

Numele (Scutașul, Vânătorul, Stegarul), cifrele, abilitățile și locurile unde apar sunt **propuse de Claude**; cifrele vin din simulator (`_teste/revizie/date/orci_abilitati.md`).
