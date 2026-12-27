using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FangsHonor.Sat
{
    // At whoever sells (the look chosen by the author with the inventory's): he himself behind the plank, as in the talk, and
    // his goods on it, large, each with its name and the price of one; from five on, on two rows, the upper one on a shelf.
    // At the left of the tray, how many and what they cost together. What he buys is picked in the backpack, where it has a
    // small coin on it. The goods and the prices are rows of data beside his talk (marfa=, PovesteaSat.Marfa).
    public partial class FoileRucsacului
    {
        string m_Vanzator;
        Sprite m_Chip;
        List<PovesteaSat.Marfa> m_Marfa;

        /// <summary>The row of the last thing bought or sold (null = nothing yet): he may have a word about it.</summary>
        public PovesteaSat.Marfa Ultima { get; private set; }

        /// <summary>Whose goods they are (his name, as he is called, and his portrait of the talk), and which; the first of
        /// them is picked.</summary>
        public void La(string vanzator, Sprite chip, List<PovesteaSat.Marfa> marfa)
        {
            m_Vanzator = vanzator;
            m_Chip = chip;
            m_Marfa = marfa;
            m_Ales = DeVanzare().FirstOrDefault();
            m_AlesSus = m_AlesSingur = true;
            m_AlesLoc = 0;
            m_Cate = 1;
        }

        /// <summary>He buys something from the group, not only sells.</summary>
        public bool Cumpara => m_Marfa != null && m_Marfa.Any(m => m.da > 0);

        PovesteaSat.Marfa Randul(string id) => m_Marfa?.FirstOrDefault(m => m.id == id);
        int Da(string id) => Randul(id)?.da ?? 0;
        List<Rucsacul.Lucru> DeVanzare() => m_Marfa.Where(m => m.pret > 0).Select(m => Rucsacul.Cu(m.id, 1)).ToList();
        string NuCumpara => $"{m_Vanzator} nu cumpără așa ceva.";

        // what the rare beasts leave (Prada.cs): it is named among what he buys only while the group has it, or the row would
        // tell of beasts nobody has met yet
        static readonly string[] k_DeLaFiare = { "blana_ceata", "scoarta", "venin", "placa" };
        IEnumerable<PovesteaSat.Marfa> Cumparate => m_Marfa.Where(m => m.da > 0 && (Array.IndexOf(k_DeLaFiare, m.id) < 0 || Rucsacul.Cate(m.id) > 0));

        static string Monede(int n) => HartaSectorului.Cate(n, "monedă", "monede");

        // how many of a thing can be bought now: as many as the coins pay and the backpack holds
        int CatePot(PovesteaSat.Marfa m) => Mathf.Min(Grupul.Monede / m.pret, Rucsacul.Incape(m.id, 999));

        // ---------------------------------------------------------------- the seller and his goods

        void Marfa()
        {
            var p = Tava.Zona(m_T.spate, "Vanzatorul");
            // (Agnes's portrait is cut at its right edge: she stands turned, with the cut at the screen's edge)
            bool taiat = m_Chip != null && m_Chip.name.StartsWith("agnes");
            if (m_Chip != null) m_T.Chipul(p, m_Chip, taiat ? -6f : 356f, 664f, taiat, taiat);
            var marfa = DeVanzare();
            var (pas, x0) = marfa.Count == 4 ? (306f, 770f) : (350f, 900f);   // (four of them: a little closer)
            float mutat = m_Chip != null ? 0f : marfa.Count > 4 ? -340f : 960f - x0 - pas * (marfa.Count - 1) / 2f;   // (nobody at the left: all of it in the middle)
            string unu = marfa.Count == 0 ? "Acum n-are nimic de vânzare." : "Prețul e pentru o bucată.", doi = Lipsesc() ?? (AreDeVandut ? "Ca să vinzi, alegi un lucru din rucsac." : null);
            string trei = AreDeVandut ? $"{m_Vanzator} cumpără: {string.Join(", ", Cumparate.Select(m => $"<nobr>{Rucsacul.Nume(m.id)} ({Monede(m.da)})</nobr>"))}." : null;
            if (marfa.Count <= 4)
            {
                float x = 740f + mutat;
                m_T.Rand(p, m_Vanzator, m_T.titlu, 46f, Tava.Aur, x, 168f);
                m_T.Rand(p, unu, m_T.fi, 24f, Tava.Crem, x + 2f, 218f);
                if (doi != null) m_T.Rand(p, doi, m_T.fi, 24f, Tava.Crem, x + 2f, 256f);
                if (trei != null) m_T.Paragraf(p, trei, m_T.fi, 20f, 26f, Tava.CremStins, x + 2f, 292f, 1878f - x);   // (on two rows, with many)
            }
            else
            {
                m_T.Rand(p, m_Vanzator, m_T.titlu, 46f, Tava.Aur, 700f + mutat, 58f);
                m_T.Rand(p, doi != null ? $"{unu} {doi}" : unu, m_T.fi, 24f, Tava.Crem, 702f + mutat, 106f);
            }
            PeScandura(marfa, mutat, 372f, 30f, 40f, pas, x0, 242f, 250f, (z, l, x, y, mic) =>
            {
                string t = Monede(Randul(l.id).pret);
                float marime = mic ? 22f : 25f, moneda = mic ? 28f : 34f, tot = moneda + 10f + m_T.Lat(t, m_T.fb, marime);
                m_T.Monede(z, x - tot / 2f, y, t, marime, moneda, Grupul.Monede < Randul(l.id).pret ? Tava.Rosu : Tava.Aur);
            });
        }

        // the group has something he buys: until then nothing is said of selling
        bool AreDeVandut => Cumparate.Any(m => Rucsacul.Cate(m.id) > 0);

        // while they make ready in Baum: which half of the rations is still short, for the number on the step of the mission followed, which
        // does not show here (null: at any other time)
        static string Lipsesc()
        {
            if (Misiunile.Principala?.misiune.id != "drum2") return null;
            int rest = Misiunile.Trebuie - Grupul.Ratii, m = rest - Ratia.CateFel("mancare"), b = rest - Ratia.CateFel("bautura");
            string cate = HartaSectorului.Cate(Misiunile.Trebuie, "rație", "rații");
            return m <= 0 && b <= 0 ? $"Ai merinde destule pentru {cate}."
                 : $"Pentru {cate} mai trebuie: {(m > 0 ? $"mâncare ×{m}" : "")}{(m > 0 && b > 0 ? ", " : "")}{(b > 0 ? $"băutură ×{b}" : "")}.";
        }

        int m_Randul;   // with more than eight things: the first row in sight

        // what lies on the plank, large: up to four in a row, each with its name and, under the name, what is said of it; from
        // five on two rows of four, the upper one on a shelf of the same wood; from nine on the wheel turns the rows
        void PeScandura(List<Rucsacul.Lucru> lucruri, float mutat, float yNume, float litere, float subNume, float pas, float x0, float lat, float inalt, Action<RectTransform, Rucsacul.Lucru, float, float, bool> dedesubt)
        {
            var p = Tava.Zona(m_T.fata, m_Fel == Sus.Marfa ? "Foaie Marfa" : "Foaie Asteapta");
            bool raft = lucruri.Count > 4;
            if (raft)
            {
                (pas, x0, litere, subNume) = (300f, 850f, 27f, 34f);
                Tava.Pune(p, "raft", 660f + mutat, 358f, 1260f - mutat + m_T.Margine, 102f);   // (up to the screen's edge)
                int randuri = (lucruri.Count + 3) / 4;
                m_Randul = Mathf.Clamp(m_Randul, 0, randuri - 2);
                if (randuri > 2)
                {
                    // (on the whole sheet, so that it is heard over the things too, not only between them)
                    Tava.La(Ui.Imagine("Rotita", p, null, Color.clear).rectTransform, 700f + mutat, 130f, 1220f, 570f);
                    p.gameObject.AddComponent<Rotita>().foi = this;
                    m_T.Rand(p, $"Rotița: încă {lucruri.Count - 8}", m_T.fi, 20f, Tava.CremStins, 1880f, 58f, 1f);
                    lucruri = lucruri.Skip(m_Randul * 4).ToList();
                }
                lucruri = lucruri.Take(8).ToList();
            }
            for (int i = 0; i < lucruri.Count; i++)
            {
                var l = lucruri[i];
                bool sus = raft && i < 4, ales = EAles(l, 0, true);
                float x = x0 + mutat + i % 4 * pas, jos = sus ? 406f : 710f, y = !raft ? yNume : sus ? 166f : 464f;
                float w = raft ? 210f : lat, h = (raft ? sus ? 172f : 190f : inalt) * Scund(l.id);
                var z = Ui.Nou("Loc", p);
                Ui.Pune(z, Vector2.up, new Vector2(0.5f, 0f), new Vector2(pas - 16f, jos - y + 24f), new Vector2(x, -jos));
                float mijloc = (pas - 16f) / 2f, talpa = jos - y + 24f;
                var atinge = z.gameObject.AddComponent<UnityEngine.UI.Image>();   // (the whole of it takes the mouse)
                atinge.color = Color.clear;
                var c = new Tava.Casuta(z) { culoare = ales ? Color.white : Tava.Rgb(230, 230, 230) };
                if (l.icon != null)
                {
                    var la = Tava.Potrivit(l.icon, mijloc, talpa, w, h, 1f);
                    Tava.Umbra(z, mijloc, talpa - 4f, la.width * 0.56f, 16f, 1f);
                    if (ales) Tava.LuminaLui(z, l.icon, la);
                    c.desen = Tava.Desen(z, l.icon, la, c.culoare);
                }
                m_T.Rand(z, l.nume, m_T.titlu, litere, ales ? Tava.Aur : Tava.Crem, mijloc, 24f, 0.5f, pas - 18f);
                dedesubt(z, l, mijloc, 24f + subNume, raft);
                var lm = LaMouse.Pe(z.gameObject);
                lm.intra = () =>
                {
                    if (SeTrage) return;
                    if (c.desen != null) c.desen.color = Color.white;
                    if (!ales) m_T.Fisa(Scris(l), TextFisa(l, null));
                };
                lm.iese = () =>
                {
                    if (!SeTrage) c.Ridicata(false);   // (in the hand, only its trace stays here)
                    m_T.FaraFisa();
                };
                lm.clic = () => Clic(l, 0, true);
                TragereIntre(c, l, 0, true);
            }
        }

        // a fur lies lower than a bottle stands
        static float Scund(string id) => id == "blana" || id == "piele" ? 0.805f : 1f;

        class Rotita : MonoBehaviour, IScrollHandler
        {
            public FoileRucsacului foi;
            public void OnScroll(PointerEventData e)
            {
                if (e.scrollDelta.y == 0f) return;   // (a wheel pushed sideways)
                foi.m_Randul += e.scrollDelta.y < 0f ? 1 : -1;
                foi.m_Refa();
            }
        }

        // ---------------------------------------------------------------- what is said at the left

        void DeCumparat(Detalii d, Rucsacul.Lucru l)
        {
            var m = Randul(l.id);
            int pot = CatePot(m), are = Rucsacul.Cate(l.id), rest = (Rucsacul.PeLoc - are % Rucsacul.PeLoc) % Rucsacul.PeLoc;
            d.rau = pot == 0;
            if (Rucsacul.Incape(l.id, 1) == 0) d.urmare = "Nu e loc în rucsac.";
            else if (pot == 0) d.urmare = "N-ai destule monede.";
            else d.urmare = are == 0 ? $"N-ai încă{(EMerinde(l) ? " pentru rații" : "")}; {Rucsacul.PeLoc} țin un\u00a0loc."
                          : rest == 0 ? $"Ai {are}; următoarele țin alt\u00a0loc."
                          : $"Ai {are}; mai {(rest == 1 ? "încape una" : $"încap {rest}")} pe același\u00a0loc.";
            m_Cate = Mathf.Clamp(m_Cate, 1, Mathf.Max(1, pot));
            d.pas = Mathf.Max(1, pot);
            d.fapta = $"Cumpără · {Monede(m_Cate * m.pret)}";
            d.laFapta = pot > 0 ? () => Ia(l.id, m_Cate) : (Action)null;
        }

        void DeVandut(Detalii d, Rucsacul.Lucru l)
        {
            m_Cate = Mathf.Clamp(m_Cate, 1, l.cate);
            d.urmare = $"{m_Vanzator} dă {Monede(Da(l.id))} pe\u00a0bucată.";
            d.pas = l.cate;
            d.fapta = $"Vinde · {Monede(m_Cate * Da(l.id))}";
            d.laFapta = () => Vinde(l.id, m_Cate);
        }

        // ---------------------------------------------------------------- bought and sold

        // buys so many, or as many as the coins and the backpack allow
        void Ia(string id, int n)
        {
            var m = Randul(id);
            n = Mathf.Min(n, CatePot(m));
            if (n <= 0)
            {
                m_T.Toast(Rucsacul.Incape(id, 1) == 0 ? "Nu e loc în rucsac." : "N-ai destule monede.");
                return;
            }
            Grupul.Monede -= n * m.pret;
            Rucsacul.Primeste(id, n);
            Ultima = m;
            Salvare.Cere("bought");   // written when the talk is over
            m_Cate = 1;
            m_Refa();
        }

        void Vinde(string id, int n)
        {
            var m = Randul(id);
            if (m == null || m.da <= 0)
            {
                m_T.Toast(NuCumpara);
                return;
            }
            n = Mathf.Min(n, Rucsacul.Cate(id));
            Rucsacul.Arunca(Rucsacul.Cu(id, n));   // (out of the backpack)
            Grupul.Monede += n * m.da;
            Ultima = m;
            Salvare.Cere("sold");
            m_Refa();
        }
    }
}
