using UnityEngine;
using TMPro;

public class WinScore : MonoBehaviour
{
    public TMP_Text scoreText;

    void Start()
    {
        scoreText.text = "FINAL SCORE: " + ScoreControl.totalScore;
    }
}