using System.Collections;
using System.Collections.Generic;
using PlayFab;
using PlayFab.ClientModels;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class FinishPhaseManager : MonoBehaviour
{
    [SerializeField] private Animation_Finish animationFinish;
    [SerializeField] private Animation_RankingBoard animationRankingBoard;
    [SerializeField] private RankingBoard rankingBoard;

    private void Start()
    {
        GamePhaseProcessor.instance.AddAction(GamePhaseProcessor.Finish, OnFinish);
    }

    private async void OnFinish()
    {
        AudioManager.I.FadeOutBGM(0.5f);

        await UniTask.WaitForSeconds(0.5f);

        animationFinish.Appear();
        await UniTask.WaitForSeconds(1.5f);

        AudioManager.I.PlayBGM("Result");

        animationRankingBoard.Appear();
        rankingBoard.SetScoreText(ScoreManager.instance.CurrentScore);

        LoginManager login = new LoginManager();
        await login.Login();

        rankingBoard.ShowTopRanking();
    }
}
