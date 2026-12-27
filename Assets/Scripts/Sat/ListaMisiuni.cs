using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The missions as they are written (Surse/Baum/misiuni_baum.txt, Surse/Satuc/misiuni.txt; the format is at the top of
    /// the first): the main story's chapters and the side ones. Made by Tools/unity/SatBuilder.cs into
    /// Assets/Resources/Misiuni.asset, so every scene reads the same ones (the village, the close road, the fights' road).
    /// </summary>
    public class ListaMisiuni : ScriptableObject
    {
        /// <summary>A text for a state of things: the first whose condition holds is the one written.</summary>
        [Serializable]
        public class Varianta
        {
            public string cere, text;
        }

        [Serializable]
        public class Pas
        {
            public string id, text;
            [Tooltip("Semnele care îl bifează (toate); @plecat, @ratii și @convoi_ajuns sunt stări ale jocului.")]
            public string semne;
            [Tooltip("Pasul există doar când ține (gol = mereu).")]
            public string doar;
            public List<Varianta> acum = new List<Varianta>(), facut = new List<Varianta>(), sfat = new List<Varianta>(),
                ajutor = new List<Varianta>(), unde = new List<Varianta>(), cine = new List<Varianta>();
        }

        [Serializable]
        public class Misiune
        {
            public string id, titlu, text, dela;
            public bool principala;
            public List<Varianta> despre = new List<Varianta>(), ramas = new List<Varianta>(), ales = new List<Varianta>(),
                incheiere = new List<Varianta>();
            public List<Pas> pasi = new List<Pas>();
        }

        public List<Misiune> misiuni = new List<Misiune>();
    }

    /// <summary>
    /// Where the group has got to in its missions. A step is ticked once: the first time what it asks holds, a sign of the
    /// story is set for it ("pas:&lt;mission&gt;/&lt;step&gt;"), so nothing that changes later (rations eaten, the group back in
    /// Baum) unticks it. On the main road a step done ticks those before it too. The book, the note pinned under the coins
    /// and the signs over people all read it from here.
    /// </summary>
    public static class Misiunile
    {
        public class PasStare
        {
            public ListaMisiuni.Pas pas;
            public bool gata, acum;
            public string text, sfat, ajutor, unde, cine;
        }

        public class Stare
        {
            public ListaMisiuni.Misiune misiune;
            public bool gata;
            public string text, ramas, ales, incheiere;
            public List<PasStare> pasi = new List<PasStare>();
            public PasStare Acum => pasi.FirstOrDefault(p => p.acum);
        }

        /// <summary>Rations for each one, by the big road and by the way round (PROVISIONAL: about the days of each).</summary>
        public const int RatiiPeDrumulMare = 4, RatiiPeOcolis = 10;

        [Uitat("a file of the game")] static ListaMisiuni s_Lista;

        /// <summary>The mission whose step is pinned under the coins (null = the main one). A side one started takes the
        /// note; done, it gives it back; the book can pin another.</summary>
        [Salvat] static string s_Prinsa;

        [Uitat("worked out from the signs, each frame")] static List<Stare> s_Stari;
        [Uitat("worked out from the signs, each frame")] static int s_Cadru = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita()
        {
            s_Lista = null;
            s_Prinsa = null;
            s_Stari = null;
            s_Cadru = -1;
        }

        public static List<ListaMisiuni.Misiune> Toate
        {
            get
            {
                if (s_Lista == null) s_Lista = Resources.Load<ListaMisiuni>("Misiuni");
                return s_Lista != null ? s_Lista.misiuni : new List<ListaMisiuni.Misiune>();
            }
        }

        public static ListaMisiuni.Misiune Cu(string id) => Toate.FirstOrDefault(m => m.id == id);

        /// <summary>A side mission begins: its step is pinned under the coins. Null, or the name of none ("principala"): the
        /// main road's again (the group sets out, or the side one is put off); the book can pin it back.</summary>
        public static void Prinde(string id)
        {
            LaZi();   // (what the main road had done by now is ticked first: only a step done after this takes the note back)
            var m = Cu(id);
            s_Prinsa = m == null || m.principala ? null : id;
            s_Cadru = -1;
        }

        // ---------------------------------------------------------------- the states of the game a step may ask for

        /// <summary>The rations the main road asks for (the way by the bridge, with a day to spare).</summary>
        public static int Trebuie => Grupul.LaDrum * RatiiPeDrumulMare;

        static int ZileConvoi => Grupul.ZileConvoi(TimpSat.Momentul != null ? TimpSat.Momentul.Ziua : 1);

        static bool Semn(string s)
        {
            switch (s)
            {
                // on the way to the hamlet, or beyond the bridge or the castle already
                case "@plecat":
                    return Calatoria.Activa && Calatoria.Plan.spre != null && (Calatoria.Plan.spre.id == "satuc" || Calatoria.Plan.spre.id == "pod")
                        || Povestea.Are("ajuns_satuc") || Povestea.Are("ajuns_pod") || Povestea.Are("pod_liber");
                // walking to the hamlet right now, or to the bridge on the way to it
                case "@merge": return Calatoria.Activa && Calatoria.Plan.spre != null && (Calatoria.Plan.spre.id == "satuc" || Calatoria.Plan.spre.id == "pod");
                // away from Baum: walking, or stopped at another place of the sector
                case "@departe": return Calatoria.Activa || (HartaSectorului.LoculGrupului ?? "baum") != "baum";
                case "@ratii": return Grupul.Ratii >= Trebuie;
                case "@convoi_ajuns": return ZileConvoi <= 0;
                default: return Povestea.Are(s);
            }
        }

        static bool Semnele(string semne) =>
            !string.IsNullOrEmpty(semne) && semne.Split(',').Select(x => x.Trim()).Where(x => x != "").All(Semn);

        static bool Tine(string cere)
        {
            if (string.IsNullOrEmpty(cere)) return true;
            foreach (var b in cere.Split(';'))
            {
                var t = b.Trim();
                if (t.StartsWith("stare=") && !Semnele(t.Substring(6))) return false;
                if (t.StartsWith("fara_stare=") && Semnele(t.Substring(11))) return false;
            }
            return Povestea.Indeplinite(cere);
        }

        static string Alege(List<ListaMisiuni.Varianta> l, string altfel = null)
        {
            var v = l.FirstOrDefault(x => Tine(x.cere));
            return Umple(v != null ? v.text : altfel);
        }

        static string Umple(string s)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOf('{') < 0) return s;
            return s.Replace("{ratii}", Mathf.Min(Grupul.Ratii, Trebuie).ToString())
                    .Replace("{trebuie}", Trebuie.ToString())
                    .Replace("{ocolis}", (Grupul.LaDrum * RatiiPeOcolis).ToString())
                    .Replace("{convoi}", HartaSectorului.Cate(ZileConvoi, "zi", "zile"))
                    .Replace("{treapta}", Convoiul.k_Trepte[Convoiul.Treapta(ZileConvoi)].nume);
        }

        // a closed mission keeps the words it closed with (who came along is no longer in the group later on):
        // the sign "scris:<mission>/<step>:<n>" remembers which of the step's lines it was
        static string Scris(ListaMisiuni.Misiune m, ListaMisiuni.Pas p, int i) => $"scris:{m.id}/{p.id}:{i}";

        static string Facut(ListaMisiuni.Misiune m, ListaMisiuni.Pas p)
        {
            for (int i = 0; i < p.facut.Count; i++)
                if (Povestea.Are(Scris(m, p, i))) return Umple(p.facut[i].text);
            return Alege(p.facut, p.text);
        }

        static void Pastreaza(ListaMisiuni.Misiune m, ListaMisiuni.Pas p)
        {
            if (p.facut.Count < 2) return;
            for (int i = 0; i < p.facut.Count; i++)
                if (Povestea.Are(Scris(m, p, i))) return;
            int acum = p.facut.FindIndex(x => Tine(x.cere));
            if (acum >= 0) Povestea.Pune(Scris(m, p, acum));
        }

        static string Bifa(ListaMisiuni.Misiune m, ListaMisiuni.Pas p) => $"pas:{m.id}/{p.id}";

        // ---------------------------------------------------------------- where they are now

        /// <summary>The missions begun, the main story's chapters first, in their order; worked out once a frame.</summary>
        public static List<Stare> Incepute()
        {
            if (s_Cadru == Time.frameCount && s_Stari != null) return s_Stari;
            s_Cadru = Time.frameCount;
            var toate = Toate;
            var principale = toate.Where(m => m.principala).ToList();

            // the main road: the last step whose signs are there ticks the ones before it, over the chapters
            var firul = principale.SelectMany(m => m.pasi.Where(p => Tine(p.doar)).Select(p => (m, p))).ToList();
            int ultim = firul.FindLastIndex(x => Povestea.Are(Bifa(x.m, x.p)) || Semnele(x.p.semne));
            for (int i = 0; i <= ultim; i++) Bifeaza(firul[i].m, firul[i].p);

            s_Stari = new List<Stare>();
            foreach (var m in principale)
            {
                var s = Starea(m);
                s_Stari.Add(s);
                if (!s.gata) break;   // the next chapter begins when this one is closed
            }
            foreach (var m in toate)
            {
                if (m.principala || !Povestea.Are("misiune:" + m.id)) continue;
                foreach (var p in m.pasi)
                    if (Tine(p.doar) && Semnele(p.semne)) Bifeaza(m, p);
                s_Stari.Add(Starea(m));
            }
            return s_Stari;
        }

        /// <summary>Ticks now the steps this moment brings, without waiting for the note's next frame (for a save).</summary>
        public static void LaZi()
        {
            s_Cadru = -1;
            Incepute();
        }

        static void Bifeaza(ListaMisiuni.Misiune m, ListaMisiuni.Pas p)
        {
            if (Povestea.Are(Bifa(m, p))) return;
            Povestea.Pune(Bifa(m, p));
            if (m.principala) s_Prinsa = null;   // a step done on the main road: its next one is under the coins again, not a side story's
        }

        static Stare Starea(ListaMisiuni.Misiune m)
        {
            var s = new Stare { misiune = m, text = Alege(m.despre, m.text) };
            bool primul = true;
            foreach (var p in m.pasi)
            {
                bool gata = Povestea.Are(Bifa(m, p));
                if (!gata && !Tine(p.doar)) continue;
                var ps = new PasStare { pas = p, gata = gata, acum = !gata && primul };
                if (!gata) primul = false;
                ps.text = gata ? Facut(m, p) : Alege(p.acum, p.text);
                if (ps.acum)
                {
                    ps.sfat = Alege(p.sfat);
                    ps.ajutor = Alege(p.ajutor);
                    ps.unde = Alege(p.unde);
                    ps.cine = Alege(p.cine);
                }
                s.pasi.Add(ps);
            }
            s.gata = s.pasi.Count > 0 && s.pasi.All(p => p.gata);
            s.ramas = Alege(m.ramas);
            s.ales = Alege(m.ales);
            if (s.gata)
            {
                foreach (var p in s.pasi) Pastreaza(m, p.pas);
                int ziua = s.pasi.Max(p => Povestea.ZiuaLui(Bifa(m, p.pas)));
                s.incheiere = $"Ziua {ziua}. {Alege(m.incheiere)}".Trim();
            }
            return s;
        }

        /// <summary>The main story's chapter of now (the last one, once all are closed).</summary>
        public static Stare Principala => Incepute().LastOrDefault(s => s.misiune.principala);

        /// <summary>The mission pinned under the coins: the side one picked, while it goes on; else the main one.</summary>
        public static Stare Prinsa
        {
            get
            {
                if (s_Prinsa != null)
                {
                    var s = Incepute().FirstOrDefault(x => x.misiune.id == s_Prinsa);
                    if (s != null && !s.gata) return s;
                }
                return Principala;
            }
        }

        /// <summary>Whether a side mission in progress has its step of now with <paramref name="cine"/>, at this hour.</summary>
        public static bool DuceLa(string cine) => Incepute().Any(s => !s.misiune.principala && ECu(s, cine));

        /// <summary>The same of the main story.</summary>
        public static bool DrumulDuceLa(string cine) => ECu(Principala, cine);

        // (a step may be with more than one: cine=…,…)
        static bool ECu(Stare s, string cine) => (s?.Acum?.cine ?? "").Split(',').Any(x => x.Trim() == cine);
    }
}
