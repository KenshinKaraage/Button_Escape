using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using PlayFab;
using PlayFab.ClientModels;
using Cysharp.Threading.Tasks;


public class RankingBoard : MonoBehaviour
{
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private GameObject errorTextOb;
    [SerializeField] private RankingGetter rankingGetter;
    [SerializeField] private RankingScoreSender rankingSender;
    [SerializeField] private RankingTagGenerator tagGenerator;
    [SerializeField] private GameObject backOb;
    [SerializeField] private GameObject inputLogOb;
    [SerializeField] private Animation_Options optionsAnimation;

    private bool isTopRanking = true;

    private void Start()
    {
        errorTextOb.SetActive(false);
        backOb.SetActive(true);
        inputLogOb.SetActive(false);
        optionsAnimation.Hide();
    }

    public void SetScoreText(int score)
    {
        scoreText.text = string.Format("{0:0000000}", score);
    }

    public async UniTask ShowTopRanking()
    {
        tagGenerator.Clear();

        isTopRanking = true;
        List<PlayerLeaderboardEntry> rankingList = await rankingGetter.GetTopRanking();

        if (rankingList.Count != 0)
        {
            tagGenerator.Generate(rankingList);
        }
    }

    public async UniTask ShowNearRanking()
    {
        tagGenerator.Clear();

        isTopRanking = false;
        List<PlayerLeaderboardEntry> rankingList = await rankingGetter.GetNearRanking();

        if (rankingList.Count != 0)
        {
            tagGenerator.Generate(rankingList);
        }
    }

    public void Reload()
    {
        if (isTopRanking)
        {
            ShowTopRanking();
        }
        else
        {
            ShowNearRanking();
        }
    }

    public void ShowBack()
    {
        backOb.SetActive(true);
        inputLogOb.SetActive(false);
        optionsAnimation.Hide();
    }

    public void ShowInputLog()
    {
        backOb.SetActive(false);
        inputLogOb.SetActive(true);
        optionsAnimation.Hide();
    }

    public void ShowOptions()
    {
        AudioManager.I.PlaySE("Close");

        backOb.SetActive(false);
        inputLogOb.SetActive(false);
        optionsAnimation.Appear();
    }
}
