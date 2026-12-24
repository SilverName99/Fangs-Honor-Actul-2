# Ilustrațiile întâmplărilor de pe drum (tura de noapte, 24 → 25 decembrie 2026)

Imaginile stau doar pe PC (prin `.gitignore`); în git intră fișierul acesta și `../pregateste.py`.

Ai acceptat pe 23 decembrie „câte o ilustrație la cele patru evenimente, în stilul Actului 1”. Sunt aici, plus garnizoana de la pod. Fiecare e în două mărimi: `<id>.png` (1280×600, fâșia cerută de planul turei pentru panoul întâmplării: `Assets/Resources/Evenimente/<id>.png`) și `<id>_16x9.png` (1920×1080, imaginea întreagă, pentru ilustrația în ramă din anexa drumului). Niciun om din grup nu apare în ele: se văd cum le vede grupul, de pe drum.

| Întâmplare | Fișier | Ce se vede | Credite |
|---|---|---|---|
| O haită de lupi (`lupi`) | `lupi.png` | trei lupi cenușii, slabi, cu coastele la vedere, ies din desiș pe cărarea pădurii, cu botul jos; lupul e cel din Actul 1 | 2 |
| Un mistreț în drum (`mistret`) | `mistret.png` | mistrețul Actului 1 scurmă în mijlocul drumului, între marginea pădurii și un lan de grâu (întâmplarea apare și în pădure, și în lanuri), și se uită drept la tine | 2 |
| Un călător (`calator`) | `calator.png` | un bătrân cu pălărie și manta peticită, cu toiag, își duce de funie măgarul încărcat cu coșuri de pâine | 2 |
| O căruță răsturnată (`caruta`) | `caruta.png` | căruța pe o parte, în șanț, lângă lan, cu o roată ruptă, hulubele goale și doi saci din care curge grâul; nimeni în jur | 2 |
| Garnizoana de la pod (`bariera_pod_piatra`) | `bariera_pod_piatra.png` | podul de piatră, palisada cu steagurile roșii ale orcilor, bariera de pari și cei patru orci la foc: doi războinici, zdrobitorul și aruncătorul din Actul 1 | 2 |
| Podul, după ce cade garnizoana (`pod_liber`) | `pod_liber.png` | același loc fără orci: bariera ruptă, steagurile jos, focul stins | (0,75, la locuri) |

**De știut:**
- La **călător**, fâșia de 1280×600 îl taie de la glezne în jos (el ține toată înălțimea imaginii); în `calator_16x9.png` e întreg.
- La **mistreț**, pe dealul din fund se vede o ruină mică, luată de model din imaginea porții de piatră dată ca stil. Nu înseamnă nimic; dacă te încurcă, se șterge.
- **Călătorul** e un om nou, fără nume: l-am făcut cât mai obișnuit (bătrân, barbă albă scurtă, pălărie de pâslă). Dacă îl vrei altfel, se reface.
- **Garnizoana** arată cei patru orci din textul de acum; câți sunt de fapt rămâne de hotărât de tine.
- Căruța e pictată spre apus, celelalte ziua; întâmplările vin cât merge grupul, între 7 și 19.

## Cum s-au făcut

GPT Image 2.6, 2K, high, 16:9 (cu el au ieșit cel mai aproape de Actul 1 și zonele sătucului, pe 19 decembrie). Sursele generate, neatinse, sunt în `generate/`; `python Surse/Revizie25dec/pregateste.py evenimente` taie din ele cele două mărimi (tabelul `EVENIMENTE` din script spune de unde începe fâșia).

Referințele de stil sunt picturi ale Actului 1 **fără oameni** (cele pregătite în `../locuri/mari/`: podul ars, poarta de piatră, copacul), ca modelul să nu pună oameni; pentru fiare și orci, desenele lor din Actul 1.

Începutul, la toate:

> A painted game illustration in exactly the style of images 1 and 2 (paintings from the same game): richly detailed semi-realistic digital painting, an autumn medieval fantasy land, earthy slightly desaturated colours with orange and red leaves, soft mist, deep shadows, crisp painterly detail, cinematic 16:9 composition.

și sfârșitul: *Keep [subiectul] in the middle band of the picture; the top and the bottom edges hold only [cer, crengi, drum]. No text, no letters, no frame, no interface.*

