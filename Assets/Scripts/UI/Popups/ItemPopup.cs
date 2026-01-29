using Config;
using DG.Tweening;
using Managers;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Popups
{
    public class ItemPopup : MonoBehaviour
    {
        [SerializeField] private Image _image;
        [SerializeField] private GameObject _loader;
    
        private Color _defaultColor;

        private void Awake()
        {
            _defaultColor = _image.color;
            _loader.SetActive(false);
        }

        public void Show(ItemData item)
        {
            if (item.Sprite)
            {
                _image.sprite = item.Sprite;
                _image.color = Color.white;
            
                _loader.SetActive(false);
            }
            else
            {
                _image.sprite = null;
                _image.color = _defaultColor;
            
                _loader.SetActive(true);
                item.OnLoaded += () =>
                {
                    _image.sprite = item.Sprite;
                    _image.color = Color.white;
                
                    _loader.SetActive(false);
                };
            }
        
            gameObject.SetActive(true);
        
            SoundManager.Instance.PlayPopupSound();
        
            _image.rectTransform.DOPunchScale(0.1f * Vector3.one, 0.3f, 5);
        }
    }
}