# Roderick și Bram pe drum: desenele de mers și de stat pe loc (tura de noapte, 24 → 25 decembrie 2026)

Imaginile stau doar pe PC (prin `.gitignore`); în git intră fișierul acesta și `../pregateste.py`.

Ai spus pe 23 decembrie: „Poți și genera pentru Bram și Roderick câte o imagine în care ei merg, ca să ai cu ce să lucrezi.” Sunt aici, făcute ca desenele de mers ale lui Vale, Elian și Finn (`Surse/Vale/vale_mers.png`, `Surse/Elian/elian_mers.png`, `Surse/Finn/finn_mers.png`): din lateral, spre dreapta, în poza de contact (piciorul din față pune călcâiul, cel din spate împinge), pe fundal transparent, tăiate la ce se vede și aduse la 1600 px înălțime. Am adăugat și câte un desen de stat pe loc, ca `finn_odihna.png`: fără el, când grupul se oprește, cei doi ar sta în poza de luptă, cu arma scoasă, lângă ceilalți trei care stau liniștiți.

| Fișier | Ce e | Credite |
|---|---|---|
| `roderick_mers.png` (866×1600) | Roderick mergând, în haina Străjii din Actul 1, cu sabia la șoldul stâng (cel dinspre fundal), ca în A-pose | 1,5 |
| `bram_mers.png` (1060×1600) | Bram mergând, cu șorțul, ciocanul și cleștele în buzunar, fără topor (ca Vale, care merge fără arme) | 1,5 |
| `roderick_odihna.png` (588×1600) | Roderick stând pe loc, din trei sferturi, spre dreapta, cu brațele pe lângă corp | 1,5 |
| `bram_odihna.png` (1041×1600) | Bram stând pe loc, la fel | 1,5 |

În `generate/` sunt sursele neatinse (1664×2496) și cele două variante nefolosite:
- `roderick_mers_gen_2.png`: **respinsă**: mânerul sabiei e desenat pe piept, iar lama iese prin spate (3 credite pe cele două variante ale lui Roderick, 1,5 irosit);
- `bram_mers_gen_2.png`: bună, aproape la fel cu cea aleasă, doar mai mică în cadru.

**Privite lângă Actul 1:** fețele sunt ale lor (Roderick: părul închis cu fire albe la tâmple și barba scurtă; Bram: barba roșcată cu vârful alb și codița împletită cu inel, basmaua), iar hainele sunt cele din A-pose, cu aceleași culori. Mâinile și cizmele n-au greșeli.

**Ce s-a făcut cu ele** (24 decembrie, fără Unity și fără credite): curățate, tăiate în bucăți, puse pe oase, cu mersul și statul pe loc. Cum arată: `planse/` (întâi `cinci_in_mers.jpg`, `grup_pe_drum.jpg` și cele trei GIF-uri; pe magenta, verificarea tăieturilor: `*_incheieturi.jpg`, `*_mijloc.jpg` și `*_odihna_cadre.jpg`). Cum s-au făcut: „Pe drum”, în `Surse/Roderick/README.md` și `Surse/Bram/README.md`. **Sunt în joc** din 25 decembrie 2026: pașii din Editor, făcuți, sunt în `UNITY.md`. Desenele de aici nu sunt la aceeași scară între ele (fiecare e adus la 1600 px); pe drum, mărimea o dă fața, iar Bram e mai scund.

## Cum s-au făcut

Seedream 5.5, 2K, fundal transparent, 2:3 (rețeta desenelor de mers ale lui Elian și Finn), cu **A-pose-ul din față și din spate și portretul** fiecăruia din Actul 1 (`Personaje/Roderick Lightfinder/Roderick A pose fata.png`, `… spate.png`, `Roderick Lightfinder normal.png`; `Personaje/Bram Emberforge/Bram A pose fata.png`, `… spate.png`, `Bram Emberforge normal.png`) și cu `Surse/Vale/vale_mers.png` pentru poză și încadrare. Tăiate cu `python Surse/Revizie25dec/pregateste.py mers` (ca `Tools/img/crop_alpha.py --height 1600 --margin 12 --threshold 30`).

Roderick, mersul:

> The man of images 1, 2 and 3, walking, drawn for a 2D game. Exactly the same man: the same face, greying dark hair and short beard as in image 3; the same dark navy quilted tunic with gold trim and the two small gold diamonds on the chest, the same crossed leather belts, leather bracers, dark trousers and tall brown boots as in images 1 and 2; his long steel sword hangs at his left hip as in image 1, on the far side of his body. Pose and framing exactly as in image 4: his whole body in strict side view, walking to the right, in the contact pose of a walk cycle: the front leg straight with the heel just touching the ground, the back leg pushing off on its toes, the arms swinging naturally opposite to the legs, hands empty and relaxed, back straight like an old soldier, head level, looking ahead to the right. Do not change his design or his colours. Framing: the whole body from the top of the head down to the soles inside the frame, nothing cut off, with a little empty space around. Painterly semi-realistic illustration in exactly the style of images 1 and 2, warm lighting. Transparent background, nothing else in the image: no ground, no shadow on the ground, no effects, no text.

Bram, mersul: la fel, cu *The stocky blacksmith of images 1, 2 and 3 … the same broad bearded face, the red-brown beard with its braid and the tan bandana tied at the back of the head as in image 3; the same rolled-up linen shirt, the same long brown leather apron with the crossed straps on the back and the pocket with the hammer and the tongs, the same baggy brown trousers and heavy boots, the same short, very broad and heavy build with thick forearms … a heavy rolling walk with a shorter stride than a tall man's, the arms swinging a little away from the body opposite to the legs, big hands empty and relaxed … No axe and no weapon.*

Statul pe loc: aceleași cuvinte despre om, cu desenul de mers ales ca imaginea 1 (ca să iasă pictat la fel), A-pose-ul din față, portretul și `Surse/Finn/finn_odihna.png` pentru poză: *standing still on the road … his whole body in three-quarter view facing right, standing relaxed and straight like an old soldier at ease, his weight on both legs, feet a little apart, both arms hanging loosely at his sides, hands empty and relaxed, head level, looking ahead to the right* (la Bram: *standing relaxed and solid … both thick arms hanging loosely at his sides a little away from the body*).

## Alegeri făcute fără tine

- **Roderick e în haina din Actul 1**, fără mantia și rucsacul din „Drumul trezirii” (`Roderick A pose la drum.png`): nici Vale, Elian și Finn n-au rucsac pe drum.
- **Bram merge fără topor.** În luptă îl are; pe drum, ca la Vale, arma apare abia în desenul de luptă.
