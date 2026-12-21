using Rogue.REditor;
using Skyx.RuntimeEditor;
using UnityEditor;
using UnityEngine;

namespace Rogue.KeyZSystem.REditor
{
    [CustomPropertyDrawer(typeof(TargetHashKeyZ))]
    public class TargetHashKeyZDrawer : KeyZDrawer
    {
        protected override void DrawExpanded(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var value = property.GetValue<TargetHashKeyZ>();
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
            properties.Draw(ref rect, "hash", ERectSlideDir.None);
        }

        protected override void DrawCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            rect.AdjustToLine(false);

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
                properties.Draw(ref rect, "hash", ERectSlideDir.None, false);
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