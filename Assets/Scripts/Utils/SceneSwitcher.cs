using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Utils
{
    public class SceneSwitcher : MonoBehaviour
    {
        private void Awake()
        {
            StartCoroutine(LoadMenu());
        }

        private IEnumerator LoadMenu()
        {
            yield return new WaitForSeconds(3f);
        
            SceneManager.LoadScene("Menu");
        }
    }
}