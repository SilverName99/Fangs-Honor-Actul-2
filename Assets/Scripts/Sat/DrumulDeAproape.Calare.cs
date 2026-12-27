using System.Linq;
using FangsHonor.Lumina;
using FangsHonor.Lupta;
using FangsHonor.Test;
using UnityEngine;
using UnityEngine.Rendering;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The road seen up close, riding: from the day the group has both animals (<see cref="Animale.Calare"/>), Vale and Finn on
    /// the zimbrac and Brother Elian on the bay take the walkers' place. An animal with its riders is one drawing with bones
    /// (Assets/Resources/Calare, made from Surse/Calare), so nobody else can sit there: while somebody else is with them, or
    /// the drawings are not in the project, the group is seen walking, as before.
    /// </summary>
    public partial class DrumulDeAproape
    {
        const string k_Zimbracul = "Zimbrac_Calare", k_Calul = "Cal_Calare";

        // who sits on which, and where the top of his head is over his animal's feet (in the drawing's units): there stands what
        // he says
        static readonly (string cine, string pe, Vector2 cap)[] k_InSa =
        {
            ("Vale", k_Zimbracul, new Vector2(0.55f, 7.75f)),
            ("Finn", k_Zimbracul, new Vector2(-1.02f, 7.69f)),
            ("Fratele Elian", k_Calul, new Vector2(0.67f, 8.68f)),
        };

        // how far the torch in the saddle lights (the one on foot 4.5): it burns higher and is the only one, so it reaches the
        // road and the bay's head
        const float k_RazaInSa = 10f;

        static bool Calare => Animale.Calare && Grupul.Membri.Count == k_InSa.Length && k_InSa.All(x => Grupul.InGrup(x.cine));

        // the two animals in the place of those on foot (the scene's walkers, in its order), their middle where the walkers' was:
        // the zimbrac in front and nearer to us, the bay behind it, further back on the road
        TestMers[] Incaleca(TestMers[] peJos)
        {
            if (!Calare) return peJos;
            var zimbrac = Resources.Load<GameObject>("Calare/" + k_Zimbracul);
            var cal = Resources.Load<GameObject>("Calare/" + k_Calul);
            if (zimbrac == null || cal == null) return peJos;
            float mijloc = Mijloc(System.Array.ConvertAll(peJos, x => x.transform.position), peJos.Length);
            TestMers Pune(GameObject desen, float x, float y, int ordine, float faza)
            {
                var go = Instantiate(desen, peJos[0].transform.parent);
                go.name = desen.name;
                go.transform.position = new Vector3(mijloc + x, y, 0f);
                go.GetComponent<SortingGroup>().sortingOrder = ordine;
                var t = go.AddComponent<TestMers>();
                t.viteza = peJos[0].viteza;
                t.faza = faza;
                return t;
            }
            var toti = new[] { Pune(zimbrac, 4.54f, -0.29f, 1, 0f), Pune(cal, -4.54f, 0.55f, 0, 0.62f) };
            TortaInSa(peJos, toti[0]);
            foreach (var t in peJos) t.gameObject.SetActive(false);
            return toti;
        }

        // Vale's torch, in the hand he keeps on his thigh: the walker's own, copied while it is switched off, so that the copy
        // wakes only with the new hand in it. The hour lights it, like the others
        static void TortaInSa(TestMers[] peJos, TestMers zimbrac)
        {
            var aLui = peJos.Select(t => t.GetComponentInChildren<Torta>(true)).FirstOrDefault(t => t != null);
            var mana = zimbrac.GetComponent<TortaInMana>();
            var ora = TimpSat.Momentul;
            if (aLui == null || mana == null || ora == null) return;
            aLui.gameObject.SetActive(false);
            var torta = Instantiate(aLui.gameObject, zimbrac.transform).GetComponent<Torta>();
            foreach (var r in torta.GetComponentsInChildren<SpriteRenderer>(true))
                if (r.name.StartsWith("Pumn_")) Destroy(r.gameObject);   // (the walker's fists)
            torta.desene = null;
            torta.maini.Clear();
            foreach (var p in mana.prinderi)
            {
                var desen = zimbrac.transform.Find(p.desen);
                var os = desen != null ? desen.GetComponentsInChildren<Transform>(true).FirstOrDefault(b => b.name == p.os) : null;
                if (os != null) torta.maini.Add(new Torta.Mana { desen = desen.gameObject, os = os, apucare = p.apucare, pumn = p.pumn, unghi = p.unghi });
            }
            if (torta.maini.Count == 0)   // (it would stand in the road)
            {
                Destroy(torta.gameObject);
                return;
            }
            torta.raza = k_RazaInSa;
            torta.gameObject.SetActive(true);
            ora.torte.Add(torta);
        }

        // the top of a rider's head, in the scene (null: he goes on foot)
        Vector3? CapulInSa(Grupul.Membru mb)
        {
            foreach (var (cine, pe, cap) in k_InSa)
            {
                var animal = mb.fisa.nume == cine ? m_Grup.Find(t => t.name == pe) : null;
                if (animal != null) return animal.transform.TransformPoint(cap);
            }
            return null;
        }
    }
}
