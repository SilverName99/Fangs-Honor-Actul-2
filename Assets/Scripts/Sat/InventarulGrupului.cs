using System;
using System.Collections.Generic;
using System.Linq;
using FangsHonor.Interfata;
using FangsHonor.Lupta;
using UnityEngine;
using UnityEngine.InputSystem;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The inventory, one screen (asked by the author, 24 December 2026) in the frame he chose the same evening
    /// (<see cref="Tava"/>): the group standing where it is, the chosen one a step in front with his places and abilities
    /// (<see cref="EchipamentulGrupului"/>), and before them the tray with the backpack, the gear nobody wears, the coins and
    /// the rations (<see cref="FoileRucsacului"/>); the cloth sign in the corner puts the story's things in the group's place.
    /// Opened from the backpack's button, the key I, the group's bar, or the book ("Echipament", on the one looked at: then
    /// "Înapoi" goes back there). Closed with its button, Esc, I or the right button, which first lets go what is picked. The
    /// keys 1–6 choose the one. While it is open, the walk waits.
    /// </summary>
    public class InventarulGrupului : MonoBehaviour
    {
        /// <summary>The inventory is open somewhere (the walk waits, Esc closes it).</summary>
        [field: Uitat("which window is open now")] public static bool Deschis { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Deschis = false;

        InterfataSat m_Ui;
        Tava m_Tava;
        FoileRucsacului m_Foi;
        EchipamentulGrupului m_Grupul;

        /// <summary>The one chosen, a step in front (kept from one opening to the next, while he is here).</summary>
        public Grupul.Membru Ales { get; private set; }

        /// <summary>Where "Înapoi" goes (the book); null: "Închide".</summary>
        public Action Inapoi { get; private set; }

        static List<Grupul.Membru> Membri => Grupul.Membri.Where(m => m.fisa != null).ToList();

        public static InventarulGrupului Creeaza(InterfataSat ui, RectTransform canvas, TemaInterfata tema)
        {
            var root = Ui.Nou("Inventarul", canvas);
            Ui.Umple(root);
            var inv = root.gameObject.AddComponent<InventarulGrupului>();
            inv.m_Ui = ui;
            MiniGrila.Chenar = tema.celula;   // the fine gold frame round each little square (in the abilities' cards)
            inv.m_Grupul = root.gameObject.AddComponent<EchipamentulGrupului>();
            root.gameObject.SetActive(false);
            return inv;
        }

        public bool Activ => gameObject.activeSelf;

        /// <summary>Opens the inventory on one of the group (null: the last one), with where "Înapoi" goes (null: "Închide"),
        /// or closes it.</summary>
        public void Arata(bool da, Grupul.Membru pe = null, Action inapoi = null)
        {
            gameObject.SetActive(da);
            Deschis = da;
            if (!da)
            {
                m_Tava?.FaraFisa();
                m_Tava?.FaraToast();
                return;
            }
            Inapoi = inapoi;
            transform.SetAsLastSibling();
            if (m_Tava == null)
            {
                // (made once it is on: a hidden text is measured wrong)
                m_Tava = new Tava(m_Ui, (RectTransform)transform);
                m_Foi = new FoileRucsacului(m_Tava, FoileRucsacului.Sus.Grupul, () => Refa()) { Om = () => Ales, DeTras = m_Grupul.FaDeTras, CuPoveste = true, Iesi = Iesi };
                m_Grupul.Leaga(this, m_Tava, m_Foi);
            }
            m_Foi.DeLaInceput();
            m_Grupul.Goleste();
            Refa(pe);
        }

        void OnDisable() => Deschis = false;

        /// <summary>Everything anew, as things are now; with somebody named, on him.</summary>
        public void Refa(Grupul.Membru pe = null)
        {
            if (pe != null) Ales = pe;
            var membri = Membri;
            if (Ales == null || !membri.Contains(Ales)) Ales = membri.FirstOrDefault();
            m_Tava.Goleste();
            if (m_Foi.EPoveste) m_Grupul.Goleste();
            else m_Grupul.Deseneaza(Ales, membri);
            m_Foi.Iesirea = Inapoi != null ? "Înapoi" : "Închide";
            m_Foi.Deseneaza();
        }

        /// <summary>Chooses the one who steps forward. What is picked in the tray stays picked: so one compares what a piece
        /// would do for each.</summary>
        public void Alege(Grupul.Membru m)
        {
            if (m == null || m_Foi.SeIntreaba) return;
            if (m_Foi.EPoveste) m_Foi.Intoarce();
            if (m != Ales) Refa(m);
        }

        /// <summary>The button at the right, Esc, the right button: a piece being dragged is only let go, a question is answered
        /// with "no"; the right button first lets go what is picked; then "Înapoi" (to the book) or "Închide".</summary>
        public void Iesi()
        {
            if (m_Grupul.RenuntaTras())
            {
                Refa();
                return;
            }
            bool dreapta = Mouse.current != null && Mouse.current.rightButton.wasPressedThisFrame;
            if ((m_Foi.SeIntreaba || dreapta) && m_Foi.LasaAlesul()) return;
            // from the story's things they lead back to the group first, as the sign in the corner does (the button closes it all)
            if (m_Foi.EPoveste && (dreapta || Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame))
            {
                m_Foi.Intoarce();
                return;
            }
            var inapoi = Inapoi;
            Inapoi = null;
            if (inapoi != null) inapoi();   // the book, opened, closes this one, over the same blurred screen
            else Arata(false);
        }

        void Update()
        {
            var k = Keyboard.current;
            if (k == null || PanouMic.Deschis != null || m_Grupul.SeTrage) return;
            var membri = Membri;
            for (int i = 0; i < membri.Count && i < Grupul.Maxim; i++)
                if (k[Key.Digit1 + i].wasPressedThisFrame || k[Key.Numpad1 + i].wasPressedThisFrame) Alege(membri[i]);
        }
    }
}
