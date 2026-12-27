using System.Linq;
using FangsHonor.Interfata;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FangsHonor.Sat
{
    /// <summary>
    /// Someone's round face, in the bronze frame of the group's: on the card of a place, over the places with Tab held, on the
    /// day's page. It is cut out of his portrait from the talks, or, without one, out of his picture in the village (the
    /// circles are in Surse/Baum/program.txt, cine=); without either, a sign (a thing's: the coins of the mill's work), or the
    /// first letter of the name.
    /// </summary>
    public static class FataOm
    {
        /// <summary>One <paramref name="d"/> across, its frame a little out of it; <paramref name="stins"/>: dimmed (he isn't there now).
        /// <paramref name="fata"/>: a picture that is a face already, shown whole (an animal's).</summary>
        public static RectTransform Creeaza(Transform parinte, TemaInterfata tema, string cine, string nume, float d, bool stins = false, Sprite semn = null, Sprite fata = null)
        {
            var rt = Ui.Nou("Fata " + cine, parinte);
            rt.sizeDelta = new Vector2(d, d);
            var fond = Ui.Imagine("Fond", rt, Pergament.Forme.disc, new Color(0.24f, 0.17f, 0.12f));
            fond.raycastTarget = false;
            Ui.Umple(fond.rectTransform);
            fond.gameObject.AddComponent<Mask>().showMaskGraphic = true;

            var (im, cerc) = fata != null ? (fata, new Vector3(0.5f, 0.5f, 0.5f)) : Imaginea(cine);
            if (im != null)
            {
                // the whole picture, as large as makes the circle fill the frame, moved so that the circle is in it
                float h = d / (2f * cerc.z), w = h * im.rect.width / im.rect.height;
                var f = Ui.Imagine("Imagine", fond.rectTransform, im, stins ? new Color(0.55f, 0.52f, 0.5f) : Color.white);
                f.raycastTarget = false;
                Ui.Pune(f.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(w, h), new Vector2((0.5f - cerc.x) * w, (cerc.y - 0.5f) * h));
            }
            else if (semn != null)
            {
                var s = Ui.Imagine("Semn", fond.rectTransform, semn, stins ? new Color(0.55f, 0.52f, 0.5f) : Color.white);
                s.preserveAspect = true;
                s.raycastTarget = false;
                Ui.Umple(s.rectTransform, d * 0.17f, d * 0.17f);
            }
            else
            {
                // (the last word with a capital is his name: "Bătrânul Odo", "Urmele de pe potecă")
                string litera = string.IsNullOrEmpty(nume) ? "?" : (nume.Split(' ').LastOrDefault(x => x != "" && char.IsUpper(x[0])) ?? nume).Substring(0, 1);
                var t = Ui.Text("Litera", fond.rectTransform, litera, d * 0.56f, stins ? new Color(0.6f, 0.55f, 0.47f) : FonturiActul1.Crem, TextAlignmentOptions.Center, FonturiActul1.GeorgiaBold(tema != null ? tema.font : null));
                t.textWrappingMode = TextWrappingModes.NoWrap;
                Ui.Umple(t.rectTransform);
            }
            if (tema != null && tema.medalion != null)
            {
                var rama = Ui.Imagine("Rama", rt, tema.medalion, stins ? new Color(0.72f, 0.7f, 0.68f) : Color.white);
                rama.raycastTarget = false;
                Ui.Umple(rama.rectTransform, -Medalion.Rama * d, -Medalion.Rama * d);
            }
            return rt;
        }

        static readonly Vector3 k_Oricare = new Vector3(0.46f, 0.23f, 0.2f);   // a portrait's head, when nobody has said where it is

        static (Sprite, Vector3) Imaginea(string cine)
        {
            var c = ProgramSat.Al != null ? ProgramSat.Al.Despre(cine) : null;
            var p = PovesteaSat.Instanta != null ? PovesteaSat.Instanta.PortretAl(cine, "normal") : null;
            if (p != null) return (p, c != null && c.portret.z > 0f ? c.portret : k_Oricare);
            if (c == null || c.imagine.z <= 0f || SatNavigare.Instanta == null) return (null, default);
            foreach (var v in SatNavigare.Instanta.vederi)
                foreach (var t in v.GetComponentsInChildren<TintaSat>(true))
                    if (t.discutie == cine && t.GetComponent<PersonajSat>() != null)
                        foreach (var s in t.GetComponentsInChildren<SpriteRenderer>(true))
                            if (!t.straluciri.Contains(s) && s.sprite != null) return (s.sprite, c.imagine);
            return (null, default);
        }
    }
}
