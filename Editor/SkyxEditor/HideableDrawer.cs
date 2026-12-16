using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

namespace Rogue.REditor
{
    public class HideableDrawerData
    {
        private readonly Dictionary<string, List<ConditionalVisibilityAttribute>> _conditionalByProperty = new();

        public string HideSource { get; private set; }
        public bool HasValidSource => !string.IsNullOrEmpty(HideSource);

        public HideableDrawerData(Type parentType, PropertyCollection properties)
        {
            if (parentType == null)
                return;

            const BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
            Type detectedEnumType = null;

            // 1. Inspect all fields and C# properties on the target struct/class for HideIf / ShowIf attributes
            var members = new List<MemberInfo>();
            members.AddRange(parentType.GetFields(flags));
            members.AddRange(parentType.GetProperties(flags));

            foreach (var member in members)
            {
                var attributes = member.GetCustomAttributes<ConditionalVisibilityAttribute>(true).ToList();
                if (attributes.Count == 0)
                    continue;

                var serializedName = member is PropertyInfo
                    ? member.Name.ToBackingFieldName()
                    : member.Name;

                if (!_conditionalByProperty.TryGetValue(serializedName, out var conditionsList))
                {
                    conditionsList = new List<ConditionalVisibilityAttribute>();
                    _conditionalByProperty[serializedName] = conditionsList;
                }

                foreach (var attr in attributes)
                {
                    if (detectedEnumType == null)
                        detectedEnumType = attr.EnumType;
                    else if (detectedEnumType != attr.EnumType)
                        throw new ArgumentException("All enum values in a single attribute must share the same enum type.");

                    conditionsList.Add(attr);
                }
            }

            if (detectedEnumType == null)
                return;

            foreach (var innerProp in properties.AllProperties)
            {
                if (innerProp.propertyType is not SerializedPropertyType.Enum)
                    continue;

                var field = innerProp.GetFieldInfo();
                if (field != null && field.FieldType == detectedEnumType)
                {
                    HideSource = innerProp.name;
                    break;
                }
            }
        }

        public bool ShouldDraw(SerializedProperty property, int referenceValue)
        {
            // No rules attached to this property -> always visible
            if (!_conditionalByProperty.TryGetValue(property.name, out var conditionalAttributes))
                return true;

            foreach (var conditionalAtt in conditionalAttributes)
            {
                if (!conditionalAtt.ShouldDraw(referenceValue))
                    return false;
            }

            return true;
        }
    }

    public class HideablesDrawer : PropertyEditor
    {
        private HideableDrawerData GetHideableData(SerializedProperty property, PropertyCollection properties)
        {
            if (EditorDataCache.TryGet(property, out HideableDrawerData hideableData))
                return hideableData;

            hideableData = new HideableDrawerData(fieldInfo.FieldType, properties);
            EditorDataCache.Cache(property, hideableData);

            return hideableData;
        }

        protected override void Draw(Rect rect, SerializedProperty property, GUIContent label)
        {
            var properties = GetProperties(property);
            var hideableData = GetHideableData(property, properties);

            if (!hideableData.HasValidSource)
                properties.DrawExcept(ref rect);
            else
            {
                var referenceValue = properties[hideableData.HideSource].enumValueFlag;

                foreach (var innerProp in properties.AllProperties)
                {
                    if (hideableData.ShouldDraw(innerProp, referenceValue))
                        properties.ResetAndDraw(ref rect, innerProp);
                }
            }
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var properties = GetProperties(property);
            var hideableData = GetHideableData(property, properties);

            if (!hideableData.HasValidSource)
                return properties.GetTotalHeightExcluding();

            var referenceValue = properties[hideableData.HideSource].enumValueFlag;

            var height = 0f;
            foreach (var innerProp in properties.AllProperties)
            {
                if (!hideableData.ShouldDraw(innerProp, referenceValue))
                    continue;

                height += SkyxStyles.ElementsMargin;
                height += properties.GetPropertyHeight(innerProp);
            }

            return height;
        }
    }
}