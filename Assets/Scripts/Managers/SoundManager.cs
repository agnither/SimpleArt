using UnityEngine;

namespace Managers
{
    public class SoundManager : MonoBehaviour
    {
        public static SoundManager Instance;
    
        [SerializeField] private AudioSource _popupSound;
        [SerializeField] private AudioSource _downSound;
        [SerializeField] private AudioSource _upSound;

        private void Awake()
        {
            Instance = this;
        }

        public void PlayDownSound()
        {
            _downSound.Play();
        }
    
        public void PlayUpSound()
        {
            _upSound.Play();
        }
    
        public void PlayPopupSound()
        {
            _popupSound.Play();
        }
    }
}