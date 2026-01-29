using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Utils
{
    [RequireComponent(typeof(RectTransform))]
    public class ButtonTween : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float _scale = 0.9f;
        
        private RectTransform _rectTransform;
        
        private void Awake()
        {
            _rectTransform = GetComponent<RectTransform>();
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            _rectTransform.DOScale(_scale, 0.2f);
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            _rectTransform.DOScale(1f, 0.2f);
        }
    }
}