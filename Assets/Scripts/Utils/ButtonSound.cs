using Managers;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Utils
{
    public class ButtonSound : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public void OnPointerDown(PointerEventData eventData)
        {
            SoundManager.Instance.PlayDownSound();
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            SoundManager.Instance.PlayUpSound();
        }
    }
}