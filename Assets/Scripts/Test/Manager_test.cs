using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;

public class Manager_test : MonoBehaviour
{
    [SerializeField] private string userName;
    [SerializeField] private int score;

    private void Start()
    {
        var request = new LoginWithCustomIDRequest
        {
            CustomId = "GettingStartedGuide",
            CreateAccount = true
        };

        PlayFabClientAPI.LoginWithCustomID(request, OnLogin,OnError);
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

    private void GetRanking()
    {
        var request = new GetLeaderboardRequest
        {
            StatisticName = "Leaderboard_Test",
            StartPosition = 0,
            MaxResultsCount = 100
        };

        PlayFabClientAPI.GetLeaderboard(request, OnGetRanking, OnError);
    }

    private void OnLogin(LoginResult result)
    {
        SetUserName(userName);
    }

    private void OnUpdateUserName(UpdateUserTitleDisplayNameResult result)
    {
        SendPlayScore(score);
    }

    private void OnSendPlayerScore(UpdatePlayerStatisticsResult result)
    {
        GetRanking();
    }

    private void OnGetRanking(GetLeaderboardResult result)
    {
        foreach (var item in result.Leaderboard)
        {
            Debug.Log($"{item.Position + 1}位: {item.DisplayName} - {item.StatValue}回");
        }
    }

    private void OnError(PlayFabError error)
    {
        Debug.Log($"{error.Error}");
    }
}
