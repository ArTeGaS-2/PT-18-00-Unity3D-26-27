using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitcher : MonoBehaviour
{
    public void ToMainScene() // До головної сцени
    {
        SceneManager.LoadScene(1); // Завантаження по індексу
    }

    public void ToMenuScene() // До сцени меню
    {
        SceneManager.LoadScene(0); // Завантаження по індексу
    }
}
