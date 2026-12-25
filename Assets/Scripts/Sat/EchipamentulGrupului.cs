using System.Linq;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.EventSystems;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The group standing behind the plank of the inventory (the look chosen by the author, 24 December 2026): each one's
    /// name, health and armour at his feet; the chosen one a step in front, in light and facing us, with his five places
    /// (the head, the weapon, the trousers, the coat, the second hand) and his active abilities beside him. A click, or the
    /// keys 1–6, choose another. A piece of gear is dragged from the tray onto the whole of somebody: its place is known by
    /// the piece. He lights up when he can wear it, red when he can't, and the words at the left of the tray are about him
    /// meanwhile; let go on the tray, a worn piece comes off. What is drawn: EchipamentulGrupului.Scena.cs.
    /// </summary>
    public partial class EchipamentulGrupului : MonoBehaviour
    {
        /// <summary>The window is open somewhere (the walk waits, Esc closes it).</summary>
        [field: Uitat("which window is open now")] public static bool Deschis { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Deschis = false;

        InventarulGrupului m_Inventar;
        Tava m_Tava;
        FoileRucsacului m_Foi;

        public void Leaga(InventarulGrupului inventar, Tava tava, FoileRucsacului foi)
        {
            m_Inventar = inventar;
            m_Tava = tava;
            m_Foi = foi;
        }

        void OnEnable() => Deschis = true;

        void OnDisable()
        {
            Deschis = false;
            RenuntaTras();
        }

        // ---------------------------------------------------------------- drag and drop

        TragePiesa m_Tras;
        Grupul.Membru m_Peste;   // who is under the piece being dragged

        public bool SeTrage => m_Tras != null;

        /// <summary>Who may wear what: everybody everything, but the weapons, which stay each one's own.</summary>
        public static bool PoatePurta(Echipamentul.Piesa p) => p != null && !p.fixa;

        /// <summary>The most armour he would have with this piece at that place (null = nothing there), the set's bonus with
        /// it.</summary>
        public static int ArmuraCu(Grupul.Membru m, Echipamentul.Loc loc, Echipamentul.Piesa p)
        {
            var piese = new[] { Echipamentul.Loc.Cap, Echipamentul.Loc.Haina, Echipamentul.Loc.Pantaloni, Echipamentul.Loc.Mana }
                .Select(x => x == loc ? p : Echipamentul.Purtat(m, x)).Where(x => x != null).ToList();
            bool set = Echipamentul.PieseSetVanator.All(id => piese.Any(x => x.id == id));
            return m.ArmuraMax - Echipamentul.Armura(m) + piese.Sum(x => x.armura) + (set ? Echipamentul.BonusSet : 0);
        }

        /// <summary>A square with a piece in it, of the tray (<paramref name="din"/> null) or one of his places: it can be
        /// dragged onto somebody.</summary>
        public void FaDeTras(Tava.Casuta c, Echipamentul.Piesa p, Echipamentul.Loc? din, Sprite sprite)
        {
            if (p == null || sprite == null) return;
            var t = c.rt.gameObject.AddComponent<TragePiesa>();
            t.fereastra = this;
            t.casuta = c;
            t.piesa = p;
            t.din = din;
            t.sprite = sprite;
        }

        /// <summary>The dragged piece goes back where it was, and nothing of it stays on the screen; false = none was
        /// dragged.</summary>
        public bool RenuntaTras()
        {
            bool era = m_Tras != null;
            m_Tras = null;
            m_Peste = null;
            m_Tava?.LasaJos();
            m_Foi?.SeDuce(null, null, null);
            return era;
        }

        internal void IncepeTras(TragePiesa t, PointerEventData e)
        {
            RenuntaTras();
            m_Tras = t;
            m_Tava.Ridica(t.sprite);
            t.casuta?.Ridicata(true);
            m_Foi.SeDuce(t.piesa, t.din, null);
            Benzile(t.piesa);
            Potriveste(t.piesa);
            Trage(e);
        }

        internal void Trage(PointerEventData e)
        {
            if (m_Tras == null) return;
            var tinta = Tinta(e);
            var om = tinta != null ? tinta.om : null;
            if (om != m_Peste)
            {
                m_Peste = om;
                Lumineaza();
                m_Foi.SeDuce(m_Tras.piesa, m_Tras.din, om);
            }
            m_Tava.Duce(e, om != null && !PoatePurta(m_Tras.piesa));
        }

        internal void LasaTras(PointerEventData e)
        {
            var t = m_Tras;
            var tinta = Tinta(e);
            RenuntaTras();
            if (t == null) return;
            Grupul.Membru om = tinta != null ? tinta.om : null, imbracat = null;
            if (om != null)
            {
                if (PoatePurta(t.piesa) && Echipamentul.Purtat(om, t.piesa.loc) != t.piesa && Echipamentul.Pune(om, t.piesa, t.piesa.loc))
                {
                    m_Foi.AlegeLocul(t.piesa.loc);
                    imbracat = om;   // it is he one sees now
                }
            }
            else if (tinta != null && t.din is { } loc && !t.piesa.fixa)
            {
                m_Foi.DaJos(loc);
                return;
            }
            m_Inventar.Refa(imbracat);
        }

        static TintaPiesa Tinta(PointerEventData e)
        {
            var go = e.pointerCurrentRaycast.gameObject;
            return go != null ? go.GetComponentInParent<TintaPiesa>() : null;
        }
    }

    /// <summary>A piece of gear that can be dragged (onto somebody, or, a worn one, back into the tray).</summary>
    public class TragePiesa : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public EchipamentulGrupului fereastra;
        public Tava.Casuta casuta;
        public Echipamentul.Piesa piesa;
        public Echipamentul.Loc? din;   // where he wears it (null = nobody wears it)
        public Sprite sprite;

        // (the right button doesn't carry: it lets go what is picked)
        static bool Stanga(PointerEventData e) => e.button == PointerEventData.InputButton.Left;

        public void OnBeginDrag(PointerEventData e) { if (Stanga(e)) fereastra.IncepeTras(this, e); }
        public void OnDrag(PointerEventData e) { if (Stanga(e)) fereastra.Trage(e); }
        public void OnEndDrag(PointerEventData e) { if (Stanga(e)) fereastra.LasaTras(e); }
    }

    /// <summary>Where a dragged piece can be let go: somebody (the whole of him, or, with <see cref="loc"/>, one of the
    /// chosen one's places), or, with nobody named, the tray.</summary>
    public class TintaPiesa : MonoBehaviour
    {
        public Echipamentul.Loc? loc;
        public Grupul.Membru om;
    }
}
