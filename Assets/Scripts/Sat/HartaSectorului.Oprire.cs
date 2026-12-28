using System.Collections;
using System.Collections.Generic;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The walk on the map, held and let go (accepted by the author, 23 December 2026: a way once begun can be stopped,
    /// turned back or changed). Held, the group stands on the road and the map takes clicks again: a place's sheet shows
    /// the way there from where the group stands, and "Pornește" takes it. The stop's panel (<see cref="Oprirea"/>) is
    /// the same as on the road seen up close.
    /// </summary>
    public partial class HartaSectorului
    {
        const string k_PeDrum = "pe_drum";

        bool m_Oprit;
        Loc m_PeDrum;                                      // where the group stands then, as a place of its own
        readonly List<Drum> m_Bucati = new List<Drum>();   // the road it stands on, cut in two there
        BandaDrumului m_BandaJos;

        /// <summary>On a way, but held by the player: the map takes clicks.</summary>
        public bool Oprit => m_Oprit;

        /// <summary>The group walks (or waits for the night, or for an event): the map takes no clicks.</summary>
        bool InMers => Merge && !m_Oprit;

        void CreeazaBanda() =>
            m_BandaJos = BandaDrumului.Creeaza(SatNavigare.Instanta.interfata, m_Fise, true, DeAproape, () => StartCoroutine(CeFacem()), () => m_Card.gameObject.activeSelf);

        // whether the walk goes on in this frame: held, or with a window open over it, it waits
        bool MergeAcum()
        {
            if (Calatoria.LaTabara) Pasul.Pauza = false;   // the evening is not held: the camp comes
            if (Pasul.Pauza != m_Oprit)
            {
                if (Pasul.Pauza) Opreste();
                else Continua();
            }
            return !m_Oprit && !InterfataSat.FereastraDeschisa;
        }

        void Opreste()
        {
            m_Oprit = true;
            PuneLoculPeDrum();
            PuneIndicatorul(Calatoria.Poz);
        }

        void Continua()
        {
            m_Oprit = false;
            ScoateLoculPeDrum();
            DrumulPrivit = null;   // a way looked at and not taken
            InchideCardul();
            ArataCalea(Calatoria.Plan, true);
        }

        // Where the group stands becomes a node, and the road under it two roads that meet there, so that the ways from it are
        // found and counted like any others. Off every road (between a place and its road), one piece to that road.
        void PuneLoculPeDrum()
        {
            ScoateLoculPeDrum();
            var p = Calatoria.Plan;
            if (p == null) return;
            var poz = Calatoria.Poz;
            Drum pe = null;
            int la = 0;
            float aproape = 2f;
            void Cauta()
            {
                foreach (var d in drumuri)
                {
                    if (Inchis(d)) continue;
                    for (int i = 1; i < d.puncte.Count; i++)
                    {
                        float s = DeLaSegment(poz, d.puncte[i - 1], d.puncte[i]);
                        if (s >= aproape) continue;
                        aproape = s;
                        pe = d;
                        la = i;
                    }
                }
            }
            Cauta();
            // between two nodes and on no road: an older save, and the road was drawn elsewhere since (28 December 2026): the nearest
            if (pe == null && p.noduri.Count > 1 && Calatoria.Mers > p.noduri[0].ore + 0.01f && Calatoria.Mers < p.noduri[p.noduri.Count - 1].ore - 0.01f)
            {
                aproape = float.MaxValue;
                Cauta();
            }
            if (pe != null)
            {
                float rata = RataPeJos(pe);   // (riding shortens the two pieces as it does the whole: OreDrum)
                var spre = new List<Vector2> { poz };
                spre.AddRange(pe.puncte.GetRange(la, pe.puncte.Count - la));
                var inapoi = new List<Vector2> { poz };
                for (int i = la - 1; i >= 0; i--) inapoi.Add(pe.puncte[i]);
                m_Bucati.Add(new Drum { de = k_PeDrum, spre = pe.spre, teren = pe.teren, puncte = spre, ore = Lungime(spre) * rata });
                m_Bucati.Add(new Drum { de = k_PeDrum, spre = pe.de, teren = pe.teren, puncte = inapoi, ore = Lungime(inapoi) * rata });
            }
            else
            {
                var plecarea = Gaseste(LoculGrupului ?? start);
                string nod = plecarea != null && Vector2.Distance(poz, plecarea.poz) < Vector2.Distance(poz, p.spre.poz) ? plecarea.nod : p.spre.nod;
                m_Bucati.Add(new Drum { de = k_PeDrum, spre = nod, teren = Calatoria.Teren, puncte = new List<Vector2> { poz, PozNod(nod) } });
            }
            drumuri.AddRange(m_Bucati);
            noduri.Add(new Nod { id = k_PeDrum, poz = poz });
            m_PeDrum = new Loc { id = k_PeDrum, nod = k_PeDrum, nume = "drum", descriere = "", poz = poz };
        }

        void ScoateLoculPeDrum()
        {
            foreach (var d in m_Bucati) drumuri.Remove(d);
            m_Bucati.Clear();
            noduri.RemoveAll(n => n.id == k_PeDrum);
            m_PeDrum = null;
        }

        static float DeLaSegment(Vector2 p, Vector2 a, Vector2 b)
        {
            var d = b - a;
            float l = d.sqrMagnitude, u = l <= 0f ? 0f : Mathf.Clamp01(Vector2.Dot(p - a, d) / l);
            return Vector2.Distance(p, a + d * u);
        }

        // another way, taken from the road: the one walked until now ends here
        void AltDrum(Plan p)
        {
            StopAllCoroutines();
            StartCoroutine(SchimbaDrumul(p));
        }

        IEnumerator SchimbaDrumul(Plan p)
        {
            Merge = true;
            m_Oprit = false;
            ScoateLoculPeDrum();
            Pasul.Liber();
            bool acasa = p.spre.id == (LoculGrupului ?? start);
            // (they may have set out on a short way, and the first one with a night on it be this)
            if (!acasa && CerCuvantul(p))
                while (PovesteaSat.Deschisa) yield return null;
            // (the same place taken again is no change to tell)
            if (p.spre.id != Calatoria.Plan?.spre.id)
                JurnalulDrumului.Scrie(acasa ? $"Ne-am întors din drum, spre {p.spre.FaraArticol}." : $"Am schimbat drumul: mergem spre {p.spre.FaraArticol}.");
            Calatoria.Porneste(p);
            yield return Mergi();
        }

        // "Oprește": what can be done here
        IEnumerator CeFacem()
        {
            if (!Calatoria.Activa || Calatoria.LaTabara || Calatoria.Ajuns || PanouEveniment.Deschis || InterfataSat.FereastraDeschisa) yield break;
            InchideCardul();
            Pasul.Pauza = true;
            if (!m_Oprit) Opreste();
            m_Replici.Taci();
            float acum = Momentul != null ? Momentul.OraTotala : 12f;
            var deUnde = Gaseste(LoculGrupului ?? start);
            var inapoi = deUnde != null && deUnde != Calatoria.Plan.spre ? Planifica(deUnde) : null;
            var pan = PanouEveniment.Arata(m_Fise, m_Tema, Oprirea.Panoul(acum, inapoi != null ? deUnde.nume : null, inapoi != null ? inapoi.oreMers : -1f, inapoi), false, true);
            while (!pan.Gata) yield return null;
            string ales = pan.Aleasa?.efecte;
            pan.gameObject.SetActive(false);   // (closed from this very moment, not from the frame's end)
            Destroy(pan.gameObject);
            FaCe(ales);
        }

        // what was chosen at a stop, here or on the road seen up close
        void FaCe(string ales)
        {
            switch (ales)
            {
                case Oprirea.Tabara:
                    Calatoria.TabaraAici(Momentul != null ? Momentul.OraTotala : 12f);
                    Pasul.Pauza = false;
                    break;
                case Oprirea.Inapoi:
                    PornesteLa(Gaseste(LoculGrupului ?? start));   // (it asks first when the rations are too few)
                    break;
                case Oprirea.Altundeva:
                    SatNavigare.Instanta.interfata?.Mesaj("Un clic pe un loc: drumul de aici până acolo.");
                    break;
                default:
                    Pasul.Pauza = false;
                    break;
            }
        }

        // come from the road seen up close with something chosen there that is done here
        void FaCererea()
        {
            if (Pasul.DeFacut == null || !Calatoria.Activa) return;
            string ce = Pasul.DeFacut;
            Pasul.DeFacut = null;
            Pasul.Pauza = true;
            if (!m_Oprit) Opreste();
            FaCe(ce);
        }
    }
}
