using UnityEngine;

public class Loot : MonoBehaviour
{
    private PlayerStats playerScore; // Посиланян на статистику
    public int lootReward = 100; // Балів за один підібраний об'єкт

    private void Start()
    {
        playerScore = PlayerStats.Instance;
    }
}
