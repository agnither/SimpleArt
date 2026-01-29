using UnityEditor;
using UnityEngine;

namespace Config.Editor
{
    [CustomEditor(typeof(ItemsProvider))]
    public class ItemsProviderEditor : UnityEditor.Editor
    {
        public override void OnInspectorGUI()
        {
            ItemsProvider itemsProvider = (ItemsProvider) target;
            
            if (GUILayout.Button("Fill Mock Data"))
            {
                itemsProvider.Items.Clear();
            
                for (int i = 0; i < 66; i++)
                {
                    var item = new ItemData();
                    item.Id = i + 1;
                    item.Premium = i % 4 == 3;
                    itemsProvider.Items.Add(item);
                }
            
                EditorUtility.SetDirty(itemsProvider);
            }
        
            base.OnInspectorGUI();
        }
    }
}