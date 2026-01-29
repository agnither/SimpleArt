using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Utils
{
    public class ContentColumnSetter : UIBehaviour
    {
        [SerializeField] private GridLayoutGroup _gridLayoutGroup;
        
        private RectTransform _rectTransform;
        
        protected override void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        protected override void OnRectTransformDimensionsChange()
        {
            base.OnRectTransformDimensionsChange();

            if (_rectTransform)
            {
                _gridLayoutGroup.constraintCount = _rectTransform.rect.width >= 2000 ? 3 : 2;
            } 
        }
    }
}