using Unity.Profiling;
using UnityEditor;
using UnityEngine;

namespace Rogue.REditor
{
    public abstract class PropertyEditor : PropertyDrawer
    {
        private static readonly ProfilerMarker _drawMarker = new("PropertyEditor.Draw");

        protected virtual bool FlagPropertyBounds => true;

        protected static T GetTarget<T>(SerializedProperty property) where T: class => property.GetValue<T>();
        protected static PropertyCollection GetProperties(SerializedProperty property) => PropertyCollection.Get(property);

        protected virtual void Draw(Rect rect, SerializedProperty property, GUIContent label)
        {
            var properties = GetProperties(property);
            properties.DrawExcept(ref rect);
        }

        public override void OnGUI(Rect rect, SerializedProperty property, GUIContent label)
        {
            using var profilerMarker = _drawMarker.Auto();

            if (FlagPropertyBounds) EditorGUI.BeginProperty(rect, label, property);
            Draw(rect, property, label);
            if (FlagPropertyBounds) EditorGUI.EndProperty();
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var properties = PropertyCollection.Get(property);
            return properties.GetTotalHeightExcluding();
        }

        protected static void ApplyDirectTargetChanges(SerializedProperty property)
        {
            EditorUtility.SetDirty(property.serializedObject.targetObject);
            property.serializedObject.Update();
        }

        public virtual bool ResetNewObject(SerializedProperty newElement) => false;
        public virtual bool ResetDuplicatedObject(SerializedProperty newElement) => false;
    }
}