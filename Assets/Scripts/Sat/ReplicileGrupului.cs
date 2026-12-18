using System.Collections;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// What the group says while it walks (decided by the author: the face of the one who speaks and the line, without
    /// stopping the walk), at the bottom left: the face in the bronze frame, the name and the line on a slate plate.
    /// Every 8–12 seconds of walking, one of those in the group says something. The lines are PROVISIONAL (proposed by
    /// Claude), two or three for each, until the story writes theirs. Used on the sector's map and on the road.
    /// </summary>
    public class ReplicileGrupului : MonoBehaviour
    {
        static readonly (string cine, string text)[] k_Replici =
        {
            ("Finn", "Mai e mult? Mi s-au tocit tălpile."),
            ("Finn", "Hainele de la Miriam țin cald, dar scârțâie la fiecare pas."),
            ("Finn", "Dacă vedeți ceva strălucitor pe drum, e al meu."),
            ("Finn", "Un oraș mare, Altaris. Lacăte mari, buzunare mari."),
            ("Fratele Elian", "Lumina ne arată drumul. Noi doar trebuie să-l mergem."),
            ("Fratele Elian", "Altaris trebuie să afle de convoi înaintea primei zăpezi."),
            ("Fratele Elian", "Pas cu pas, frate. Drumul e lung."),
            ("Vale", "Să nu ne oprim până la apus."),
            ("Vale", "Am visat iar ochiul acela. Auriu, ca focul."),
            ("Vale", "Kaia ne așteaptă la sătuc. Să nu întârziem."),
            ("Bram", "Dacă se rupe o cataramă, o repar diseară, la foc."),
            ("Kaia și Ember", "Ember a simțit ceva în pădure. Țineți-vă aproape."),
            ("Roderick", "Țineți ochii pe margini. Drumurile mari au și ele ochi."),
        };

        static Color Auriu => new Color(1f, 0.84f, 0.5f);
        static Color Crem => new Color(0.95f, 0.9f, 0.8f);

        RectTransform m_Root;
        CanvasGroup m_Grup;
        Medalion m_Fata;
        TextMeshProUGUI m_Nume, m_Text;
        int m_Ultima = -1;
        float m_Pana;

        /// <summary>The bubble at the bottom left of <paramref name="parinte"/> (a screen canvas).</summary>
        public static ReplicileGrupului Creeaza(RectTransform parinte, TemaInterfata tema, Forme forme, Vector2 poz)
        {
            var root = Ui.Nou("Replicile grupului", parinte);
            Ui.Pune(root, Vector2.zero, Vector2.zero, new Vector2(640f, 104f), poz);
            var r = root.gameObject.AddComponent<ReplicileGrupului>();
            r.m_Root = root;
            r.m_Grup = root.gameObject.AddComponent<CanvasGroup>();
            r.m_Grup.blocksRaycasts = false;
            r.m_Grup.alpha = 0f;
            var f = Ui.Imagine("Placa", root, tema.fereastra);
            f.type = Image.Type.Sliced;
            f.pixelsPerUnitMultiplier = 1.6f;
            f.raycastTarget = false;
            Ui.Pune(f.rectTransform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(570f, 92f), new Vector2(66f, 0f));
            r.m_Fata = Medalion.Creeaza(root, tema, forme, 84f, false, false);
            Ui.Pune((RectTransform)r.m_Fata.transform, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(84f, 84f), new Vector2(8f, 0f));
            r.m_Nume = Ui.Text("Nume", f.rectTransform, "", 22f, Auriu, TextAlignmentOptions.TopLeft, tema.FontTitlu);
            Ui.Pune(r.m_Nume.rectTransform, Vector2.up, Vector2.up, new Vector2(470f, 30f), new Vector2(64f, -12f));
            r.m_Text = Ui.Text("Text", f.rectTransform, "", 20f, Crem, TextAlignmentOptions.TopLeft, tema.font);
            Ui.Pune(r.m_Text.rectTransform, Vector2.up, Vector2.up, new Vector2(480f, 50f), new Vector2(64f, -42f));
            r.m_Pana = Random.Range(2.5f, 4.5f);
            return r;
        }

        /// <summary>Counts the walking time; now and then someone speaks.</summary>
        public void Merge(float secunde)
        {
            m_Pana -= secunde;
            if (m_Pana > 0f) return;
            Spune();
            m_Pana = Random.Range(8f, 12f);
        }

        /// <summary>One of those in the group says something (not the line said last).</summary>
        public void Spune()
        {
            var membri = Grupul.Membri;
            var posibile = new List<int>();
            for (int i = 0; i < k_Replici.Length; i++)
                if (i != m_Ultima && membri.Any(m => m.fisa != null && m.fisa.nume == k_Replici[i].cine)) posibile.Add(i);
            if (posibile.Count == 0) return;
            int ales = posibile[Random.Range(0, posibile.Count)];
            m_Ultima = ales;
            var mb = membri.First(m => m.fisa != null && m.fisa.nume == k_Replici[ales].cine);
            Spune(mb, k_Replici[ales].text);
        }

        /// <summary>Someone of the group says a given line (the events on the road).</summary>
        public void Spune(Grupul.Membru mb, string text)
        {
            m_Fata.ArataMembru(mb);
            m_Nume.text = mb.fisa != null ? mb.fisa.nume : "";
            m_Text.text = text;
            StopAllCoroutines();
            StartCoroutine(Arata());
        }

        IEnumerator Arata()
        {
            for (float a = m_Grup.alpha; a < 1f; a += Time.deltaTime / 0.3f)
            {
                m_Grup.alpha = a;
                yield return null;
            }
            m_Grup.alpha = 1f;
            yield return new WaitForSeconds(4.5f);
            for (float a = 1f; a > 0f; a -= Time.deltaTime / 0.5f)
            {
                m_Grup.alpha = a;
                yield return null;
            }
            m_Grup.alpha = 0f;
        }
    }
}
