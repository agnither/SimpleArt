using System.Collections.Generic;
using UnityEngine;

namespace UI.Screens.Menu
{
    public class PaginationView : MonoBehaviour
    {
        [SerializeField] private PagePinView _pagePinPrefab;

        private List<PagePinView> _items = new();

        public void AddPages(int count)
        {
            for (int i = 0; i < count; i++)
            {
                var page = Instantiate(_pagePinPrefab, transform);
                _items.Add(page);
            }
        }

        public void SetActive(int index)
        {
            for (var i = 0; i < _items.Count; i++)
            {
                _items[i].SetActive(i == index);
            }
        }
        
        public void DisableAll()
        {
            for (var i = 0; i < _items.Count; i++)
            {
                _items[i].SetActive(false);
            }
        }
    }
}