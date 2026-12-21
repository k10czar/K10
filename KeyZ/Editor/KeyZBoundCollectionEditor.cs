using Rogue.REditor;
using UnityEditor;

namespace Rogue.KeyZSystem.REditor
{
    public abstract class KeyZBoundCollectionEditor<T> : InspectorEditor<KeyZBoundCollectionSO<T>>
        where T : IKeyZBound
    {
        protected override void DrawConfigs()
        {
            Properties.DrawIncluding(("AddressablesGroupName", true), ("AddressablesLabel", true));

            var collection = Target;
            var handler = collection.EditorOnlyHandler;

            SkyxLayout.Separator();

            if (handler == null || !handler.IsInitialized)
            {
                if (SkyxLayout.Button("Initialize", EColor.Primary))
                    collection.Load();

                return;
            }

            if (SkyxLayout.Button("ReInitialize", EColor.Secondary))
            {
                collection.Release();
                collection.Load(true);
            }

            SkyxLayout.Space();

            foreach (var entry in handler.mySources)
            {
                if (SkyxLayout.Button(entry.Data.Key.DisplayNameOrValue))
                    EditorGUIUtility.PingObject(entry);
            }
        }
    }
}