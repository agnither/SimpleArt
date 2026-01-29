using System;
using System.Collections;
using System.Collections.Generic;
using Config;
using UI.Popups;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI.Screens.Menu
{
    public class GalleryView : MonoBehaviour
    {
        [SerializeField] private ItemsProvider _itemsProvider;
        [SerializeField] private SpriteLoader _spriteLoader;
        
        [SerializeField] private TabPanelView _tabPanel;
        [SerializeField] private TileView _tilePrefab;
        
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private Transform _container;
        
        [SerializeField] private ItemPopup _itemPopup;
        [SerializeField] private PremiumPopup _premiumPopup;
        
        private RectTransform _scrollRectTransform;
        
        private List<TileView> _items = new();
        
        private void Awake()
        {
            _scrollRectTransform = _scrollRect.GetComponent<RectTransform>();
            
            _tabPanel.AddTab("All", OnAllTab);
            _tabPanel.AddTab("Odd", OnOddTab);
            _tabPanel.AddTab("Even", OnEvenTab);

            foreach (var item in _itemsProvider.Items)
            {
                var tile = Instantiate(_tilePrefab, _container);
                tile.Init(item, _spriteLoader);
                tile.OnClick += () => OnItemClicked(tile.Item);
                _items.Add(tile);
            }
            
            _scrollRect.onValueChanged.AddListener(OnScrollValueChanged);
            OnAllTab();
        }

        private void OnItemClicked(ItemData item)
        {
            if (item.Premium)
            {
                _premiumPopup.Show();
            }
            else
            {
                _itemPopup.Show(item);
            }
        }

        private IEnumerator LaunchCoro()
        {
            yield return new WaitForEndOfFrame();
            
            OnScrollValueChanged(_scrollRect.normalizedPosition);
        }

        private void OnScrollValueChanged(Vector2 value)
        {
            _items.ForEach(i =>
            {
                if (i.isActiveAndEnabled)
                {
                    i.LazyLoad(_scrollRectTransform);
                }
            });
        }

        private void OnAllTab()
        {
            Filter();
        }
        
        private void OnOddTab()
        {
            Filter(x => x % 2 == 1);
        }
        
        private void OnEvenTab()
        {
            Filter(x => x % 2 == 0);
        }

        private void Filter(Func<int, bool> filter = null)
        {
            foreach (var item in _items)
            {
                if (filter != null)
                {
                    var active = filter(item.Id);
                    item.gameObject.SetActive(active);
                }
                else
                {
                    item.gameObject.SetActive(true);
                }
            }

            StartCoroutine(LaunchCoro());
        }
    }
}