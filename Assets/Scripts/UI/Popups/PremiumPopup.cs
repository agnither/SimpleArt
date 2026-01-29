using DG.Tweening;
using Managers;
using UnityEngine;

namespace UI.Popups
{
    public class PremiumPopup : MonoBehaviour
    {
        [SerializeField] private RectTransform _popup;
    
        public void Show()
        {
            gameObject.SetActive(true);
        
            SoundManager.Instance.PlayPopupSound();
        
            _popup.DOPunchScale(0.1f * Vector3.one, 0.3f, 5);
        }
    }
}