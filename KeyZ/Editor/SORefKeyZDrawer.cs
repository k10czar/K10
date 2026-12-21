using System;
using System.Collections.Generic;
using System.Reflection;
using Rogue.REditor;
using Skyx.RuntimeEditor;
using Unity.Scripting.LifecycleManagement;
using UnityEditor;
using UnityEngine;

namespace Rogue.KeyZSystem.REditor
{
    [NoAutoStaticsCleanup]
    [CustomPropertyDrawer(typeof(SORefKeyZ))]
    public class SORefKeyZDrawer : KeyZDrawer
    {
        private void DrawObjectPicker(ref Rect rect, SerializedProperty property, SORefKeyZ myKey, KeyZBoundSOBase target, bool showLabel)
        {
            var validAtt = (ValidRefKeyZAttribute) Attribute.GetCustomAttribute(fieldInfo, typeof(ValidRefKeyZAttribute));
            var targetType = validAtt?.ValidType ?? typeof(KeyZBoundSOBase);

            EditorGUI.BeginChangeCheck();
            var label = showLabel ? new GUIContent("Change Ref:") : GUIContent.none;
            target = (KeyZBoundSOBase) EditorGUI.ObjectField(rect, label, target, targetType, false);
            if (!EditorGUI.EndChangeCheck()) return;

            EditorDataCache.Release(property);
            EditorDataCache.Cache(property, target);

            var prop = property.FindPropertyRelative("refPath");
            prop.stringValue = target == null ? string.Empty : AssetDatabase.GetAssetPath(target);
            prop.Apply();

            SyncHash(property, myKey, target);
        }

        private bool TryGetCurrentTarget(SerializedProperty property, SORefKeyZ myKey, out KeyZBoundSOBase target)
        {
            if (EditorDataCache.TryGet(property, out target)) return true;

            if (string.IsNullOrEmpty(myKey.refPath))
            {
                EditorDataCache.Cache(property, null);
                return false;
            }

            target = AssetDatabase.LoadAssetAtPath<KeyZBoundSOBase>(myKey.refPath);

            if (target != null)
            {
                target.Setup();
                if (!Equals(target.Key, myKey))
                    FixMismatchingKeys(property, myKey, ref target);
            }
            else
            {
                if (!FixMissingWrongPath(property, myKey, ref target))
                    return false;
            }

            EditorDataCache.Cache(property, target);
            return true;
        }

        protected override void DrawExpanded(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var myKey = property.GetValue<SORefKeyZ>();
            var isArray = property.IsArrayEntry();

            var hasTarget = TryGetCurrentTarget(property, myKey, out var target);

            var (append, color) = hasTarget
                ? (isArray ? "SO Ref Key" : myKey.DisplayName, EColor.Support)
                : ("Invalid Ref!", EColor.Danger);

            var title = isArray
                ? myKey.DisplayName.AppendInfo(append, EElementSize.SingleLine, color)
                : property.displayName.AppendInfo(append, EElementSize.SingleLine, color);

            var skope = new SkopeInfo(EScopeType.Foldout, property, title, EColor.Secondary, EElementSize.Secondary);
            if (property.IsManagedRef()) skope.AddUniqueButton(TypePickerButton);

            using var scope = Skope.Open(ref rect, skope);
            if (!scope.IsExpanded) return;

            rect.ExtractLineDef(out var startX, out var totalWidth);
            rect.AdjustToLine(false);

            if (!hasTarget)
            {
                EditorGUI.LabelField(rect, "Invalid asset path!", SkyxStyles.BoldStyle.With(EColor.Danger));
                rect.NextSameLine();
            }

            DrawObjectPicker(ref rect, property, myKey, target, true);
            rect.NextSameLine();

            EditorGUI.BeginDisabledGroup(true);
            properties.Draw(ref rect, "refPath", ERectSlideDir.None);
            rect.NextLine(startX, totalWidth);
            properties.Draw(ref rect, "displayName", ERectSlideDir.Vertical);
            EditorGUI.EndDisabledGroup();

            if (SkyxGUI.MiniButton(ref rect, "C", EColor.Support, "Copy hash?", true))
                EditorGUIUtility.systemCopyBuffer = myKey.Value.ToString();

            EditorGUI.BeginDisabledGroup(true);
            properties.Draw(ref rect, "hash", ERectSlideDir.None);
            EditorGUI.EndDisabledGroup();
        }

        protected override void DrawCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var myKey = property.GetValue<SORefKeyZ>();
            var hasTarget = TryGetCurrentTarget(property, myKey, out var target);

            rect.AdjustToLine(false);

