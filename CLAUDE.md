# Fangs&Honor Actul 2

Joc 2D în Unity, inspirat din Darkest Dungeon (nu o copie), cu multă poveste și ilustrații în stilul din Actul 1. Designul e în `jocul_nou.md`: e sursa de adevăr, cu marcajele „decis de autor”, „propus de Claude” și „de hotărât”. Nu trata ce e „propus” sau „de hotărât” ca decis.

## Proiectul

- Unity **6000.7.0f1** (6.7 LTS, instalat din Hub). Nu instala alt editor și nu face upgrade fără să întrebi.
- Șablonul Universal 2D: URP cu 2D Renderer, plus 2D Animation, PSD Importer, Sprite Shape, Tilemap.
- `com.unity.pipeline` e în proiect, pentru `unity command` (Claude conduce Editorul deschis).
- Fără Unity Cloud (creat cu `--no-cloud`).
- Unity CLI: `unity` (în `%LOCALAPPDATA%\Unity\bin`).

## Cum lucrezi

- Pentru orice treabă în Unity, încarcă skill-ul `unity:using-unity` și urmează skill-ul potrivit (de ex. `unity-cli`, `unity-package-management`), nu din memorie.
- Comenzile `unity` care ating AppData sau registrul (`terms`, `open`, `auth`, Hub) le rulezi în terminalul aplicației, nu în shell-ul sesiunii: acolo AppData și registrul sunt o copie privată.
- Cu un Editor deschis, schimbi scenele și prefab-urile prin `unity command ... --project-path "<calea proiectului>"`, nu editând YAML-ul de mână.
- Pachetele se adaugă doar prin `unity-package-management`, nu editând `Packages/manifest.json`.
- Git: fiecare fișier din `Assets/` intră în commit cu `.meta`-ul lui, în afară de media (mai jos); `Library/`, `Temp/`, `Logs/`, `UserSettings/` nu intră niciodată.
- Media nu intră în git (decis de autor): imaginile, sunetele și video-urile din `Assets/` (png, jpg/jpeg, psb, psd, webp, mp3, wav, ogg, mp4) stau doar pe PC, prin `.gitignore`; `.meta`-urile lor intră. O clonă nouă nu le are, deci nu le șterge de pe disc. Un tip media nou se adaugă în `.gitignore` înainte să apară în `Assets/`. Git LFS (`.gitattributes`) rămâne doar pentru alte binare (de ex. fonturi).
- Imaginile din Actul 1 (folderul „Fangs&Honor Visual Novel” de pe desktop) sunt doar referință de stil; nu le folosi și nu le copia până nu cere autorul.
- Personajele din oase se fac cu uneltele din `Tools/`: tăierea desenului, PSB-ul, scheletul și animațiile (vezi `Tools/README.md`).
- Cu autorul vorbești în română, scurt.
