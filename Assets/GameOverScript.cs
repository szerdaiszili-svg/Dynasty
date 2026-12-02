using UnityEngine;
using UnityEngine.SceneManagement;

public class GameOverScript : MonoBehaviour
{
    public void OnRestartClicked()
    {
        SceneManager.LoadScene(0);
    }
}