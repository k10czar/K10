using System;
using System.Collections.Generic;
using System.Linq;
using Rogue.REditor;
using Skyx.RuntimeEditor;
using UnityEditor;
using UnityEngine;

namespace Rogue.KeyZSystem.REditor
{
    public abstract class RefKeyZDrawer<T> : KeyZDrawer where T : KeyZ
    {
        protected abstract IEnumerable<KeyZ> GetValidKeys(SerializedProperty property);

        private static void DrawObjectPicker(ref Rect rect, PropertyCollection properties, string label, bool currentIsValid, IEnumerable<KeyZ> validKeys)
        {
            if (!SkyxGUI.Button(rect, label, currentIsValid ? EColor.Support : EColor.Danger)) return;

            if (!validKeys.Any())
            {
                Debug.LogError("No valid keys found!");
                return;
            }

            var currentValue = properties["hash"].intValue;

            var menu = new GenericMenu();

            foreach (var candidate in validKeys)
                menu.AddItem(new GUIContent(candidate.DisplayName), candidate.Value == currentValue, () => MatchSelectedKey(properties, candidate));

            menu.ShowAsContext();
        }

        private static void MatchSelectedKey(PropertyCollection properties, KeyZ target)
        {
            properties["hash"].intValue = target.Value;
            properties["displayName"].stringValue = target.DisplayName;
            properties.Apply("Match target key");
        }

        protected override void DrawExpanded(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var value = property.GetValue<T>();
            var validKeys = GetValidKeys(property);

            var currentValue = properties["hash"].intValue;
            var currentKey = validKeys.FirstOrDefault(entry => entry.Value == currentValue);
            var currentIsValid = currentKey != null;
            var isArray = property.IsArrayEntry();

            var (append, color) = currentIsValid
                ? (isArray ? "Internal Ref" : value.DisplayName, EColor.Support)
                : ("Invalid Hash!", EColor.Danger);

            var title = isArray
                ? value.DisplayName.AppendInfo(append, EElementSize.SingleLine, color)
                : property.displayName.AppendInfo(append, EElementSize.SingleLine, color);

            var skope = new SkopeInfo(EScopeType.Foldout, property, title, EColor.Secondary, EElementSize.Secondary);

            if (property.IsManagedRef()) skope.AddUniqueButton(TypePickerButton);

            using var scope = Skope.Open(ref rect, skope);
            if (!scope.IsExpanded) return;

            rect.ExtractLineDef(out var startX, out var totalWidth);
            rect.AdjustToLine(false);

            if (currentIsValid && SkyxGUI.MiniButton(ref rect, "↻", EColor.Support, "Sync", true))
            {
                properties["displayName"].stringValue = currentKey.DisplayName;
                property.Apply();
                return;
            }

            DrawObjectPicker(ref rect, properties, "Select Target Key", currentIsValid, validKeys);

            rect.NextLine(startX, totalWidth);

            EditorGUI.BeginDisabledGroup(true);
            properties.Draw(ref rect, "displayName", ERectSlideDir.Vertical);
            EditorGUI.EndDisabledGroup();

            if (SkyxGUI.MiniButton(ref rect, "C", EColor.Support, "Copy hash?", true))
                EditorGUIUtility.systemCopyBuffer = currentValue.ToString();

            EditorGUI.BeginDisabledGroup(true);
            properties.Draw(ref rect, "hash", ERectSlideDir.None);
            EditorGUI.EndDisabledGroup();
        }

        protected override void DrawCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var value = property.GetValue<T>();
            var (label, buttonText) = property.IsArrayEntry()
                ? (value.DisplayName, "Select Target Key")
                : (property.displayName, value.DisplayName);

            var validKeys = GetValidKeys(property);
            var currentValue = properties["hash"].intValue;
            var currentKey = validKeys.FirstOrDefault(entry => entry.Value == currentValue);
            var currentIsValid = currentKey != null;

            rect.AdjustToLine(false);

            if (currentIsValid && SkyxGUI.MiniButton(ref rect, "↻", EColor.Support, "Sync", true))
            {
                properties["displayName"].stringValue = currentKey.DisplayName;
                property.Apply();
                return;
            }

            DrawCompactExpand(ref rect, property, label);
            DrawObjectPicker(ref rect, properties, buttonText, currentIsValid, validKeys);
        }

        protected override void DrawUltraCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var value = property.GetValue<T>();
            var validKeys = GetValidKeys(property);
            var currentValue = properties["hash"].intValue;
            var currentKey = validKeys.FirstOrDefault(entry => entry.Value == currentValue);
            var currentIsValid = currentKey != null;

            DrawObjectPicker(ref rect, properties, value.DisplayName, currentIsValid, validKeys);
        }

        protected override float GetExpandedHeight(PropertyCollection properties)
            => Skope.ScopeHeight(EScopeType.Foldout, true) + 3 * SkyxStyles.FullLineHeight;
    }
}