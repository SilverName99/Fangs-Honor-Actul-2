using System.Collections.Generic;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The names of the ways out of a map that no building shows (the forest's path, the way to the village's edge and
    /// back): each on Act 1's wooden plate, always in sight beside its path, a little darker at night, brighter under the
    /// mouse. The plate itself can be clicked as the path can: a collider the size of it is put on the path's outline.
    /// Written in the map's spec (eticheta=, Tools/unity/SatBuilder.cs). They hide while one talks and under an event.
    /// </summary>
    public class EticheteLocuri : MonoBehaviour
    {
        class Placa
        {
            public TintaSat tinta;
            public Image lemn;
        }

        const float k_Inalt = 54f, k_Litera = 21f, k_Margine = 74f;

        RectTransform m_Panza;
        CanvasGroup m_Grup;
        InterfataSat m_Ui;
        VedereSat m_Vedere;
        readonly List<Placa> m_Placi = new List<Placa>();

        public static EticheteLocuri Creeaza(InterfataSat ui, RectTransform panza)
        {
            var rt = Ui.Nou("Numele drumurilor", panza);
            rt.SetSiblingIndex(0);
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0f, 1f);
            rt.sizeDelta = new Vector2(1920f, 1080f);
            var e = rt.gameObject.AddComponent<EticheteLocuri>();
            e.m_Ui = ui;
            e.m_Panza = panza;
            e.m_Grup = rt.gameObject.AddComponent<CanvasGroup>();
            e.m_Grup.blocksRaycasts = false;   // the click goes to the path under it
            e.m_Grup.interactable = false;
            return e;
        }

        void Reface(VedereSat v)
        {
            foreach (var p in m_Placi) Destroy(p.lemn.gameObject);
            m_Placi.Clear();
            var tema = m_Ui.tema;
            var piesa = FonturiActul1.Piesa("ui_hud_placuta");
            if (tema == null) return;
            foreach (var t in v.GetComponentsInChildren<TintaSat>(true))
            {
                if (string.IsNullOrEmpty(t.eticheta)) continue;
                var lemn = Ui.Imagine("Placuta " + t.loc, transform, piesa != null ? piesa : tema.placa);
                if (piesa == null) lemn.type = Image.Type.Sliced;
                lemn.raycastTarget = false;
                var text = Ui.Text("Text", lemn.rectTransform, t.eticheta, k_Litera, FonturiActul1.Crem, TextAlignmentOptions.Center,
                                   FonturiActul1.GeorgiaBold(tema.FontTitlu));
                text.textWrappingMode = TextWrappingModes.NoWrap;
                text.raycastTarget = false;
                Ui.Umple(text.rectTransform);
                float w = Mathf.Max(170f, text.GetPreferredValues(t.eticheta, 600f, 60f).x + k_Margine);
                Ui.Pune(lemn.rectTransform, Vector2.up, new Vector2(0.5f, 0.5f), new Vector2(w, k_Inalt), new Vector2(t.etichetaLa.x, -t.etichetaLa.y));
                m_Placi.Add(new Placa { tinta = t, lemn = lemn });

                if (t.EtichetaLatime <= 0f)
                {
                    // on the outline's own object, for its drawing order (SatNavigare.CeEsteLa)
                    var contur = t.GetComponentInChildren<PolygonCollider2D>(true);
                    if (contur != null)
                    {
                        var c = contur.gameObject.AddComponent<BoxCollider2D>();
                        var tr = contur.transform;
                        c.offset = tr.InverseTransformPoint(new Vector3(t.etichetaLa.x / 100f - 9.6f, 5.4f - t.etichetaLa.y / 100f, tr.position.z));
                        c.size = new Vector2(w / 100f / tr.lossyScale.x, k_Inalt / 100f / tr.lossyScale.y);
                    }
                }
                t.EtichetaLatime = w;
            }
        }

        void LateUpdate()
        {
            var nav = SatNavigare.Instanta;
            var v = nav != null ? nav.Curenta : null;
            bool arata = v != null && nav.cam != null && !m_Ui.HudAscuns && !PanouEveniment.Deschis && !TaberaNoptii.Deschisa && !m_Ui.SePriveste;
            m_Grup.alpha = arata ? 1f : 0f;
            if (!arata) return;
            if (v != m_Vedere)
            {
                m_Vedere = v;
                Reface(v);
            }
            if (m_Placi.Count == 0) return;
            SemneMisiuni.PesteImagine((RectTransform)transform, m_Panza, nav.cam);
            // over the dark map a plate as bright as by day would be a lamp
            var lumina = Color.Lerp(Color.white, new Color(0.66f, 0.68f, 0.8f), TimpSat.Intuneric);
            foreach (var p in m_Placi)
            {
                p.lemn.color = p.tinta.Sub ? Color.white : Color.Lerp(lumina, new Color(0.9f, 0.88f, 0.86f) * lumina, 0.5f);
                float k = Mathf.MoveTowards(p.lemn.rectTransform.localScale.x, p.tinta.Sub ? 1.06f : 1f, Time.unscaledDeltaTime * 0.6f);
                p.lemn.rectTransform.localScale = new Vector3(k, k, 1f);
            }
        }
    }
}
