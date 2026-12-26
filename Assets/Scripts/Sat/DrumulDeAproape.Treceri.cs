using FangsHonor.Camere;
using UnityEngine;

namespace FangsHonor.Sat
{
    /// <summary>The road seen up close: from one land to another through the painted passage between them
    /// (<see cref="Calatoria.Treceri"/>).</summary>
    public partial class DrumulDeAproape
    {
        Calatoria.Treceri m_Treceri;
        Transform m_Camera;
        float m_DeUnde;   // where the camera stands when its scene begins: a passage's middle is counted from there

        // A passage begins as far into it as the way's hours say. The walkers, the camera and every layer go there before
        // anything has started, each layer to where walking there would have brought it.
        void Inainteaza(string scena)
        {
            m_Treceri = new Calatoria.Treceri(Calatoria.Plan, secundePeOra);
            var cam = FindAnyObjectByType<CameraUrmarire>();
            if (cam == null) return;
            m_Camera = cam.transform;
            m_DeUnde = m_Camera.position.x;
            float d = m_Treceri.Unde(Calatoria.Mers, scena);
            if (d <= 0f) return;
            var muta = new Vector3(d, 0f, 0f);
            m_Camera.position += muta;
            foreach (var t in m_Grup) t.transform.position += muta;
            foreach (var p in FindObjectsByType<Paralaxa>(FindObjectsInactive.Include, FindObjectsSortMode.None)) p.transform.position += muta * p.factor;
            // the drifting fog hangs in the world, already spread around the camera's first place
            foreach (var ceata in m_Camera.GetComponentsInChildren<ParticleSystem>(true))
            {
                if (ceata.main.simulationSpace != ParticleSystemSimulationSpace.World) continue;
                var pete = new ParticleSystem.Particle[ceata.particleCount];
                int n = ceata.GetParticles(pete);
                for (int i = 0; i < n; i++) pete[i].position += muta;
                ceata.SetParticles(pete, n);
            }
        }

        // The road at dawn, chosen behind the camp's picture, where nobody sees it change: today's passage, or the land's own
        // road once a passage is well behind. The same passage again when the pace has changed on the way (×2) and its picture
        // is no longer at the way's hour. Null = the road stays.
        string AltDrumDimineata()
        {
            string aici = gameObject.scene.name, scena = m_Treceri?.Scena(Calatoria.Mers, null);
            if (scena == null || m_Camera == null) return null;
            if (scena != aici) return scena;
            float d = m_Treceri.Unde(Calatoria.Mers, aici);
            return d > 0f && Mathf.Abs(d - (m_Camera.position.x - m_DeUnde)) > 25f ? aici : null;
        }
    }
}
