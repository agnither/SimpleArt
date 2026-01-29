using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Utils
{
    [ExecuteAlways]
    public class ContentFitter : UIBehaviour
    {
        [SerializeField] private RectTransform _content;
        [SerializeField] private bool _fitWidth;
        [SerializeField] private bool _fitHeight;
        
        private RectTransform _rectTransform;

        private Rect _size;

        protected override void Start()
        {
            Resize();
        }

        protected override void OnRectTransformDimensionsChange()
        {
            Resize();
        }
        
        private void Resize()
        {
            if (!_rectTransform)
            {
                _rectTransform = GetComponent<RectTransform>();
            }
            _size = _rectTransform.rect;

            if (!_content) return;
            
            for (int i = 0; i < _content.childCount; i++)
            {
                var element = _content.GetChild(i).GetComponent<LayoutElement>();
                if (_fitWidth) element.minWidth = _size.width;
                if (_fitHeight) element.minHeight = _size.height;
            }
        }
    }
}