            if (property.IsArrayEntry())
            {
                DrawCompactExpand(ref rect, property, null);
                rect.DivideRect(2);
                SkyxGUI.DrawLabel(ref rect, hasTarget ? myKey.DisplayName : "Invalid Ref", false, hasTarget ? EColor.Primary : EColor.Danger, true);
                rect.SlideSame();
            }
            else DrawCompactExpand(ref rect, property, property.displayName);

            DrawObjectPicker(ref rect, property, myKey, target, false);
        }

        protected override void DrawUltraCompact(ref Rect rect, SerializedProperty property, PropertyCollection properties)
        {
            var myKey = property.GetValue<SORefKeyZ>();
            TryGetCurrentTarget(property, myKey, out var target);
            DrawObjectPicker(ref rect, property, myKey, target, false);
        }

        protected override float GetExpandedHeight(PropertyCollection properties)
        {
            var property = properties.MainProperty;
            var myKey = property.GetValue<SORefKeyZ>();
            var hasTarget = TryGetCurrentTarget(property, myKey, out _);

            return Skope.ScopeHeight(EScopeType.Foldout, true) +
                   (4 + (hasTarget ? 0 : 1)) * SkyxStyles.FullLineHeight;
        }

        #region Sync Fixes

        private static readonly Dictionary<Type, Func<KeyZBoundCollectionCapsule>> _collectionCapsules = new();

        public static void RegisterCollection(Type soType, Func<KeyZBoundCollectionCapsule> getCapsule)
            => _collectionCapsules[soType] = getCapsule;

        private static void SyncHash(SerializedProperty property, SORefKeyZ myKey, KeyZBoundSOBase target)
        {
            target.Setup();
            var targetKey = target.Key;

            property.PrepareForChanges("Syncing hash");
            myKey.Copy(targetKey);
            property.ApplyDirectChanges();
        }

        private void FixMismatchingKeys(SerializedProperty property, SORefKeyZ wrongValueKey, ref KeyZBoundSOBase target)
        {
            var capsule = GetCollectionCapsule(fieldInfo);
            if (capsule == null)
                return;

            if (capsule.HasLoadedItems())
            {
                if (capsule.IsLoaded(wrongValueKey))
                {
                    var existing = capsule.Get(wrongValueKey);

                    Debug.LogError($"<color={Colors.Console.Danger.ToHexRGB()}>Something really strange happened!</color> SORef VALUE = {existing} | PATH = {target}\nat property path: {property.propertyPath}", existing.SourceObj);

                    target = existing.SourceObj;
                    property.FindPropertyRelative("refPath").stringValue = AssetDatabase.GetAssetPath(target);
                    property.Apply();

                    return;
                }
            }

            var targetKey = target.Key;
            property.FindPropertyRelative("hash").intValue = targetKey.Value;
            property.FindPropertyRelative("displayName").stringValue = targetKey.DisplayName;
            property.Apply();

            Debug.LogWarning($"SORef Value mismatch! Synced with SO at '{wrongValueKey.refPath}'", target);
        }

        private bool FixMissingWrongPath(SerializedProperty property, SORefKeyZ wrongPathKey, ref KeyZBoundSOBase target)
        {
            var capsule = GetCollectionCapsule(fieldInfo);
            if (capsule == null || !capsule.HasLoadedItems())
            {
                Debug.LogWarning("SORef is wrong but SOCollection is not loaded to trigger auto fix!");
                return false;
            }

            if (capsule.IsLoaded(wrongPathKey))
            {
                var existing = capsule.Get(wrongPathKey);

                target = existing.SourceObj;
                property.FindPropertyRelative("refPath").stringValue = AssetDatabase.GetAssetPath(target);
                property.Apply();

                return true;
            }

            Debug.LogError($"<color={Colors.Console.Danger.ToHexRGB()}>Something really strange happened!</color> SORef VALUE and PATH are wrong! Cleared Refs!\nat property path: {property.propertyPath}");

            property.FindPropertyRelative("refPath").stringValue = string.Empty;
            property.FindPropertyRelative("hash").intValue = 0;
            property.FindPropertyRelative("displayName").stringValue = HashKeyZ.InvalidHashName;
            property.Apply();

            return false;
        }

        private static KeyZBoundCollectionCapsule GetCollectionCapsule(FieldInfo fieldInfo)
        {
            var validAtt = (ValidRefKeyZAttribute) Attribute.GetCustomAttribute(fieldInfo, typeof(ValidRefKeyZAttribute));
            if (validAtt == null)
            {
                Debug.LogError("Missing ValidRefKeyZAttribute to auto fix SOKey!");
                return null;
            }

            if (_collectionCapsules.TryGetValue(validAtt.ValidType, out var getCapsule))
                return getCapsule();

            Debug.LogError($"Don't know how to auto fix {validAtt.ValidType} SORef key!");

            return null;
        }

        #endregion
    }
}