using UnityEngine;
using UnityEngine.SceneManagement;

public class Danger : MonoBehaviour
{
    // Перевірка стикання об'єкту на якому цей скрипт, з іншим, на сцені.
    private void OnCollisionEnter(Collision collision)
    {
        // Перевірка, чи є тег об'єкту - Гравець.
        if (collision.gameObject.CompareTag("Player"))
        {
            // Завантаження сцени, в нашому випадку - поточної. Ми її перезавантажуємо.
            SceneManager.LoadScene(1);
        }
    }
}
