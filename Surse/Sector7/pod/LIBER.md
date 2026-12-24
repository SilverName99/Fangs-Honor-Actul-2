# Podul de piatră, după ce cade garnizoana

Pe harta Sectorului 7, după ce învingem garnizoana, palisada rămâne goală. Steagurile sunt jos (au rămas doar două prăjini rupte), corturile, focul și fumul nu mai sunt, bariera e ruptă și trasă la cele două margini ale drumului, iar drumul peste pod e deschis. Noaptea s-au stins și focul, și făclia de la poartă. Restul hărții e neatins, pixel cu pixel.

De văzut: `liber_inainte_dupa.png` (înainte și după, ziua și noaptea, la mărimea din joc și de aproape) și `liber_in_joc.png` (pe o captură adevărată).

| Fișier | Ce e |
|---|---|
| `liber_zi.png`, `liber_noapte.png` | peticele: 264×268 px, cu margini moi, transparente unde nu s-a schimbat nimic |
| `liber_zi_gen.png` | bucata de zi repictată, neatinsă (2720×1530, cât `zi_a.png`) |
| `liber.py` | le reface pe amândouă: `python Surse/Sector7/pod/liber.py`, din rădăcina proiectului |

**Unde stau.** Colțul din stânga sus al peticelor e la **(1252, 1328)** pe harta 1:1 (`sector_zi.png`, `sector_noapte.png`, 3840×2160), adică la (626, 664) pe harta de 1920×1080 din joc.

**Cum s-au făcut.** Ziua: `zi_a.png` (bucata din care e făcută garnizoana de acum), editată cu Nano Banana 3 după o mască (0,75 credite). Din editare s-a păstrat doar ce s-a schimbat cu adevărat. Noaptea a ieșit din zi, din unealtă: culorile sunt învățate din perechea de acum și din harta de dinainte de garnizoană (`generate/v8_zi.png`, `v8_noapte.png`).

Promptul editării, pe scurt: „Only the small raiders' camp and its road barrier change: the camp has been defeated and abandoned [...] The three red banners are taken down [...] The barrier of crossed sharpened stakes at the end of the stone bridge is broken and dragged aside: the pale dirt road coming off the bridge is completely open [...] Inside the wooden palisade it is empty [...] The palisade walls [...] stay exactly as they are".

## De pus în joc (pentru Claude, la Editor)

Nicio cheie de acum nu poate arăta altă imagine după un semn: `sector_loc_dupa=` schimbă doar textul, iar `personaj=...|semn=` are o singură imagine, fără noapte. Lipsesc rândurile de mai jos.

Se schimbă imaginea întreagă a hărții, nu se pune un petic peste ea: așa o are și harta mică de pe drum (`Calatoria.HartaZi`), iar la amurg și pe marginile moi nu se vede garnizoana veche prin petic. Peticele se pun peste hartă în `sat_imagini.py`, la mărimea mare. Încercat pe copii: fundalurile de acum ies identice, iar cel liber diferă de ele doar în petic; rândurile C# se compilează.

1. `Surse/Sector7/sector.txt`, sub `fundal=`:

   ```
   # harta după un semn al poveștii: fundal_dupa=<semn>|<petic zi>|<petic noapte>|<x>,<y> (colțul din stânga sus, pe imaginea de la fundal=)
   fundal_dupa=pod_liber|Surse/Sector7/pod/liber_zi.png|Surse/Sector7/pod/liber_noapte.png|1252,1328
   ```

   și, la `sector_loc_dupa=pod|pod_liber|`, se poate adăuga acum în text: „Steagurile sunt jos.”

2. `Tools/img/sat_imagini.py`, în `main()`, chiar înainte de `def poligon(text):`

   ```python
       # harta după un semn al poveștii: petice puse peste fundal= (fundal_dupa=<semn>|<petic zi>|<petic noapte>|<x>,<y>)
       for linie in spec.get('fundal_dupa', []):
           f = linie.split('|')
           x, y = (int(v) for v in f[3].split(','))
           for sufix, petic, sursa in zip(sufixe, f[1:3], spec['fundal'][0].split('|')):
               img, p = incarca(os.path.join(radacina, sursa)), incarca(os.path.join(radacina, petic))
               loc = img[y:y + p.shape[0], x:x + p.shape[1]]
               loc[..., :3] += (p[..., :3] - loc[..., :3]) * p[..., 3:4]
               if img.shape[:2] != (H, W):
                   img = redimensioneaza(img, W, H)
               img[..., 3] = 1.0
               fundaluri.append(img)
               nume_fundal.append(f'fundal_{f[0]}{sufix}')
   ```

3. `Assets/Scripts/Sat/FundalDupaSemn.cs`, nou:

   ```csharp
   using UnityEngine;

   namespace FangsHonor.Sat
   {
       /// <summary>
       /// The view's background once a sign of the story is set (fundal_dupa= in its spec): the sector's map with the bridge
       /// free of its garrison. Both pictures change whole, day and night, so the road's small map
       /// (<see cref="Calatoria.HartaZi"/>) has the change too.
       /// </summary>
       [RequireComponent(typeof(ZiNoapte))]
       public class FundalDupaSemn : MonoBehaviour
       {
           [Tooltip("Semnul poveștii după care se schimbă imaginea.")]
           public string semn;
           public Sprite zi, noapte;

           ZiNoapte m_Fundal;
           Sprite m_Zi, m_Noapte;   // the pictures from before the sign

           void Awake()
           {
               m_Fundal = GetComponent<ZiNoapte>();
               m_Zi = m_Fundal.zi.sprite;
               m_Noapte = m_Fundal.noapte.sprite;
               Arata();
           }

           void OnEnable() => Arata();
           void Update() => Arata();   // the sign may come (or go, from F2) with the map on the screen

           void Arata()
           {
               if (m_Fundal == null) return;
               bool dupa = Povestea.Are(semn);
               if (m_Fundal.zi.sprite == (dupa ? zi : m_Zi)) return;
               m_Fundal.zi.sprite = dupa ? zi : m_Zi;
               m_Fundal.noapte.sprite = dupa ? noapte : m_Noapte;
           }
       }
   }
   ```

4. `Tools/unity/SatBuilder.cs`, în `Vedere(...)`, chiar înainte de `// the places you can click`:

   ```csharp
           // the background once a sign of the story is set (fundal_dupa=): the sector's map with the bridge free
           foreach (var f in All(spec, "fundal_dupa").Select(F))
           {
               var fd = fundal.AddComponent<FundalDupaSemn>();
               fd.semn = f[0];
               fd.zi = Import($"{dosar}/fundal_{f[0]}.png", 1f, false);
               fd.noapte = Import($"{dosar}/fundal_{f[0]}_noapte.png", 1f, false);
           }
   ```

5. `python Tools/img/sat_imagini.py Surse/Sector7/sector.txt Assets/Art/Sector7`, apoi satul se reface ca de obicei. Apar două imagini noi, `fundal_pod_liber.png` și `fundal_pod_liber_noapte.png` (în git intră doar `.meta`-urile lor).

6. De încercat: cu semnul `pod_liber` pus (F2), harta de zi, de noapte și harta mică de pe drum; apoi fără semn, garnizoana la locul ei.
