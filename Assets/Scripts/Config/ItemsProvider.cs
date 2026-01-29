using System;
using System.Collections.Generic;
using UnityEngine;

namespace Config
{
    [CreateAssetMenu(fileName = "ItemsProvider", menuName = "Config/Items Provider")]
    public class ItemsProvider : ScriptableObject
    {
        [SerializeField] private List<ItemData> _items = new();
        public List<ItemData> Items => _items;
    }

    [Serializable]
    public class ItemData
    {
        public int Id;
        public bool Premium;

        public Sprite Sprite { get; private set; }
        public event Action OnLoaded;

        public void SetSprite(Sprite sprite)
        {
            Sprite = sprite;
            OnLoaded?.Invoke();
        }
    }
}