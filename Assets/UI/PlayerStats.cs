using UnityEngine;
using TMPro;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance; // Сінгтон
    public TextMeshProUGUI counterObj; // Посилання на текстовий об'єкт(лічильник на сцені)
    private int playerScore = 0; // Рахунок гравця

    private void Awake()
    {
        if (Instance == null) // Якщо статів у грі ще немає
        {
            Instance = this; // Пошук об'єкта в пам'яті
        }
    }
    private void Start()
    {
        // Звертаємось до тексту об'єкта лічильника і встановлюємо новий текст
        counterObj.text = $"Рахунок: {playerScore}";
    }
    public void AddScore(int score)
    {
        playerScore += score;
        counterObj.text = $"Рахунок: {playerScore}";
    }
}
