using Rogue.REditor;
using Skyx.RuntimeEditor;
using UnityEditor;
using UnityEngine;

namespace Rogue.KeyZSystem.REditor
{
    [CustomPropertyDrawer(typeof(DummyKeyZ))]
    public class DummyKeyZDrawer : KeyZDrawer
    {
        protected override void DrawExpanded(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var value = property.GetValue<KeyZ>();
            var isArray = property.IsArrayEntry();

            var append = isArray ? "Dummy Key" : value.DisplayName;
            var title = isArray
                ? value.DisplayName.AppendInfo(append, EElementSize.SingleLine)
                : property.displayName.AppendInfo(append, EElementSize.SingleLine);

            var skope = new SkopeInfo(EScopeType.Foldout, property, title, EColor.Secondary, EElementSize.Secondary);
            if (property.IsManagedRef()) skope.AddUniqueButton(TypePickerButton);

            using var scope = Skope.Open(ref rect, skope);
            if (!scope.IsExpanded) return;

            DrawDummyLabel(ref rect);
            properties.Draw(ref rect, "displayName", ERectSlideDir.None);
        }

        protected override void DrawCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            rect.AdjustToLine(false);

            if (property.IsArrayEntry())
            {
                DrawCompactExpand(ref rect, property, "Dummy Key");
                properties.Draw(ref rect, "displayName", ERectSlideDir.None, false);
            }
            else
            {
                var label = $"<color={EColor.Support.ToHexRGB()}><size={SkyxStyles.SmallFontSize}>dummy</size></color> {property.displayName}";
                DrawCompactExpand(ref rect, property, label);
                properties.Draw(ref rect, "displayName", ERectSlideDir.None, false);
            }
        }

        protected override void DrawUltraCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            DrawDummyLabel(ref rect);
            properties.Draw(ref rect, "displayName", ERectSlideDir.None, false);
        }

        private static void DrawDummyLabel(ref Rect rect)
        {
            var dummyRect = rect.ExtractRect(40, false, 0);
            using var _ = EditorIndentScope.Set(0);
            EditorGUI.LabelField(dummyRect, "Dummy", SkyxStyles.SmallLabel);
        }

        protected override float GetExpandedHeight(PropertyCollection properties)
            => Skope.ScopeHeight(EScopeType.Foldout, true) + SkyxStyles.FullLineHeight;
    }
}