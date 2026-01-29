using System;
using Config;
using UnityEngine;
using UnityEngine.UI;
using Utils;

namespace UI.Screens.Menu
{
    public class TileView : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private GameObject _loader;
        [SerializeField] private GameObject _premium;
        [SerializeField] private Button _button;

        private ItemData _item;
        public ItemData Item => _item;
        public int Id => _item.Id;

        private RectTransform _rectTransform;
        
        private SpriteLoader _spriteLoader;

        public event Action OnClick;

        private bool _isRequested;

        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
            
            _button.onClick.AddListener(Click);
        }

        public void Init(ItemData item, SpriteLoader spriteLoader)
        {
            _item = item;
            
            _loader.SetActive(false);
            _premium.SetActive(_item.Premium);

            _spriteLoader = spriteLoader;
        }

        private void Click()
        {
            OnClick?.Invoke();
        }

        public void LazyLoad(RectTransform rectTransform)
        {
            if (_isRequested) return;
            if (_item.Sprite) return;
            
            var parent = rectTransform.GetWorldRect();
            var current = _rectTransform.GetWorldRect();

            var top = current.center.y + current.size.y / 2;
            var bottom = current.center.y - current.size.y / 2;
            var parentTop = parent.center.y + parent.size.y / 2;
            var parentBottom = parent.center.y - parent.size.y / 2;
            if (top < parentTop && top > parentBottom || bottom > parentBottom && bottom < parentTop)
            {
                Load();
            }
        }

        public void Load()
        {
            if (_isRequested) return;
            if (_item.Sprite) return;

            LaunchLoad();
        }

        private void LaunchLoad()
        {
            _loader.SetActive(true);
            
            _isRequested = true;
            _spriteLoader.Load($"http://data.ikppbb.com/test-task-unity-data/pics/{_item.Id}.jpg", sprite =>
            {
                _item.SetSprite(sprite);
                _image.sprite = sprite;
                _image.color = Color.white;
                
                _loader.SetActive(false);
            });
        }
    }
}