using System.Globalization;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What lies by the road, on the road seen up close (accepted by the author: "de 1–2 ori pe zi de mers"; what, where and
    /// how many: PROVISIONAL, proposed by Claude). A disc with the thing's picture comes in from the right with the ground
    /// and goes by at the road's lower edge, in some twenty seconds; a click takes it, and letting it go costs nothing.
    /// </summary>
    public partial class DrumulDeAproape
    {
        // what goes in the backpack, its name, the card under the mouse, who has to be in the group (null = anyone), how many
        // (from, to), on which lands and how often there, what is said after the click
        static readonly (string id, string nume, string fisa, string cine, int min, int max, string unde, string luat)[] k_Culese =
        {
            ("lemne", "Vreascuri uscate", "Un clic: le iei din mers.", null, 1, 1, "padure:4,podis:2", "+1 braț de lemne"),
            ("apa", "Un izvor", "Un clic: umpli o ploscă.", null, 1, 1, "padure:2,podis:3,campie:2", "+1 Apă"),
            ("obiect:Pansament", "Sunătoare", "Un clic: Elian o culege din mers și face din ea un pansament.", "Fratele Elian", 1, 1, "padure:1,podis:2,campie:2,lanuri:1", "+1 Pansament"),
            ("ciuperci", "Hribi", "Un clic: îi iei din mers.", null, 1, 1, "padure:3", "+1 Ciuperci"),
            ("monede", "Ceva lucește în șanț", "Un clic: Finn se apleacă după el.", "Finn", 2, 4, "campie:3,lanuri:5", "O pungă pierdută: +{0} monede"),
        };

        // how often an hour of walking brings one, how many a day at the most, how many hours at least from one to the next.
        // One takes about five hours of walking to go by, and no other comes meanwhile: with 0.2 there is one on most days,
        // two on one day in four (simulated: eleven on the whole detour, for who watches all of it and misses none)
        const float k_SansaCules = 0.2f, k_OreIntre = 1.5f;
        const int k_CulesePeZi = 2;

        // how far under the feet of the one in front it lies (in the scene's units), and how large its disc is
        const float k_SubTalpi = 0.95f, k_MarimeCules = 60f;

        [Salvat] static int s_ZiuaCulese, s_CuleseAzi;
        [Salvat] static float s_OreFaraCulese;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void UitaCulese()
        {
            s_ZiuaCulese = s_CuleseAzi = 0;
            s_OreFaraCulese = 0f;
        }

        Forme m_Forme;
        RectTransform m_Cules;
        Image m_InelCules;
        int m_CareCules;
        Vector3 m_UndeCules;   // where it lies, in the scene

        // the hours just walked here: something may lie by the road ahead (by day, one at a time; at ×2 nobody looks for it)
        void Margine(float ore)
        {
            s_OreFaraCulese += ore;
            int azi = Povestea.Azi;
            if (s_ZiuaCulese != azi) (s_ZiuaCulese, s_CuleseAzi) = (azi, 0);
            if (m_Cules != null || Pasul.Repede || s_OreFaraCulese < k_OreIntre || s_CuleseAzi >= k_CulesePeZi || TimpSat.Noapte > 0.5f || Random.value >= k_SansaCules * ore) return;
            int care = CeSeCulege(m_Teren);
            if (care >= 0) PuneCules(care);
        }

        // one drawn for a land, by how often each comes there, among those the group can take (-1 = none)
        static int CeSeCulege(string teren)
        {
            float Pondere(int i)
            {
                var c = k_Culese[i];
                if (c.cine != null && !Grupul.InGrup(c.cine) || c.id == "lemne" && Grupul.Lemne >= TreburiTabara.PlafonLemne) return 0f;
                foreach (var b in c.unde.Split(','))
                {
                    var p = b.Split(':');
                    if (p[0] == teren) return float.Parse(p[1], CultureInfo.InvariantCulture);
                }
                return 0f;
            }
            float tot = 0f;
            for (int i = 0; i < k_Culese.Length; i++) tot += Pondere(i);
            float r = Random.value * tot;
            for (int i = 0; i < k_Culese.Length; i++)
            {
                float p = Pondere(i);
                if (p <= 0f) continue;
                if (r < p) return i;
                r -= p;
            }
            return -1;
        }

        Sprite IconCules(int care) => k_Culese[care].id == "monede" ? m_Ui.tema.iconMonede
            : k_Culese[care].nume == "Sunătoare" && Resources.Load<Sprite>("Merinde/Sunatoare") is Sprite s ? s : Rucsacul.Icon(k_Culese[care].id);

        // it comes in at the right
        void PuneCules(int care)
        {
            var icon = IconCules(care);
            var cam = Camera.main;
            if (icon == null || cam == null || m_Grup.Count == 0) return;
            m_CareCules = care;
            m_UndeCules = new Vector3(cam.transform.position.x + cam.orthographicSize * cam.aspect + 1.2f, m_Grup[0].transform.position.y - k_SubTalpi, 0f);
            var d = Ui.Imagine("De cules", m_Ui.Panza, m_Forme.disc, new Color(0.24f, 0.14f, 0.07f, 0.97f));
            m_Cules = d.rectTransform;
            m_Cules.SetAsFirstSibling();   // under everything else of the interface
            Ui.Pune(m_Cules, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(k_MarimeCules, k_MarimeCules), Vector2.zero);
            m_InelCules = Ui.Imagine("Inel", m_Cules, m_Tema.inelAur != null ? m_Tema.inelAur : m_Forme.inel, new Color(1f, 0.84f, 0.5f));
            m_InelCules.raycastTarget = false;
            Ui.Umple(m_InelCules.rectTransform, -3f, -3f);
            var ic = Ui.Imagine("Iconita", m_Cules, icon);
            ic.preserveAspect = true;
            ic.raycastTarget = false;
            Ui.Umple(ic.rectTransform, 9f, 9f);
            var lm = LaMouse.Buton(d.gameObject, 1.12f);
            lm.intra += () => m_Ui.Fisa(k_Culese[care].nume, k_Culese[care].fisa, m_Cules);   // (over the disc: beside the mouse it hid "Oprește")
            lm.iese += () => m_Ui.Fisa(null, null);
            lm.clic += IaCules;
            s_CuleseAzi++;
            s_OreFaraCulese = 0f;
            UrmaresteCules();
        }

        void IaCules()
        {
            if (m_Cules == null || m_Ocupat || m_Pleaca || PanouEveniment.Deschis) return;
            var c = k_Culese[m_CareCules];
            int n = Random.Range(c.min, c.max + 1);
            string spune = string.Format(c.luat, n);
            if (c.id == "monede") Grupul.Monede += n;
            else if (Rucsacul.Incape(c.id, n) == 0) spune = "Rucsacul e plin.";
            else if (c.id != "lemne") Rucsacul.Primeste(c.id, n);
            else if (TreburiTabara.PrimesteLemne(n) == 0) spune = "Sunt deja patru brațe de lemne: mai multe nu se pot duce.";
            ScoateCules();
            m_Ui.Mesaj(c.nume, spune, m_Ui.Panza.Find("Banda drumului") as RectTransform);
        }

        void ScoateCules()
        {
            m_Cules.gameObject.SetActive(false);   // (its card leaves with it, before what is said of it)
            Destroy(m_Cules.gameObject);
            m_Cules = null;
        }

        // each frame: it stands where it lies on the road, its ring breathing, until it has gone by; out of sight while the
        // screen is an event's or the camp's
        void UrmaresteCules()
        {
            var cam = Camera.main;
            if (m_Cules == null || cam == null) return;
            if (m_UndeCules.x < cam.transform.position.x - cam.orthographicSize * cam.aspect - 1.2f)
            {
                ScoateCules();
                return;
            }
            if (m_Cules.gameObject.activeSelf == m_Ocupat) m_Cules.gameObject.SetActive(!m_Ocupat);
            var panza = m_Ui.Panza.GetComponentInParent<Canvas>().rootCanvas;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(m_Ui.Panza, cam.WorldToScreenPoint(m_UndeCules),
                panza.renderMode == RenderMode.ScreenSpaceOverlay ? null : panza.worldCamera, out var l);
            m_Cules.anchoredPosition = l;
            m_InelCules.color = new Color(1f, 0.84f, 0.5f, 0.72f + 0.28f * Mathf.Sin(Time.time * 3.5f));
        }
    }
}
