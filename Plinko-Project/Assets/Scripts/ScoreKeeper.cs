using TMPro;
using UnityEngine;

public class ScoreKeeper : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TMP_Text scoreDisplay;
    public int Score = 0;

    public void AddScore(int Points)
    {
        Score += Points;
        UpdateScoreDisplay();
    }
    public void UpdateScoreDisplay()
    {
        scoreDisplay.text = $"Score {Score}";
    }
}
