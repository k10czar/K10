using Rogue.REditor;
using Skyx.RuntimeEditor;
using UnityEditor;
using UnityEngine;

namespace Rogue.KeyZSystem.REditor
{
    [CustomPropertyDrawer(typeof(SOHashKeyZ))]
    public class SOHashKeyZDrawer : KeyZDrawer
    {
        protected override void DrawExpanded(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            TryFixDisplayName(properties, property);

            var value = property.GetValue<SOHashKeyZ>();
            var isArray = property.IsArrayEntry();

            var (append, color) = value.Value != 0
                ? (isArray ? "SO Key" : value.DisplayName, EColor.Support)
                : ("Invalid Hash!", EColor.Danger);

            var title = isArray
                ? value.DisplayName.AppendInfo(append, EElementSize.SingleLine, color)
                : property.displayName.AppendInfo(append, EElementSize.SingleLine, color);

            var skope = new SkopeInfo(EScopeType.Foldout, property, title, EColor.Secondary, EElementSize.Secondary);
            if (property.IsManagedRef()) skope.AddUniqueButton(TypePickerButton);

            using var scope = Skope.Open(ref rect, skope);
            if (!scope.IsExpanded) return;

            rect.AdjustToLine(false);


            if (SkyxGUI.MiniButton(ref rect, "!", EColor.Warning, "Regenerate hash?", true))
            {
                property.PrepareForChanges("Regenerating Hash");
                value.ResetHash();
                property.ApplyDirectChanges();
                return;
            }

            if (SkyxGUI.MiniButton(ref rect, "C", EColor.Support, "Copy hash?", true))
                EditorGUIUtility.systemCopyBuffer = value.Value.ToString();

            EditorGUI.BeginDisabledGroup(true);
            properties.Draw(ref rect, "hash", ERectSlideDir.None);
            EditorGUI.EndDisabledGroup();
        }

        protected override void DrawCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            TryFixDisplayName(properties, property);
            rect.AdjustToLine(false);

            var value = property.GetValue<SOHashKeyZ>();
            if (value.Value == 0)
            {
                if (SkyxGUI.MiniButton(ref rect, "!", EColor.Danger, "INVALID HASH! Regenerate?", true))
                {
                    property.PrepareForChanges("Regenerating Hash");
                    value.ResetHash();
                    property.ApplyDirectChanges();
                    return;
                }
            }

            EditorGUI.BeginDisabledGroup(true);
            if (property.IsArrayEntry())
            {
                DrawCompactExpand(ref rect, property, null);
                rect.DivideRect(2);

                properties.Draw(ref rect, "displayName", ERectSlideDir.Horizontal, false);
                properties.Draw(ref rect, "hash", ERectSlideDir.None, false);
            }
            else
            {
                DrawCompactExpand(ref rect, property, property.displayName);
                properties.Draw(ref rect, "displayName", ERectSlideDir.None, false);
            }
            EditorGUI.EndDisabledGroup();
        }

        protected override void DrawUltraCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            TryFixDisplayName(properties, property);
            properties.Draw(ref rect, "hash", ERectSlideDir.None, false);
        }

        private static void TryFixDisplayName(PropertyCollection properties, SerializedProperty property)
        {
            var displayProp = properties["displayName"];
            if (displayProp.stringValue != property.serializedObject.targetObject.name)
            {
                displayProp.stringValue = property.serializedObject.targetObject.name;
                displayProp.Apply();
            }
        }

        protected override float GetExpandedHeight(PropertyCollection properties)
            => Skope.ScopeHeight(EScopeType.Foldout, true) + SkyxStyles.FullLineHeight;
    }
}