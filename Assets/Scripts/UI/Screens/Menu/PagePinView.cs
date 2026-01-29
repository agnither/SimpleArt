using UnityEngine;
using UnityEngine.UI;

namespace UI.Screens.Menu
{
    [RequireComponent(typeof(Image))]
    public class PagePinView : MonoBehaviour
    {
        [SerializeField] private Sprite _active;
        [SerializeField] private Sprite _inactive;
        
        private Image _view;

        private void Awake()
        {
            _view = GetComponent<Image>();
        }

        public void SetActive(bool active)
        {
            _view.sprite = active ? _active : _inactive;
        }
    }
}