using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    public GameObject pauseMenu; // Посилання на об'єкт на сцені

    public void SetPause()
    {
        Time.timeScale = 0f; // Плин часу у грі
        pauseMenu.SetActive(true); // Активація. Показує меню паузи на екрані
    }
    public void UnsetPause()
    {
        Time.timeScale = 1f; // Плин часу у грі
        pauseMenu.SetActive(false); // Деактивація
    }
    private void Update()
    {
        if (pauseMenu.activeSelf &&
            Input.GetKeyDown(KeyCode.Escape))
        {
            UnsetPause();
        }
        else if (!pauseMenu.activeSelf &&
            Input.GetKeyDown(KeyCode.Escape))
        {
            SetPause();
        }
    }
}
