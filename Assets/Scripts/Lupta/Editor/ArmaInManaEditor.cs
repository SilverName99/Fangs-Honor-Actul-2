using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine.UIElements;

namespace FangsHonor.Lupta.Editor
{
    /// <summary>Inspector for ArmaInMana: a menu with the weapons' names to choose the one in the hand (works in Play too),
    /// then the slot and the weapon list.</summary>
    [CustomEditor(typeof(ArmaInMana))]
    public class ArmaInManaEditor : UnityEditor.Editor
    {
        public override VisualElement CreateInspectorGUI()
        {
            var root = new VisualElement();
            var arme = serializedObject.FindProperty(nameof(ArmaInMana.arme));
            var aleasa = serializedObject.FindProperty(nameof(ArmaInMana.aleasa));

            var meniu = new DropdownField("Arma din mână");
            meniu.RegisterValueChangedCallback(_ =>
            {
                if (meniu.index < 0) return;
                serializedObject.Update();
                aleasa.intValue = meniu.index;
                serializedObject.ApplyModifiedProperties();  // OnValidate puts the weapon in the hand
            });

            void Refresh()
            {
                serializedObject.Update();
                meniu.choices = Enumerable.Range(0, arme.arraySize)
                    .Select(i => arme.GetArrayElementAtIndex(i).FindPropertyRelative(nameof(ArmaInMana.Arma.nume)).stringValue)
                    .Select((nume, i) => string.IsNullOrEmpty(nume) ? $"Arma {i + 1}" : nume)
                    .ToList();
                int index = aleasa.intValue;
                meniu.SetValueWithoutNotify(index >= 0 && index < meniu.choices.Count ? meniu.choices[index] : "(niciuna)");
                meniu.SetEnabled(meniu.choices.Count > 0);
            }

            root.Add(meniu);
            root.Add(new PropertyField(serializedObject.FindProperty(nameof(ArmaInMana.slot))));
            root.Add(new PropertyField(arme));
            root.TrackPropertyValue(arme, _ => Refresh());
            root.TrackPropertyValue(aleasa, _ => Refresh());
            Refresh();
            return root;
        }
    }
}
