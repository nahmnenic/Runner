using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI
{
    public class StartWindowUI : MonoBehaviour
    {
        public void StartGame()
        {
            SceneManager.LoadScene("Game");
        }
    }
}
