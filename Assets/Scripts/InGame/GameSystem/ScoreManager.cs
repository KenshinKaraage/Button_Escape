using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    public static ScoreManager instance;

    private int currentScore;
    public int CurrentScore => currentScore;

    private void Awake()
    {
        instance = this;
        currentScore = 0;
        ChangeText();
    }

    public void AddScore(int value)
    {
        currentScore += value;
        ChangeText();
    }

    private void ChangeText()
    {
        scoreText.text = string.Format("Score:{0:0000000}", currentScore);
    }
}
