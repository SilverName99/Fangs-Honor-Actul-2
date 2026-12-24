# Ideea A: „Pe rând, la foc”

Vorbești cu câte un om. Oamenii de la foc sunt meniul: fiecare are la cap o etichetă de piele cu treaba lui de acum.
Jos, o singură întrebare („Ce face Finn în seara asta?”), cinci cartonașe mari, noaptea pe scurt și „Dormi”.

- `ecran.png`: seara de la pod, cu patru oameni, Finn ales
- `sase.png`: șase oameni, în pădure, Bram ales
- `grea.png`: plouă, fără lemne, 2 rații la patru oameni
- `deseneaza.py`: toate măsurile; tava și literele vin din `Surse/Interfata/inventar_idei/D/deseneaza.py`

## Cum se folosește

**Cu mouse-ul:** apeși pe un om sau pe eticheta lui și devine cel ales: lumină, inel de aur sub saltea, fața lui jos. Apeși pe un cartonaș și treaba i se schimbă pe loc, în etichetă și în „Noaptea, pe scurt”. Fața de jos trece la următorul. Cu mouse-ul ținut pe un cartonaș apare explicația lungă, care e deja scrisă în joc (`Info.cum`).

**Cu tastele:** Tab, următorul (Shift+Tab, cel dinainte); 1–5 sau săgețile, treaba; Enter, „Dormi”; I, rucsacul; Esc, meniul.

„Ca aseară” și „Împarte singur” sunt mici, sub „Pentru toți deodată”. Cine n-a primit nimic se odihnește, iar eticheta lui o arată de la început.

## Ce spune când e rău (`grea.png`)

- La foc: castronul gol și „flămând”, cu roșu, la cei care nu mănâncă.
- În dreapta: rândurile cu necazuri devin roșii („Fără lemne, focul nu arde”, „Flămânzi: Finn, Roderick”).
- Pe cartonașe: ce ajută („+1 braț de lemne: focul arde”) și ce nu ajută („din 2 rații, tot doi mănâncă”).

## Ce cere de la cine construiește

- Funcția rămâne; se schimbă doar desenul: din tabelul cu 30 de butoane rămân cinci cartonașe, ale celui ales.
- Bucățile din `inventar_idei/D/piese/` (tava, scândura, butoanele, bara), plus trei noi, care se taie din `deseneaza.py`: cartonașul stins, cartonașul aprins, eticheta (întinse pe felii; vârful etichetei e o imagine separată).
- Desenele treburilor sunt cele din `Assets/Art/Interfata/Tabara`, la 106 px în tavă și 84 px la foc.
- Inelul e `ui_lupta_inel`, sub saltea, peste umbră; ceilalți oameni sunt la 80% lumină. Conturul de lumină al alesului e o imagine de om, din silueta lui (ca la rucsac), una pentru fiecare stare.
- Locul etichetei: capul omului, `CAP` în script, în lățimi de imagine față de `sector_tabara_loc`.
- Interfața de sus a hărții se ascunde cât e deschis panoul; rămâne doar rucsacul.
- Textele scurte de pe cartonașe se socotesc cu regulile din `TreburiTabara` (de ex. `SansaAtac`, `Flamanzi`), ca și cum omul ar face treaba aceea.
