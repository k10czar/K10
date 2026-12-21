using Rogue.REditor;
using Skyx.RuntimeEditor;
using UnityEditor;
using UnityEngine;

namespace Rogue.KeyZSystem.REditor
{
    [CustomPropertyDrawer(typeof(EnumKeyZ<>))]
    public class EnumKeyZDrawer : KeyZDrawer
    {
        protected override void DrawExpanded(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var value = property.GetValue<KeyZ>();
            var isArray = property.IsArrayEntry();

            var append = isArray ? "Enum Key" : value.DisplayName;
            var title = isArray
                ? value.DisplayName.AppendInfo(append, EElementSize.SingleLine)
                : property.displayName.AppendInfo(append, EElementSize.SingleLine);

            var skope = new SkopeInfo(EScopeType.Foldout, property, title, EColor.Secondary, EElementSize.Secondary);
            if (property.IsManagedRef()) skope.AddUniqueButton(TypePickerButton);

            using var scope = Skope.Open(ref rect, skope);
            if (!scope.IsExpanded) return;

            rect.AdjustToLine(false);
            properties.Draw(ref rect, "value", ERectSlideDir.None);
        }

        protected override void DrawCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var value = property.GetValue<KeyZ>();
            rect.AdjustToLine(false);

            var label = property.IsArrayEntry() ? value.DisplayName : property.displayName;
            DrawCompactExpand(ref rect, property, label);
            properties.Draw(ref rect, "value", ERectSlideDir.None, false);
        }

        protected override void DrawUltraCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            properties.Draw(ref rect, "value", ERectSlideDir.None, false);
        }

        protected override float GetExpandedHeight(PropertyCollection properties)
            => Skope.ScopeHeight(EScopeType.Foldout, true) + SkyxStyles.FullLineHeight;
    }
}