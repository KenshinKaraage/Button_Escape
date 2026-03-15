using System.Collections;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class RankingGetter : MonoBehaviour
{
    [SerializeField] private Loading loading;

    private bool getRanking;
    private List<PlayerLeaderboardEntry> rankingList = new();

    private void Start()
    {
        loading.gameObject.SetActive(false);
    }

    public async UniTask<List<PlayerLeaderboardEntry>> GetTopRanking()
    {
        var request = new GetLeaderboardRequest
        {
            StatisticName = "ScoreRanking",
            StartPosition = 0,
            MaxResultsCount = 50
        };

        PlayFabClientAPI.GetLeaderboard(request, OnGetTopRanking, OnError);

        getRanking = false;

        loading.gameObject.SetActive(true);
        loading.SetAnimation();
        await UniTask.WaitUntil(() => getRanking);
        loading.gameObject.SetActive(false);

        return rankingList;
    }

    public async UniTask<List<PlayerLeaderboardEntry>> GetNearRanking()
    {
        var request = new GetLeaderboardAroundPlayerRequest
        {
            StatisticName = "ScoreRanking",
            MaxResultsCount = 50
        };

        PlayFabClientAPI.GetLeaderboardAroundPlayer(request, OnGetNearRanking, OnError);

        getRanking = false;

        loading.gameObject.SetActive(true);
        loading.SetAnimation();
        await UniTask.WaitUntil(() => getRanking);
        loading.gameObject.SetActive(false);

        return rankingList;
    }

    private void OnGetTopRanking(GetLeaderboardResult result)
    {
        rankingList = result.Leaderboard;
        getRanking = true;
    }

    private void OnGetNearRanking(GetLeaderboardAroundPlayerResult result)
    {
        rankingList = result.Leaderboard;
        getRanking = true;
    }

    private void OnError(PlayFabError error)
    {
        Debug.Log($"{error.Error}");
        getRanking = false;
    }
}
