using UnityEngine;

namespace Utils
{
    public class Rotator : MonoBehaviour
    {
        [SerializeField] private float _speed;

        private void Update()
        {
            var currentEulerAngles = transform.localEulerAngles;
            currentEulerAngles.z += _speed * Time.deltaTime;
            transform.localEulerAngles = currentEulerAngles;
        }
    }
}