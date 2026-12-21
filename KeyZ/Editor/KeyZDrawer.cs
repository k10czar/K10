using Rogue.REditor;
using Rogue.RuntimeEditor;
using Skyx.RuntimeEditor;
using UnityEditor;
using UnityEngine;

namespace Rogue.KeyZSystem.REditor
{
    [CustomPropertyDrawer(typeof(KeyZ))]
    public class KeyZDrawer : PropertyEditor
    {
        #region Shared Static

        protected static readonly SkopeButton TypePickerButton = new("⚙️", EColor.Support, OnTypePickerClicked);

        private static void OnTypePickerClicked(SerializedProperty property)
        {
            var currentKey = property.GetValue<KeyZ>();
            var currentName = currentKey?.DisplayName;

            var fieldInfo = property.GetFieldInfo();
            fieldInfo.TryGetAttribute(out KeyZFilterBaseAttribute filterAtt);

            SerializedRefLib.ShowTypePicker(property, newElement => TrySetupNewInstance(newElement, currentName), filterAtt?.GetValidTypes());
        }

        public static void TrySetupNewInstance(SerializedProperty property, string oldDisplayName)
        {
            if (string.IsNullOrEmpty(oldDisplayName)) return;

            var displayNameProp = property.FindPropertyRelative("displayName");
            if (displayNameProp == null) return;

            displayNameProp.stringValue = oldDisplayName;
            displayNameProp.Apply();
        }

        protected static void DrawCompactExpand(ref Rect rect, SerializedProperty property, string label)
            => SkyxGUI.ExpandableLabel(ref rect, property, "K", label, "Expand KeyZ Info");

        #endregion

        private SerializedRefOptionsAttribute _optionsAtt;

        private void DrawMissingRef(ref Rect rect, SerializedProperty property, PropertyCollection properties, bool ultraCompact = false)
        {
            fieldInfo.TryGetAttribute(out KeyZFilterBaseAttribute filterAtt);
            SerializedRefLib.TryDrawMissingRef(ref rect, property, property.displayName, !ultraCompact && !property.IsArrayEntry(), _optionsAtt, filterAtt?.GetValidTypes());
        }

        protected virtual void DrawCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
            => DrawMissingRef(ref rect, property, properties);

        protected virtual void DrawExpanded(ref Rect rect, SerializedProperty property, PropertyCollection properties)
            => DrawMissingRef(ref rect, property, properties);

        protected virtual void DrawUltraCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
            => DrawMissingRef(ref rect, property, properties, true);

        protected override void Draw(Rect rect, SerializedProperty property, GUIContent label)
        {
            var properties = GetProperties(property);
            fieldInfo.TryGetAttribute(out _optionsAtt);

            if (_optionsAtt?.forceCompact ?? false) DrawUltraCompact(ref rect, property, properties);
            else if (property.isExpanded) DrawExpanded(ref rect, property, properties);
            else DrawCompact(ref rect, property, properties);
        }

        protected virtual float GetCompactHeight(PropertyCollection properties) => SkyxStyles.LineHeight;
        protected virtual float GetExpandedHeight(PropertyCollection properties) => SkyxStyles.FullLineHeight;
        protected virtual float GetUltraCompactHeight(PropertyCollection properties) => SkyxStyles.LineHeight;

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var properties = GetProperties(property);
            fieldInfo.TryGetAttribute(out _optionsAtt);

            if (_optionsAtt?.forceCompact ?? false) return GetUltraCompactHeight(properties);
            return property.isExpanded ? GetExpandedHeight(properties) : GetCompactHeight(properties);
        }
    }
}