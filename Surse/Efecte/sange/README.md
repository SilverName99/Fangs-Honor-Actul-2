# Petele de sânge din lovitură

Imaginile stau doar pe PC (prin `.gitignore`); în git intră doar textele de aici.

Cerute de autor pe 17 decembrie 2026: sângele din lovitură să semene cu cel din DD (pete mate, ca de vopsea, aruncate pe cel lovit și pe ecran, la întâmplare), în locul stropului lucios de până atunci (`Assets/Art/Interfata/Efecte/Sange.png`, care rămâne doar ca rezervă).

## Ce s-a generat

**Nano Banana 3** (Higgsfield), 2K, 3:2, două imagini, 1,5 credite (1129,25 → 1127,75), cu acordul autorului. Fiecare are șase pete separate pe alb: două mari, două medii și două stropiri mici. Promptul:

> A sheet of six separate blood splatters for a dark gothic fantasy game, in a hand-drawn ink comic style: flat matte dark crimson and brick-red paint, rough dry-brush blotches with torn, ragged edges, splashed drops, spray specks and a few short drips, uneven density like blood thrown by a blow. No shine, no gloss, no highlights, no 3D, no liquid reflections. Different shapes and sizes: two big splashes, two medium blotches, two small sprays. Each splatter isolated, with wide pure white space between them, on a pure solid white background. No text, no frame, no shadows.

- `pete_1.png`, `pete_2.png`: cele două foi, cum au ieșit.

## În joc

`python Tools/img/pete_sange.py` le scoate de pe alb (opacitatea vine din cât lipsește verdele, iar culoarea cernelii e scoasă înapoi din alb) și le desparte după formă: fiecare pată își ia stropii ei. Ies 12 imagini, `Assets/Art/Efecte/Sange/Pata_01.png` … `Pata_12.png` (01–02 și 07–08 mari, 03–04 și 09–10 medii, restul stropi mici). `Tools/unity/EfecteBuilder.cs` le pune în `EfecteLumina.pete`.

La fiecare lovitură care nimerește, pentru fiecare lovit se aleg la întâmplare: o pată pe pieptul lui, una mare în spatele lui (aruncată dinspre cel care lovește), stropi care zboară de pe el și o pată mare pe ecran, în jurul lui. La o lovitură critică sunt cu 30% mai mari. Noaptea se întunecă, la fel ca imaginile.
