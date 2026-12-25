using System;
using System.Collections.Generic;
using FangsHonor.Interfata;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>
    /// The inventory's frame (<see cref="Tava"/>) with something else than the group behind its plank, all of it drawn by
    /// <see cref="FoileRucsacului"/>: the chest in Vale's room (asked by the author, 20 December 2026: a click on it opens it,
    /// as in Act 1), 40 places; the shop, over the talk with whoever sells (<see cref="Magazinul"/>): he himself and his goods
    /// on the plank; and, by itself where something didn't fit in the backpack, what waits for a place. Things go from the
    /// tray over the plank and back by a double click or by the hand. What is left of what waits is lost only after one
    /// question, at closing; in Vale's room it goes into the chest. Behind it the place is blurred, as behind the inventory.
    /// </summary>
    public class CufarulSat : MonoBehaviour
    {
        public static CufarulSat Deschis { get; private set; }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        static void Uita() => Deschis = null;

        InterfataSat m_Ui;
        Tava m_Tava;
        FoileRucsacului m_Foi;
        FoileRucsacului.Sus m_Fel;

        static bool InCamera => SatNavigare.Instanta != null && SatNavigare.Instanta.Curenta != null && SatNavigare.Instanta.Curenta.id == "camera_vale";

        /// <summary>Opens the screen: with the chest (Vale's room), or with what waits for a place in the backpack. It shows
        /// at this frame's end, once the screen under it is copied.</summary>
        public static CufarulSat Arata(InterfataSat ui, bool cuCufar) =>
            Deschide(ui, cuCufar ? FoileRucsacului.Sus.Cufar : FoileRucsacului.Sus.Asteapta, foi => foi.Acasa = InCamera);

        /// <summary>Opens the screen at whoever sells: his name, his portrait of the talk (null: he has none), his goods and
        /// their prices.</summary>
        public static CufarulSat Magazinul(InterfataSat ui, string vanzator, Sprite chip, List<PovesteaSat.Marfa> marfa) =>
            Deschide(ui, FoileRucsacului.Sus.Marfa, foi =>
            {
                foi.Iesirea = "Înapoi";
                foi.La(vanzator, chip, marfa);
            });

        /// <summary>At whoever sells: the row of the last thing bought or sold (null = nothing). Known after it closed too.</summary>
        public PovesteaSat.Marfa Ultima => m_Foi?.Ultima;

        static CufarulSat Deschide(InterfataSat ui, FoileRucsacului.Sus fel, Action<FoileRucsacului> pregateste)
        {
            if (Deschis != null) Destroy(Deschis.gameObject);
            var root = Ui.Nou("Cufarul", ui.Panza);
            Ui.Umple(root);
            var c = root.gameObject.AddComponent<CufarulSat>();
            c.m_Ui = ui;
            c.m_Fel = fel;
            Deschis = c;
            ui.Fisa(null, null);
            ui.PesteEstompat(root, () =>
            {
                if (c == null) return;   // closed before it showed
                c.m_Tava = new Tava(ui, root);
                c.m_Foi = new FoileRucsacului(c.m_Tava, fel, c.Refa) { Iesi = c.Iesi };
                pregateste(c.m_Foi);
                c.Refa();
            });
            return c;
        }

        public void Inchide()
        {
            if (Deschis == this) Deschis = null;
            Destroy(gameObject);
        }

        void OnDestroy()
        {
            if (Deschis == this) Deschis = null;
        }

        bool m_Inchide;

        // Esc or the right button close it (not under a small panel that waits for its answer, nor while something is
        // dragged); a question of its own is first answered with "no", and the right button first lets go what is picked, as
        // in the inventory
        void Update()
        {
            if (PanouMic.Deschis != null || m_Foi != null && m_Foi.SeTrage) return;
            var kb = UnityEngine.InputSystem.Keyboard.current;
            var mouse = UnityEngine.InputSystem.Mouse.current;
            bool esc = kb != null && kb.escapeKey.wasPressedThisFrame, dreapta = mouse != null && mouse.rightButton.wasPressedThisFrame;
            if (!esc && !dreapta) return;
            if (m_Foi != null && (dreapta || m_Foi.SeIntreaba) && m_Foi.LasaAlesul()) return;
            m_Inchide = true;
        }

        // closed at the frame's end: whoever else hears the same key in this frame (the village, the road seen up
        // close) still finds the screen open and stays in its view, whichever of them is updated first; closed at
        // once, the road took the same Esc for "back to the map"
        void LateUpdate()
        {
            if (m_Inchide) Iesi();
            m_Inchide = false;
        }

        // the player's way out: what is still left of what waited is asked about once, all together
        void Iesi()
        {
            if (m_Fel == FoileRucsacului.Sus.Asteapta && Rucsacul.DeLuat.Count > 0)
            {
                if (InCamera)
                {
                    Rucsacul.DeLuatInCufar();
                    if (Rucsacul.DeLuat.Count == 0) m_Ui.Mesaj("Cufărul", "Ce n-ai luat e în cufăr.");
                }
                void Pleaca()
                {
                    Rucsacul.DeLuat.Clear();
                    Inchide();
                }
                if (Rucsacul.DeLuat.Count > 0)
                {
                    if (m_Foi == null || m_Foi.PotPleca(Pleaca)) Pleaca();
                    return;
                }
            }
            Inchide();
        }

        /// <summary>Everything anew (after a move, a throw, a take).</summary>
        public void Refa()
        {
            if (m_Tava == null) return;
            m_Tava.Goleste();
            m_Foi.Deseneaza();
        }
    }
}
