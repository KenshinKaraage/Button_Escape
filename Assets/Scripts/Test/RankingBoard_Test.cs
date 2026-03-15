using System.Collections;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using TMPro;
using UnityEngine.SocialPlatforms.Impl;

public class RankingBoard_Test : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private TMP_InputField codeInputField;
    [SerializeField] private TMP_InputField scoreInputField;
    [SerializeField] private RankingTagGenerator rankingTagGenerator;

    private void Start()
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = "GettingStartedGuide",
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithCustomID(request, OnLogin, OnError);

        StartCoroutine(GetRankingCoroutine());
    }

    private void OnLogin(LoginResult result)
    {
        StartCoroutine(GetRankingCoroutine());
    }

    public void Submit()
    {
        Relogin();
    }

    private void Relogin()
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = codeInputField.text,
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithCustomID(request, OnRelogin, OnError);
    }

    private void SetUserName(string userName)
    {
        var request = new UpdateUserTitleDisplayNameRequest
        {
            DisplayName = userName
        };

        PlayFabClientAPI.UpdateUserTitleDisplayName(request, OnUpdateUserName, OnError);
    }

    private void SendPlayScore(int score)
    {
        var statisticUpdate = new StatisticUpdate
        {
            StatisticName = "Leaderboard_Test",
            Value = score,
        };

        var request = new UpdatePlayerStatisticsRequest
        {
            Statistics = new List<StatisticUpdate>
            {
                statisticUpdate
            }
        };

        PlayFabClientAPI.UpdatePlayerStatistics(request, OnSendPlayerScore, OnError);
    }

    private void OnRelogin(LoginResult result)
    {
        SetUserName(nameInputField.text);
    }

    private void OnUpdateUserName(UpdateUserTitleDisplayNameResult result)
    {
        SendPlayScore(int.Parse(scoreInputField.text));
    }

    IEnumerator GetRankingCoroutine()
    {
        yield return new WaitForSeconds(2.0f);

        var request = new GetLeaderboardRequest
        {
            StatisticName = "Leaderboard_Test",
            StartPosition = 0,
            MaxResultsCount = 100
        };

        PlayFabClientAPI.GetLeaderboard(request, OnGetRanking, OnError);
    }

    private void OnSendPlayerScore(UpdatePlayerStatisticsResult result)
    {
        StartCoroutine(GetRankingCoroutine());
    }

    private void OnGetRanking(GetLeaderboardResult result)
    {
        rankingTagGenerator.Generate(result.Leaderboard);
    }

    private void OnError(PlayFabError error)
    {
        Debug.Log($"{error.Error}");
    }
}
