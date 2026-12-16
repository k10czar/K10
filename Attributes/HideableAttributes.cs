using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Rogue.Helpers;

namespace Rogue.REditor
{
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
    public abstract class ConditionalVisibilityAttribute : Attribute
    {
        private const BindingFlags Flags = BindingFlags.Public | BindingFlags.Static;

        public enum EFieldType
        {
            Field,
            Method,
            Property,
        }

        public Type EnumType { get; private set; }

        private readonly HashSet<int> _targetValues;
        private int _targetMask;

        protected abstract bool HideOnMatch { get; }

        protected ConditionalVisibilityAttribute(bool isMask)
        {
            if (!isMask)
                _targetValues = new HashSet<int>();
        }

        protected ConditionalVisibilityAttribute(Type providerType, string fieldName, EFieldType fieldType = EFieldType.Field)
            : this(false)
        {
            var target = fieldType switch
            {
                EFieldType.Field => providerType.GetField(fieldName, Flags)?.GetValue(null),
                EFieldType.Method => providerType.GetMethod(fieldName, Flags)?.Invoke(null, null),
                EFieldType.Property => providerType.GetProperty(fieldName, Flags)?.GetValue(null),
                _ => throw new ArgumentOutOfRangeException()
            };

            FillValues(false, (target as IEnumerable)?.Cast<object>());
        }

        protected void FillValues(bool isMask, IEnumerable<object> enumValues)
        {
            foreach (var val in enumValues)
            {
                if (EnumType == null)
                    EnumType = val.GetType();
                else if (EnumType != val.GetType())
                    throw new ArgumentException("All enum values in a single attribute must share the same enum type.", nameof(enumValues));

                var value = Convert.ToInt32(val);

                if (isMask) _targetMask |= value;
                else _targetValues.Add(value);
            }
        }

        public bool ShouldDraw(int referenceValue)
        {
            var isMatch = _targetValues?.Contains(referenceValue) ?? _targetMask.MasksIntersect(referenceValue);

            if (HideOnMatch && isMatch)
                return false;

            return HideOnMatch || isMatch;
        }
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
    public sealed class HideIfAttribute : ConditionalVisibilityAttribute
    {
        protected override bool HideOnMatch => true;

        public HideIfAttribute(params object[] enumValues) : base(false) => FillValues(false, enumValues);
        public HideIfAttribute(bool isMask, params object[] enumValues) : base(isMask) => FillValues(false, enumValues);

        public HideIfAttribute(Type providerType, string fieldName, EFieldType fieldType = EFieldType.Field)
            : base(providerType, fieldName, fieldType) {}
    }

    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = true)]
    public sealed class ShowIfAttribute : ConditionalVisibilityAttribute
    {
        protected override bool HideOnMatch => false;

        public ShowIfAttribute(params object[] enumValues) : base(false) => FillValues(false, enumValues);
        public ShowIfAttribute(bool isMask, params object[] enumValues) : base(isMask) => FillValues(false, enumValues);

        public ShowIfAttribute(Type providerType, string fieldName, EFieldType fieldType = EFieldType.Field)
            : base(providerType, fieldName, fieldType) {}
    }
}