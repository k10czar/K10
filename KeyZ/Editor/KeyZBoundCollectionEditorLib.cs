using System.Collections.Generic;
using System.Linq;
using K10.EditorUtils;
using Rogue.REditor;
using UnityEditor;
using UnityEditor.AddressableAssets.Settings;
using UnityEngine;

namespace Rogue.KeyZSystem.REditor
{
    public static class KeyZBoundCollectionEditorLib
    {
        public static void DrawChangeAddressables<T>(IReadOnlyList<KeyZBoundCollectionSO<T>> collections, Object target)
            where T : IKeyZBoundSOData
        {
            var clicked = SkyxLayout.Button("Change Collection", EColor.Info);
            SkyxLayout.CompactSpace();

            if (!clicked) return;

            var menu = new GenericMenu();

            foreach (var candidate in collections)
            {
                var label = candidate.AddressablesLabel.labelString;
                menu.AddItem(label, OnClick);
                void OnClick() => target.SetAddressableGroupAndLabel(candidate.AddressablesGroupName, label, true);
            }

            menu.ShowAsContext();
        }

        public static bool IsMyEntry<T>(this KeyZBoundCollectionSO<T> collection, AddressableAssetEntry entry)
            where T : IKeyZBound
            => entry.parentGroup?.Name == collection.AddressablesGroupName && entry.labels.Contains(collection.AddressablesLabel.labelString);

        public static bool TryGetMyCollection<T>(AddressableAssetEntry entry, IReadOnlyList<KeyZBoundCollectionSO<T>> fluxCollections, out KeyZBoundCollectionSO<T> collection)
            where T : IKeyZBoundSOData
        {
            collection = fluxCollections.FirstOrDefault(collection => collection.IsMyEntry(entry));
            return collection != null;
        }
    }
}