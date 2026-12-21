using Rogue.REditor;
using Skyx.RuntimeEditor;
using UnityEditor;
using UnityEngine;

namespace Rogue.KeyZSystem.REditor
{
    [CustomPropertyDrawer(typeof(HashKeyZ))]
    public class HashKeyZDrawer : KeyZDrawer
    {
        protected override void DrawExpanded(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var value = property.GetValue<HashKeyZ>();
            var isArray = property.IsArrayEntry();

            var (append, color) = value.Value != 0
                ? (isArray ? "Hash Key" : value.DisplayName, EColor.Support)
                : ("Invalid Hash!", EColor.Danger);

            var title = isArray
                ? value.DisplayName.AppendInfo(append, EElementSize.SingleLine, color)
                : property.displayName.AppendInfo(append, EElementSize.SingleLine, color);

            var skope = new SkopeInfo(EScopeType.Foldout, property, title, EColor.Secondary, EElementSize.Secondary);
            if (property.IsManagedRef()) skope.AddUniqueButton(TypePickerButton);

            using var scope = Skope.Open(ref rect, skope);
            if (!scope.IsExpanded) return;

            rect.AdjustToLine(false);

            properties.Draw(ref rect, "displayName", ERectSlideDir.Vertical);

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
            rect.AdjustToLine(false);

            var value = property.GetValue<HashKeyZ>();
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

            if (property.IsArrayEntry())
            {
                DrawCompactExpand(ref rect, property, null);
                rect.DivideRect(2);

                properties.Draw(ref rect, "displayName", ERectSlideDir.Horizontal, false);

                EditorGUI.BeginDisabledGroup(true);
                properties.Draw(ref rect, "hash", ERectSlideDir.None, false);
                EditorGUI.EndDisabledGroup();
            }
            else
            {
                DrawCompactExpand(ref rect, property, property.displayName);
                properties.Draw(ref rect, "displayName", ERectSlideDir.None, false);
            }
        }

        protected override void DrawUltraCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            properties.Draw(ref rect, "hash", ERectSlideDir.None, false);
        }

        protected override float GetExpandedHeight(PropertyCollection properties)
            => Skope.ScopeHeight(EScopeType.Foldout, true) + 2 * SkyxStyles.FullLineHeight;
    }
}