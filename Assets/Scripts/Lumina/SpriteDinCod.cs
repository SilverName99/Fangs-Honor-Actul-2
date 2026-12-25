using UnityEngine;

namespace FangsHonor.Lumina
{
    /// <summary>
    /// A sprite made in code that nobody gave a material (the rings under the fighters, the hens, the clouds and the morning
    /// mist in Baum) takes the light in the built game as it does in the Editor. There the render pipeline gives it its lit
    /// material; in a player the pipeline says nothing (UniversalRenderPipelineAsset.GetMaterial) and Unity gives it its own,
    /// on which no light falls: at night the rings would shine as at noon. Unity's is one material for all of them, and no
    /// scene or prefab of the game uses it, so here, before the first scene, it takes the lit shader.
    /// (GraphicsSettings has a field for it, m_SpritesDefaultMaterial, but Unity puts its own back as soon as it is written.)
    /// The shader comes from a model in Resources, so that the build has it: Tools/unity/ConstruiesteJocul.cs, Modele.
    /// </summary>
    static class SpriteDinCod
    {
        static Material s_AlLorToate;   // held, or Unity could let it go between two scenes and load it again as it was

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Lumineaza()
        {
            if (Application.isEditor) return;
            var go = new GameObject("Sprite din cod");
            s_AlLorToate = go.AddComponent<SpriteRenderer>().sharedMaterial;
            Object.DestroyImmediate(go);
            var model = Resources.Load<Material>("Modele/SpriteDinCod");
            if (s_AlLorToate != null && model != null) s_AlLorToate.shader = model.shader;
        }
    }
}
