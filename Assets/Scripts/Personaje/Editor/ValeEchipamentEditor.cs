using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace FangsHonor.Personaje.EditorTools
{
    /// <summary>Inspector for ValeEchipament: the garment checkboxes plus "Îmbracă tot" and "Doar corpul".</summary>
    [CustomEditor(typeof(ValeEchipament))]
    public class ValeEchipamentEditor : Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            InspectorElement.FillDefaultInspector(root, serializedObject, this);

            var row = new VisualElement { style = { flexDirection = FlexDirection.Row, marginTop = 6 } };
            var all = new Button(() => SetAll(true)) { text = "Îmbracă tot" };
            var none = new Button(() => SetAll(false)) { text = "Doar corpul" };
            all.style.flexGrow = 1;
            none.style.flexGrow = 1;
            row.Add(all);
            row.Add(none);
            root.Add(row);
            return root;
        }

        void SetAll(bool on)
        {
            foreach (var t in targets)
            {
                var echipament = (ValeEchipament)t;
                Undo.RecordObject(echipament, on ? "Îmbracă tot" : "Doar corpul");
                echipament.SetAll(on);
                EditorUtility.SetDirty(echipament);
            }
        }
    }
}
