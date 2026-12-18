using TMPro;
using UnityEngine;
 
//shows the game state, and reacts to GameManager events.
public class GameHud : MonoBehaviour
{
    [SerializeField] private GameManager game;
    [SerializeField] private TMP_Text mealsText;
    [SerializeField] private TMP_Text timeText;
    [SerializeField] private TMP_Text creaturesText;
    [SerializeField] private GameObject endPanel;
    [SerializeField] private TMP_Text endText;
 
    void OnEnable()
    {
        endPanel.SetActive(false);
        game.onMealsChanged.AddListener(ShowMeals);
        game.onTimeChanged.AddListener(ShowTime);
        game.onCreaturesChanged.AddListener(ShowCreatures);
        game.onGameEnded.AddListener(ShowEnd);
    }
 
    void OnDisable()
    {
        if (game == null) return;
        game.onMealsChanged.RemoveListener(ShowMeals);
        game.onTimeChanged.RemoveListener(ShowTime);
        game.onCreaturesChanged.RemoveListener(ShowCreatures);
        game.onGameEnded.RemoveListener(ShowEnd);
    }
 
    void ShowMeals(int meals) => mealsText.text = $"Meals: {meals}/{game.MealsToWin}";
    void ShowTime(int seconds) => timeText.text = $"Time: {seconds}";
    void ShowCreatures(int count) => creaturesText.text = $"Creatures: {count}";
 
    void ShowEnd(string message)
    {
        endPanel.SetActive(true);
        endText.text = message + "\nR to play again";
    }
}
 