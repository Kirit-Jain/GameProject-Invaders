using UnityEngine;
using TMPro;

public class Scoreboard : MonoBehaviour
{
    //Seriealized Variable Component
    [SerializeField] TMP_Text scoreboardText;


    int score = 0;

    public void IncreaseScore(int amount)
    {
        score += amount;
        scoreboardText.text = score.ToString();
    }
}