- **Lupii** (podul ars; `Harta Satul/Padure/Padure - imagine de zona.png`; `Personaje/Lup/Lup idle.png`):
  > Scene: a forest road in autumn, seen from the road by travellers who have just stopped. Three gaunt grey wolves, thin with hunger, come out of the thicket and close in slowly, heads low, eyes on the viewer, ribs showing under their fur: one stands in the middle of the dirt path a few steps ahead, one steps out of the ferns on the left, one comes from behind a trunk on the right, a little further back. The wolves are the wolf of image 3: the same grey fur, build and head. The forest is the forest of image 2: tall dark pines and old oaks with orange leaves, ferns, moss, pale shafts of light through the mist, fallen leaves on the path. Daylight under an overcast sky, tense and quiet. No people, no hands, no weapons anywhere in the picture.
- **Mistrețul** (poarta de piatră; pădurea; `Personaje/Mistret/Mistres idle.png`):
  > Scene: a dirt road at the edge of an autumn forest, with a field of ripe wheat on its other side, seen from the road by travellers who have just stopped. A big wild boar stands in the very middle of the road: it has been rooting up the earth with its snout and has just lifted its head to look straight at the viewer; it does not move aside. The boar is the boar of image 3: the same reddish-brown bristly fur, heavy shoulders and big curved tusks. Churned earth and torn roots around it, fallen leaves on the road, old oaks with orange leaves and dark pines on the left, the wheat and a low wooden fence on the right. No people, no hands, no weapons anywhere in the picture; only the one boar, no other animals.
- **Călătorul** (poarta de piatră; podul ars; `Personaje/Negustorul/Negustor normal.png`, pentru felul în care sunt pictați oamenii):
  > … People are painted as in image 3 (a character from the same game): the same level of realism, the same brushwork and worn, hand-made medieval clothes. Scene: an old traveller leading a loaded donkey comes towards the viewer along a dirt road in open autumn country. He is a thin old man with a short white beard and a weathered, kind face, in a worn wide-brimmed felt hat, a patched brown wool cloak over a linen shirt, a walking staff in one hand and the donkey's rope in the other; he lifts his chin a little in greeting. The small grey donkey carries two wicker panniers full of round bread loaves under a cloth, a rolled blanket and a few sacks. A low stone wall and dry grass along the road, a few trees with orange leaves, hills in the mist behind. Only the old man and his donkey: no other people, no other animals, no weapons.
- **Căruța** (copacul; poarta de piatră; `…/Prima zi/drum_amintire_plecare.png`, pentru căruță):
  > Scene: an overturned farm cart lies on its side in the ditch beside a dirt road between fields of ripe wheat. It is a plain wooden farm cart like the cart of image 3, but empty and wrecked: one wheel is broken, its spokes snapped, the other wheel hangs in the air; the two shafts lie empty in the dust with the cut harness straps; a few sacks have spilled into the grass, one torn, with grain running out of it. Nobody is around. Dry grass and thistles in the ditch, the wheat on both sides, a line of trees with orange leaves and misty hills far behind. Quiet and uneasy. No people, no bodies, no horses, no animals at all, no weapons.
- **Garnizoana** (bucata de hartă cu podul și tabăra orcilor, `Surse/Sector7/pod/zi_a.png`; `Harta Satul/Poarta/Poarta blocata.png` pentru palisada și steagurile orcilor; `Orc normal idle`, `orc_zdrobitor_idle`, `orc_aruncator_idle`; podul ars):
  > A painted game illustration in exactly the style of images 2 and 6 … Scene: an old stone bridge held by a garrison of orcs, seen from the road on the near bank, from a little distance, as travellers coming along the road see it. An arched bridge of grey stone crosses a fast river. On the near bank, beside the road, stands a palisade of sharpened logs with two hide tents and a campfire inside; the orcs' red banners with a pale skull, like the banners of image 2, hang from poles. A barrier of crossed sharpened stakes closes the road at the head of the bridge. Four orcs wait around the fire with their weapons at hand, in the middle distance: two warriors like image 3, a heavy crusher with a great hammer like image 4, and a thrower with throwing axes like image 5: the same green-brown skin, tusks, spiked leather armour and red loincloths with a skull. Fields of ripe wheat and trees with orange leaves on both banks, smoke rising from the fire, overcast afternoon light. The place is the bridge and the camp of image 1 (a map of it, seen from above), here seen from the ground. No humans anywhere in the picture; only the four orcs.

Toate au ieșit din prima. Le-am privit întregi și de aproape (fețe, mâini, labe): n-am găsit greșeli de desen.
