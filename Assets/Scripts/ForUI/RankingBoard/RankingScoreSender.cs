using System.Collections;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using TMPro;
using Cysharp.Threading.Tasks;

public class RankingScoreSender : MonoBehaviour
{
    private bool sendScore;

    public async UniTask SendScore(int score)
    {
        var statisticUpdate = new StatisticUpdate
        {
            StatisticName = "ScoreRanking",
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
        sendScore = false;
        await UniTask.WaitUntil(() => sendScore);
    }

    private void OnSendPlayerScore(UpdatePlayerStatisticsResult result)
    {
        sendScore = true;
    }

    private void OnError(PlayFabError error)
    {
        Debug.Log($"{error.Error}");
        sendScore = true;
    }
}
